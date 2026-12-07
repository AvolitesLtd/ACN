using LXProtocols.Citp.IO;
using System.Collections.Generic;

namespace LXProtocols.Citp.Packets.FSel
{
    public class FSelSelect : FSelHeaderBase
    {
        public new const string PacketType = "Sele";

        #region Setup and Initialisation

        public FSelSelect()
            : base(PacketType)
        {
        }

        #endregion

        #region Packet Content

        public bool Complete { get; set; }

        private readonly List<ushort> fixtureIdentifiers = new List<ushort>();

        public List<ushort> FixtureIdentifiers
        {
            get { return fixtureIdentifiers; }
        }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return HeaderSize + sizeof(byte) + sizeof(byte) + sizeof(ushort) + FixtureIdentifiers.Count * sizeof(ushort);
        }

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);

            Complete = data.ReadBoolean();
            data.ReadByte();

            int fixtureCount = data.ReadUInt16();
            for (int n = 0; n < fixtureCount; n++)
                FixtureIdentifiers.Add(data.ReadUInt16());
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);

            data.Write(Complete);
            data.Write((byte)0);

            data.Write((ushort)FixtureIdentifiers.Count);
            foreach (ushort id in FixtureIdentifiers)
                data.Write(id);
        }

        #endregion
    }
}
