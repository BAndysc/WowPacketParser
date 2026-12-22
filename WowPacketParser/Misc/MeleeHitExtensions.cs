using WowPacketParser.Enums;
using WowPacketParser.Proto;

namespace WowPacketParser.Misc
{
    public static class MeleeHitExtensions
    {
        public static void SetHitInfo(this PacketAttackerStateUpdate attack, SpellHitInfo hitInfo)
        {
            attack.OffHand = hitInfo.HasAnyFlag(SpellHitInfo.HITINFO_OFFHAND);
            attack.Miss = hitInfo.HasAnyFlag(SpellHitInfo.HITINFO_MISS);
            attack.Critical = hitInfo.HasAnyFlag(SpellHitInfo.HITINFO_CRITICALHIT);
            attack.NoAnimation = hitInfo.HasAnyFlag(SpellHitInfo.HITINFO_NO_ANIMATION);
        }
    }
}
