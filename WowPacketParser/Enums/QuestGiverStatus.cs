using System;

namespace WowPacketParser.Enums
{
    // before 3.1.0
    public enum QuestGiverStatus2x
    {
        None                 = 0,
        Unavailable          = 1,
        LowLevelAvailable    = 2,
        Incomplete           = 3,
        RewardRep            = 4,
        AvailableRep         = 5,
        Available            = 6,
        Reward2              = 7,
        Reward               = 8
    }

    public enum QuestGiverStatus
    {
        None                 = 0,
        Unavailable          = 1,
        LowLevelAvailable    = 2,
        LowLevelRewardRep    = 3,
        LowLevelAvailableRep = 4,
        Incomplete           = 5,
        RewardRep            = 6,
        AvailableRep         = 7,
        Available            = 8,
        Reward2              = 9,
        Reward               = 10
    }

    [Flags]
    public enum QuestGiverStatus4x
    {
        None                 = 0x000,
        Unk                  = 0x001,
        Unavailable          = 0x002,
        LowLevelAvailable    = 0x004,
        LowLevelRewardRep    = 0x008,
        LowLevelAvailableRep = 0x010,
        Incomplete           = 0x020,
        RewardRep            = 0x040,
        AvailableRep         = 0x080,
        Available            = 0x100,
        Reward2              = 0x200,
        Reward               = 0x400
    }

    // since 9.0.1
    [Flags]
    public enum QuestGiverStatus9x : ulong
    {
        None                               = 0x000000000,
        Future                             = 0x000000002,
        Trivial                            = 0x000000004,
        TrivialRepeatableTurnin            = 0x000000008,
        TrivialDailyQuest                  = 0x000000010,
        Reward                             = 0x000000020,
        JourneyReward                      = 0x000000040,
        CovenantCallingReward              = 0x000000080,
        RepeatableTurnin                   = 0x000000100,
        DailyQuest                         = 0x000000200,
        Quest                              = 0x000000400,
        RewardCompleteNoPOI                = 0x000000800,
        RewardCompletePOI                  = 0x000001000,
        LegendaryQuest                     = 0x000002000,
        LegendaryRewardCompleteNoPOI       = 0x000004000,
        LegendaryRewardCompletePOI         = 0x000008000,
        JourneyQuest                       = 0x000010000,
        JourneyRewardCompleteNoPOI         = 0x000020000,
        JourneyRewardCompletePOI           = 0x000040000,
        CovenantCallingQuest               = 0x000080000,
        CovenantCallingRewardCompleteNoPOI = 0x000100000,
        CovenantCallingRewardCompletePOI   = 0x000200000,
        TrivialLegendaryQuest              = 0x000400000,
        FutureLegendaryQuest               = 0x000800000,
        LegendaryReward                    = 0x001000000,
        ImportantReward                    = 0x002000000,
        ImportantQuest                     = 0x004000000,
        TrivialImportantQuest              = 0x008000000,
        FutureImportantQuest               = 0x010000000,
        ImportantQuestRewardCompleteNoPOI  = 0x020000000,
        ImportantQuestRewardCompletePOI    = 0x040000000,
        TrivialJourneyQuest                = 0x080000000,
        FutureJourneyQuest                 = 0x100000000
    }

    // since 11.0.0
    [Flags]
    public enum QuestGiverStatus11x : ulong
    {
        None                                = 0x000000000000,
        Future                              = 0x000000000002,
        FutureJourneyQuest                  = 0x000000000004,
        FutureLegendaryQuest                = 0x000000000008,
        FutureImportantQuest                = 0x000000000010,
        TrivialRepeatableTurnin             = 0x000000000020,
        Trivial                             = 0x000000000040,
        TrivialDailyQuest                   = 0x000000000080,
        TrivialRepeatableQuest              = 0x000000000100,
        TrivialMetaQuest                    = 0x000000000200,
        TrivialJourneyQuest                 = 0x000000000400,
        TrivialLegendaryQuest               = 0x000000000800,
        TrivialImportantQuest               = 0x000000001000,
        Reward                              = 0x000000002000,
        RepeatableReward                    = 0x000000004000,
        MetaReward                          = 0x000000008000,
        JourneyReward                       = 0x000000010000,
        CovenantCallingReward               = 0x000000020000,
        LegendaryReward                     = 0x000000040000,
        ImportantReward                     = 0x000000080000,
        RepeatableTurnin                    = 0x000000100000,
        QuestAccountCompleted               = 0x000000200000,
        Quest                               = 0x000000400000,
        DailyQuest                          = 0x000000800000,
        RepeatableQuest                     = 0x000001000000,
        MetaQuest                           = 0x000002000000,
        CovenantCallingQuest                = 0x000004000000,
        JourneyQuestAccountCompleted        = 0x000008000000,
        JourneyQuest                        = 0x000010000000,
        LegendaryQuestAccountCompleted      = 0x000020000000,
        LegendaryQuest                      = 0x000040000000,
        ImportantQuestAccountCompleted      = 0x000080000000,
        ImportantQuest                      = 0x000100000000,
        RewardCompleteNoPOI                 = 0x000200000000,
        RewardCompletePOI                   = 0x000400000000,
        RepeatableRewardCompleteNoPOI       = 0x000800000000,
        RepeatableRewardCompletePOI         = 0x001000000000,
        MetaQuestRewardCompleteNoPOI        = 0x002000000000,
        MetaQuestRewardCompletePOI          = 0x004000000000,
        CovenantCallingRewardCompleteNoPOI  = 0x008000000000,
        CovenantCallingRewardCompletePOI    = 0x010000000000,
        JourneyRewardCompleteNoPOI          = 0x020000000000,
        JourneyRewardCompletePOI            = 0x040000000000,
        LegendaryRewardCompleteNoPOI        = 0x080000000000,
        LegendaryRewardCompletePOI          = 0x100000000000,
        ImportantQuestRewardCompleteNoPOI   = 0x200000000000,
        ImportantQuestRewardCompletePOI     = 0x400000000000,
    }
}
