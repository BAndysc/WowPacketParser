using NUnit.Framework;
using WowPacketParser.Enums;
using WowPacketParser.Parsing.Parsers;
using WowPacketParser.Proto;

namespace WowPacketParser.Tests.Misc
{
    [TestFixture]
    public class QuestGiverStatusTest
    {
        [Test]
        public void TheSameValueIsAnotherMarkInOtherClients()
        {
            Assert.That(QuestGiverStatusReader.GetMark((QuestGiverStatus2x)6), Is.EqualTo(QuestGiverMark.QuestMarkAvailable));
            Assert.That(QuestGiverStatusReader.GetMark((QuestGiverStatus)6), Is.EqualTo(QuestGiverMark.QuestMarkRewardRepeatable));
            Assert.That(QuestGiverStatusReader.GetMark((QuestGiverStatus4x)0x400), Is.EqualTo(QuestGiverMark.QuestMarkReward));
            Assert.That(QuestGiverStatusReader.GetMark((QuestGiverStatus9x)0x400), Is.EqualTo(QuestGiverMark.QuestMarkAvailable));
            Assert.That(QuestGiverStatusReader.GetMark((QuestGiverStatus11x)0x400), Is.EqualTo(QuestGiverMark.QuestMarkTrivial));
        }

        [Test]
        public void TheMostImportantMarkWins()
        {
            Assert.That(QuestGiverStatusReader.GetMark(QuestGiverStatus4x.Incomplete | QuestGiverStatus4x.Reward), Is.EqualTo(QuestGiverMark.QuestMarkReward));
            Assert.That(QuestGiverStatusReader.GetMark(QuestGiverStatus4x.Incomplete | QuestGiverStatus4x.Available), Is.EqualTo(QuestGiverMark.QuestMarkAvailable));
            Assert.That(QuestGiverStatusReader.GetMark(QuestGiverStatus9x.Reward | QuestGiverStatus9x.Trivial), Is.EqualTo(QuestGiverMark.QuestMarkUnfinished));
            Assert.That(QuestGiverStatusReader.GetMark(QuestGiverStatus9x.RewardCompletePOI | QuestGiverStatus9x.Reward), Is.EqualTo(QuestGiverMark.QuestMarkReward));
        }
    }
}
