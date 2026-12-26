using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Proto;

namespace WowPacketParser.Parsing.Parsers
{
    /// <summary>The status of quest givers: each generation of clients has other values for the same marks.</summary>
    public static class QuestGiverStatusReader
    {
        public static ulong ReadStatus(Packet packet, params object[] idx)
        {
            if (ClientVersion.RemovedInVersion(ClientVersionBuild.V3_1_0_9767))
                return (ulong)packet.ReadByteE<QuestGiverStatus2x>("Status", idx);
            if (ClientVersion.RemovedInVersion(ClientVersionBuild.V4_0_6a_13623))
                return (ulong)packet.ReadByteE<QuestGiverStatus>("Status", idx);
            if (IsBefore9())
                return (ulong)packet.ReadInt32E<QuestGiverStatus4x>("Status", idx);
            if (ClientVersion.RemovedInVersion(ClientVersionBuild.V10_1_5_50232))
                return (ulong)packet.ReadUInt32E<QuestGiverStatus9x>("Status", idx);
            if (ClientVersion.RemovedInVersion(ClientVersionBuild.V11_0_0_55666))
                return (ulong)packet.ReadUInt64E<QuestGiverStatus9x>("Status", idx);
            return (ulong)packet.ReadUInt64E<QuestGiverStatus11x>("Status", idx);
        }

        public static void Add(Packet packet, WowGuid guid, ulong status)
        {
            var statuses = packet.Holder.QuestGiverStatus ??= new PacketQuestGiverStatus();
            statuses.Statuses.Add(new QuestGiverStatusEntry { Guid = guid, Mark = GetMark(status), Status = status });
        }

        // the last 1.13 builds are newer than the first of 9.0
        private static bool IsBefore9() => ClientVersion.RemovedInVersion(ClientVersionBuild.V9_0_1_36216) ||
                                           ClientVersion.IsClassicVanillaClientVersionBuild(ClientVersion.Build);

        private static QuestGiverMark GetMark(ulong status)
        {
            if (ClientVersion.RemovedInVersion(ClientVersionBuild.V3_1_0_9767))
                return GetMark((QuestGiverStatus2x)status);
            if (ClientVersion.RemovedInVersion(ClientVersionBuild.V4_0_6a_13623))
                return GetMark((QuestGiverStatus)status);
            if (IsBefore9())
                return GetMark((QuestGiverStatus4x)status);
            if (ClientVersion.RemovedInVersion(ClientVersionBuild.V11_0_0_55666))
                return GetMark((QuestGiverStatus9x)status);
            return GetMark((QuestGiverStatus11x)status);
        }

        public static QuestGiverMark GetMark(QuestGiverStatus2x status) => status switch
        {
            QuestGiverStatus2x.Reward or QuestGiverStatus2x.Reward2 => QuestGiverMark.QuestMarkReward,
            QuestGiverStatus2x.RewardRep => QuestGiverMark.QuestMarkRewardRepeatable,
            QuestGiverStatus2x.Available => QuestGiverMark.QuestMarkAvailable,
            QuestGiverStatus2x.AvailableRep => QuestGiverMark.QuestMarkAvailableRepeatable,
            QuestGiverStatus2x.Incomplete => QuestGiverMark.QuestMarkUnfinished,
            QuestGiverStatus2x.LowLevelAvailable => QuestGiverMark.QuestMarkTrivial,
            QuestGiverStatus2x.Unavailable => QuestGiverMark.QuestMarkFuture,
            _ => QuestGiverMark.QuestMarkNone
        };

