using LXProtocols.Citp.IO;
using System.Collections.Generic;

namespace LXProtocols.Citp.Packets.FSel
{
    public class FSelDeselect : FSelHeaderBase
    {
        public new const string PacketType = "DeSe";

        #region Setup and Initialisation

        public FSelDeselect()
            : base(PacketType)
        {
        }

        #endregion

        #region Packet Content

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
            return HeaderSize + sizeof(ushort) + FixtureIdentifiers.Count * sizeof(ushort);
        }

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);

            int fixtureCount = data.ReadUInt16();
            for (int n = 0; n < fixtureCount; n++)
                FixtureIdentifiers.Add(data.ReadUInt16());
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);
            data.Write((ushort)FixtureIdentifiers.Count);
            foreach (ushort id in FixtureIdentifiers)
                data.Write(id);
        }

        #endregion
    }
}
