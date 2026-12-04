using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.SDmx
{
    public class SDmxUniverseName : SDmxHeaderBase
    {
        public new const string PacketType = "UNam";

        #region Setup and Initialisation

        public SDmxUniverseName()
            : base(PacketType)
        {
        }

        #endregion

        #region Packet Content

        public byte UniverseIndex { get; set; }

        public string UniverseName { get; set; }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return HeaderSize + sizeof(byte) + SizeOfUcs1(UniverseName);
        }

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);
            UniverseIndex = data.ReadByte();
            UniverseName = data.ReadUcs1();
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);
            data.Write(UniverseIndex);
            data.WriteUcs1(UniverseName);
        }

        #endregion
    }
}
