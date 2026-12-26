using WowPacketParser.Enums.Version;
using WowPacketParser.Proto;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using WowPacketParser.Store;
using WowPacketParser.Store.Objects;

namespace WowPacketParserModule.V9_0_1_36216.Parsers
{
    public static class SceneHandler
    {
        [Parser(Opcode.SMSG_PLAY_SCENE)]
        public static void HandlePlayScene(Packet packet)
        {
            var proto = packet.Holder.Scene = new() { Event = SceneEvent.ScenePlay };
            var sceneId = packet.ReadInt32("SceneID");
            SceneTemplate scene = new SceneTemplate
            {
                SceneID = (uint)sceneId
            };

            scene.Flags = proto.Flags = (uint)packet.ReadInt32("PlaybackFlags");
            proto.InstanceId = (uint)packet.ReadInt32("SceneInstanceID");
            scene.ScriptPackageID = proto.ScriptPackageId = (uint)packet.ReadInt32("SceneScriptPackageID");
            packet.ReadPackedGuid128("TransportGUID");
            proto.Position = packet.ReadVector3("Pos");
            proto.Facing = packet.ReadSingle("Facing");
            scene.Encrypted = packet.ReadBit("Encrypted");

            proto.SceneId = (uint)sceneId;
            if (sceneId != 0) // SPELL_EFFECT_195 plays scenes by SceneScriptPackageID and sets SceneID = 0 (there are no Scenes which have SceneID = 0)
                Storage.Scenes.Add(scene, packet.TimeSpan);
        }
    }
}