        public static QuestGiverMark GetMark(QuestGiverStatus status) => status switch
        {
            QuestGiverStatus.Reward or QuestGiverStatus.Reward2 => QuestGiverMark.QuestMarkReward,
            QuestGiverStatus.RewardRep => QuestGiverMark.QuestMarkRewardRepeatable,
            QuestGiverStatus.Available => QuestGiverMark.QuestMarkAvailable,
            QuestGiverStatus.AvailableRep => QuestGiverMark.QuestMarkAvailableRepeatable,
            QuestGiverStatus.Incomplete => QuestGiverMark.QuestMarkUnfinished,
            QuestGiverStatus.LowLevelAvailable or QuestGiverStatus.LowLevelAvailableRep or QuestGiverStatus.LowLevelRewardRep => QuestGiverMark.QuestMarkTrivial,
            QuestGiverStatus.Unavailable => QuestGiverMark.QuestMarkFuture,
            _ => QuestGiverMark.QuestMarkNone
        };

        public static QuestGiverMark GetMark(QuestGiverStatus4x status) => Choose((ulong)status,
            reward: (ulong)(QuestGiverStatus4x.Reward | QuestGiverStatus4x.Reward2),
            rewardRepeatable: (ulong)QuestGiverStatus4x.RewardRep,
            available: (ulong)QuestGiverStatus4x.Available,
            availableRepeatable: (ulong)QuestGiverStatus4x.AvailableRep,
            unfinished: (ulong)QuestGiverStatus4x.Incomplete,
            trivial: (ulong)(QuestGiverStatus4x.LowLevelAvailable | QuestGiverStatus4x.LowLevelAvailableRep | QuestGiverStatus4x.LowLevelRewardRep),
            future: (ulong)QuestGiverStatus4x.Unavailable);

        // "Reward" is the mark of a quest which is not done yet, "RewardComplete" of one which is
        public static QuestGiverMark GetMark(QuestGiverStatus9x status) => Choose((ulong)status,
            reward: (ulong)(QuestGiverStatus9x.RewardCompleteNoPOI | QuestGiverStatus9x.RewardCompletePOI |
                            QuestGiverStatus9x.LegendaryRewardCompleteNoPOI | QuestGiverStatus9x.LegendaryRewardCompletePOI |
                            QuestGiverStatus9x.JourneyRewardCompleteNoPOI | QuestGiverStatus9x.JourneyRewardCompletePOI |
                            QuestGiverStatus9x.CovenantCallingRewardCompleteNoPOI | QuestGiverStatus9x.CovenantCallingRewardCompletePOI |
                            QuestGiverStatus9x.ImportantQuestRewardCompleteNoPOI | QuestGiverStatus9x.ImportantQuestRewardCompletePOI),
            rewardRepeatable: (ulong)QuestGiverStatus9x.RepeatableTurnin,
            available: (ulong)(QuestGiverStatus9x.Quest | QuestGiverStatus9x.LegendaryQuest | QuestGiverStatus9x.JourneyQuest |
                               QuestGiverStatus9x.CovenantCallingQuest | QuestGiverStatus9x.ImportantQuest),
            availableRepeatable: (ulong)QuestGiverStatus9x.DailyQuest,
            unfinished: (ulong)(QuestGiverStatus9x.Reward | QuestGiverStatus9x.JourneyReward | QuestGiverStatus9x.CovenantCallingReward |
                                QuestGiverStatus9x.LegendaryReward | QuestGiverStatus9x.ImportantReward),
            trivial: (ulong)(QuestGiverStatus9x.Trivial | QuestGiverStatus9x.TrivialRepeatableTurnin | QuestGiverStatus9x.TrivialDailyQuest |
                             QuestGiverStatus9x.TrivialLegendaryQuest | QuestGiverStatus9x.TrivialImportantQuest | QuestGiverStatus9x.TrivialJourneyQuest),
            future: (ulong)(QuestGiverStatus9x.Future | QuestGiverStatus9x.FutureLegendaryQuest | QuestGiverStatus9x.FutureImportantQuest |
                            QuestGiverStatus9x.FutureJourneyQuest));

