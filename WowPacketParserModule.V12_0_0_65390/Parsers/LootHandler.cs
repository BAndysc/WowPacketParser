using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using WowPacketParser.Proto;

namespace WowPacketParserModule.V12_0_0_65390.Parsers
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
            item.Quantity = packet.ReadUInt32("Quantity", indexes);
            packet.ReadByte("LootItemType", indexes);
            item.ListId = packet.ReadByte("LootListID", indexes);
            item.Item = Substructures.ItemHandler.ReadItemInstance(packet, indexes, "Loot").ItemID;
            return item;
        }

        [Parser(Opcode.SMSG_LOOT_RESPONSE, ClientVersionBuild.V12_1_0_69214)]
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

            for (var i = 0; i < itemCount; ++i)
                loot.Items.Add(ReadLootItem(packet, "Items", i));

            for (var i = 0; i < currencyCount; ++i)
                loot.Items.Add(V6_0_2_19033.Parsers.LootHandler.ReadCurrenciesData(packet, "Currencies", i));

            packet.ResetBitReader();
            packet.ReadBit("Acquired");
            packet.ReadBit("AELooting");
            packet.ReadBit("PersonalLooting");
        }
    }
}
