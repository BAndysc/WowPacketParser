using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using WowPacketParser.Proto;

namespace WowPacketParserModule.V7_0_3_22248.Parsers
{
    public static class LootHandler
    {
        public static LootItem ReadLootItem(Packet packet, params object[] indexes)
        {
            var item = new LootItem();
            packet.ResetBitReader();

            packet.ReadBits("ItemType", 2, indexes);
            packet.ReadBits("ItemUiType", 3, indexes);
            packet.ReadBit("CanTradeToTapList", indexes);

            item.Item = Substructures.ItemHandler.ReadItemInstance(packet, indexes, "ItemInstance").ItemID;

            item.Quantity = packet.ReadUInt32("Quantity", indexes);
            packet.ReadByte("LootItemType", indexes);
            item.ListId = packet.ReadByte("LootListID", indexes);
            return item;
        }

        [Parser(Opcode.SMSG_LOOT_RESPONSE)]
        public static void HandleLootResponse(Packet packet)
        {
            var loot = packet.Holder.LootResponse = new PacketLootResponse();
            loot.Owner = packet.ReadPackedGuid128("Owner").ToUniversalGuid();
            loot.LootObject = packet.ReadPackedGuid128("LootObj").ToUniversalGuid();
            packet.ReadByteE<LootError>("FailureReason");
            loot.Reason = (uint)packet.ReadByteE<LootType>("AcquireReason");
            packet.ReadByteE<LootMethod>("LootMethod");
            packet.ReadByteE<ItemQuality>("Threshold");

            loot.Coins = packet.ReadUInt32("Coins");

            var itemCount = packet.ReadUInt32("ItemCount");
            var currencyCount = packet.ReadUInt32("CurrencyCount");

            packet.ResetBitReader();

            packet.ReadBit("Acquired");
            packet.ReadBit("AELooting");
            if (ClientVersion.RemovedInVersion(ClientVersionBuild.V7_2_0_23826))
                packet.ReadBit("PersonalLooting");

            for (var i = 0; i < itemCount; ++i)
                loot.Items.Add(ReadLootItem(packet, i, "LootItem"));

            for (var i = 0; i < currencyCount; ++i)
                loot.Items.Add(V6_0_2_19033.Parsers.LootHandler.ReadCurrenciesData(packet, i, "Currencies"));
        }

        [Parser(Opcode.SMSG_START_LOOT_ROLL)]
        public static void HandleLootStartRoll(Packet packet)
        {
            packet.ReadPackedGuid128("LootObj");
            packet.ReadInt32<MapId>("MapID");
            packet.ReadUInt32("RollTime");
            packet.ReadByte("ValidRolls");
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V10_0_2_46479))
            {
                var lootRollIneligibilityReasonNum = 4;
                if (ClientVersion.AddedInVersion(ClientVersionBuild.V10_2_5_52902))
                    lootRollIneligibilityReasonNum = 5;

                for (var i = 0; i < lootRollIneligibilityReasonNum; i++)
                    packet.ReadUInt32E<LootRollIneligibilityReason>("LootRollIneligibleReason");
            }
            packet.ReadByteE<LootMethod>("Method");
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V10_1_0_49407))
                packet.ReadInt32("DungeonEncounterID");
            ReadLootItem(packet, "LootItem");
        }

        [Parser(Opcode.SMSG_LOOT_ROLL)]
        public static void HandleLootRollServer(Packet packet)
        {
            packet.ReadPackedGuid128("LootObj");
            packet.ReadPackedGuid128("Winner");
            packet.ReadInt32("Roll");
            packet.ReadByte("RollType");
            ReadLootItem(packet, "LootItem");
            packet.ResetBitReader();
            packet.ReadBit("MainSpec");
        }

        [Parser(Opcode.SMSG_LOOT_ROLL_WON)]
        public static void HandleLootRollWon(Packet packet)
        {
            packet.ReadPackedGuid128("LootObj");
            packet.ReadPackedGuid128("Player");
            packet.ReadInt32("Roll");
            packet.ReadByte("RollType");
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V10_1_0_49407))
                packet.ReadInt32("DungeonEncounterID");
            ReadLootItem(packet, "LootItem");
            packet.ReadBit("MainSpec");
        }

        [Parser(Opcode.SMSG_LOOT_ALL_PASSED)]
        public static void HandleLootAllPassed(Packet packet)
        {
            packet.ReadPackedGuid128("LootObj");
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V10_1_0_49407))
                packet.ReadInt32("DungeonEncounterID");
            ReadLootItem(packet, "LootItem");
        }

        [Parser(Opcode.SMSG_LOOT_LIST, ClientVersionBuild.V7_2_0_23826)]
        public static void HandleLootList(Packet packet)
        {
            packet.ReadPackedGuid128("Owner");
            packet.ReadPackedGuid128("LootObj");

            var hasMaster = packet.ReadBit("HasMaster");
            var hasRoundRobin = packet.ReadBit("HasRoundRobinWinner");

            if (hasMaster)
                packet.ReadPackedGuid128("Master");

            if (hasRoundRobin)
                packet.ReadPackedGuid128("RoundRobinWinner");
        }
    }
}
