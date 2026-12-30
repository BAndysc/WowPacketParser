using WowPacketParser.Enums;
using WowPacketParser.Proto;
using WowPacketParser.Store.Objects;

namespace WowPacketParser.Misc
{
    /// <summary>What many versions of a handler read the same way, from the database row they fill.</summary>
    public static class PacketHolderExtensions
    {
        public static void AddVendorItem(this Packet packet, NpcVendor vendor)
        {
            var inventory = packet.Holder.VendorInventory ??= new PacketVendorInventory { Entry = vendor.Entry ?? 0 };
            inventory.Items.Add(new VendorItem
            {
                Slot = vendor.Slot ?? 0,
                Item = vendor.Item ?? 0,
                MaxCount = vendor.MaxCount ?? 0,
                ExtendedCost = vendor.ExtendedCost ?? 0,
                Type = vendor.Type ?? 0,
                PlayerConditionId = vendor.PlayerConditionID ?? 0,
                IgnoreFiltering = vendor.IgnoreFiltering ?? false
            });
        }

        public static void SetOfferReward(this Packet packet, QuestOfferReward reward)
        {
            var offer = packet.Holder.QuestGiverOfferReward = new PacketQuestGiverOfferReward
            {
                QuestId = reward.ID ?? 0,
                QuestGiver = reward.QuestGiver?.ToUniversalGuid(),
                RewardText = reward.RewardText ?? ""
            };
            for (int i = 0; reward.Emote != null && i < reward.Emote.Length; ++i)
                if (reward.Emote[i] is { } emote && emote != 0)
                    offer.Emotes.Add(new QuestEmote { Emote = emote, Delay = reward.EmoteDelay?[i] ?? 0 });
        }

        public static void SetQuestDetails(this Packet packet, QuestDetails details, QuestFlags flags)
        {
            var questDetails = packet.Holder.QuestGiverQuestDetails = new PacketQuestGiverQuestDetails { QuestId = details.ID ?? 0, QuestGiver = details.QuestGiver?.ToUniversalGuid(), AutoAccept = flags.HasFlag(QuestFlags.AutoAccept) };
            for (int i = 0; details.Emote != null && i < details.Emote.Length; ++i)
                if (details.Emote[i] is { } emote && emote != 0)
                    questDetails.Emotes.Add(new QuestEmote { Emote = (int)emote, Delay = details.EmoteDelay?[i] ?? 0 });
        }
    }
}
