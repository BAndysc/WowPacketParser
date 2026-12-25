namespace WowPacketParser.Misc
{
    public sealed class MovementInfo
    {
        public WowGuid MoverGuid;

        public bool NoBirthAnim;

        public bool PlayHoverAnim;

        // NOTE: Do not use flag fields in a generic way to handle anything for producing spawns - different versions have different flags
        public uint Flags;

        public uint Flags2;

        public uint Flags3;

        public ulong Flags64
        {
            get => ((ulong)Flags2 << 32) | Flags;
            set
            {
                Flags = (uint)(value & 0xFFFFFFFFu);
                Flags2 = (uint)(value >> 32);
            }
        }

        public bool HasSplineData;

        public Vector3 Position;

        public float Orientation;

        public sealed class TransportInfo
        {
            public WowGuid Guid;

            public Vector4 Offset;

            public sbyte Seat;
        }

        public TransportInfo Transport;

        /// <summary>The way a unit is on when it is created (the readers of the older clients keep it here)</summary>
        public WowPacketParser.Proto.MovementSplineMoveData CreationSpline;

        /// <summary>Of a transport: how far on its path it is, in milliseconds</summary>
        public uint? TransportPathTimer;

        public Quaternion Rotation;

        public float WalkSpeed;

        public float RunSpeed;

        public uint VehicleId; // Not exactly related to movement but it is read in ReadMovementUpdateBlock

        public bool HasWpsOrRandMov; // waypoints or random movement

        public Vector4 PositionAsVector4 => new Vector4(Position, Orientation);

        /// <summary>What a client says of its movement: where the mover is, and on what it stands.</summary>
        public WowPacketParser.Proto.PacketClientMove ToClientMove(WowGuid mover = null)
        {
            var move = new WowPacketParser.Proto.PacketClientMove { Mover = mover ?? MoverGuid, Position = PositionAsVector4 };
            // the flags got other numbers with 4.0
            bool newer = ClientVersion.AddedInVersion(WowPacketParser.Enums.ClientVersionBuild.V4_0_1_13164);
            // (before 2.0 nobody flew: that bit said something else)
            if (newer || ClientVersion.AddedInVersion(WowPacketParser.Enums.ClientVersionBuild.V2_0_1_6180))
                move.Flying = (Flags & (newer ? (uint)WowPacketParser.Enums.v4.MovementFlag.Flying : (uint)WowPacketParser.Enums.MovementFlag.Flying)) != 0;
            move.Swimming = (Flags & (newer ? (uint)WowPacketParser.Enums.v4.MovementFlag.Swimming : (uint)WowPacketParser.Enums.MovementFlag.Swimming)) != 0;
            if (Transport != null && Transport.Guid != null && !Transport.Guid.IsEmpty())
            {
                move.TransportGuid = Transport.Guid;
                move.TransportPosition = Transport.Offset;
            }
            return move;
        }

        /// <summary>What the server says of the movement of somebody else: the same things.</summary>
        public WowPacketParser.Proto.PacketUnitMove ToUnitMove(WowGuid mover = null)
        {
            var own = ToClientMove(mover);
            var move = new WowPacketParser.Proto.PacketUnitMove { Mover = own.Mover, Position = own.Position, Swimming = own.Swimming };
            if (own.HasFlying)
                move.Flying = own.Flying;
            if (own.TransportGuid != null)
            {
                move.TransportGuid = own.TransportGuid;
                move.TransportPosition = own.TransportPosition;
            }
            return move;
        }
    }
}