        public static QuestGiverMark GetMark(QuestGiverStatus11x status) => Choose((ulong)status,
            reward: (ulong)(QuestGiverStatus11x.RewardCompleteNoPOI | QuestGiverStatus11x.RewardCompletePOI |
                            QuestGiverStatus11x.MetaQuestRewardCompleteNoPOI | QuestGiverStatus11x.MetaQuestRewardCompletePOI |
                            QuestGiverStatus11x.CovenantCallingRewardCompleteNoPOI | QuestGiverStatus11x.CovenantCallingRewardCompletePOI |
                            QuestGiverStatus11x.JourneyRewardCompleteNoPOI | QuestGiverStatus11x.JourneyRewardCompletePOI |
                            QuestGiverStatus11x.LegendaryRewardCompleteNoPOI | QuestGiverStatus11x.LegendaryRewardCompletePOI |
                            QuestGiverStatus11x.ImportantQuestRewardCompleteNoPOI | QuestGiverStatus11x.ImportantQuestRewardCompletePOI),
            rewardRepeatable: (ulong)(QuestGiverStatus11x.RepeatableTurnin | QuestGiverStatus11x.RepeatableRewardCompleteNoPOI |
                                      QuestGiverStatus11x.RepeatableRewardCompletePOI),
            available: (ulong)(QuestGiverStatus11x.Quest | QuestGiverStatus11x.QuestAccountCompleted | QuestGiverStatus11x.MetaQuest |
                               QuestGiverStatus11x.CovenantCallingQuest | QuestGiverStatus11x.JourneyQuest | QuestGiverStatus11x.JourneyQuestAccountCompleted |
                               QuestGiverStatus11x.LegendaryQuest | QuestGiverStatus11x.LegendaryQuestAccountCompleted |
                               QuestGiverStatus11x.ImportantQuest | QuestGiverStatus11x.ImportantQuestAccountCompleted),
            availableRepeatable: (ulong)(QuestGiverStatus11x.DailyQuest | QuestGiverStatus11x.RepeatableQuest),
            unfinished: (ulong)(QuestGiverStatus11x.Reward | QuestGiverStatus11x.RepeatableReward | QuestGiverStatus11x.MetaReward |
                                QuestGiverStatus11x.JourneyReward | QuestGiverStatus11x.CovenantCallingReward |
                                QuestGiverStatus11x.LegendaryReward | QuestGiverStatus11x.ImportantReward),
            trivial: (ulong)(QuestGiverStatus11x.Trivial | QuestGiverStatus11x.TrivialRepeatableTurnin | QuestGiverStatus11x.TrivialDailyQuest |
                             QuestGiverStatus11x.TrivialRepeatableQuest | QuestGiverStatus11x.TrivialMetaQuest | QuestGiverStatus11x.TrivialJourneyQuest |
                             QuestGiverStatus11x.TrivialLegendaryQuest | QuestGiverStatus11x.TrivialImportantQuest),
            future: (ulong)(QuestGiverStatus11x.Future | QuestGiverStatus11x.FutureJourneyQuest | QuestGiverStatus11x.FutureLegendaryQuest |
                            QuestGiverStatus11x.FutureImportantQuest));

        // the most important of what the quest giver has
        private static QuestGiverMark Choose(ulong status, ulong reward, ulong rewardRepeatable, ulong available, ulong availableRepeatable,
            ulong unfinished, ulong trivial, ulong future)
        {
            if ((status & reward) != 0)
                return QuestGiverMark.QuestMarkReward;
            if ((status & rewardRepeatable) != 0)
                return QuestGiverMark.QuestMarkRewardRepeatable;
            if ((status & available) != 0)
                return QuestGiverMark.QuestMarkAvailable;
            if ((status & availableRepeatable) != 0)
                return QuestGiverMark.QuestMarkAvailableRepeatable;
            if ((status & unfinished) != 0)
                return QuestGiverMark.QuestMarkUnfinished;
            if ((status & trivial) != 0)
                return QuestGiverMark.QuestMarkTrivial;
            return (status & future) != 0 ? QuestGiverMark.QuestMarkFuture : QuestGiverMark.QuestMarkNone;
        }
    }
}
