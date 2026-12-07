using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.SDmx
{
    public class SDmxSetExternalUniverseSource : SDmxHeaderBase
    {
        public new const string PacketType = "SXUS";

        #region Setup and Initialisation

        public SDmxSetExternalUniverseSource()
            : base(PacketType)
        {
        }

        #endregion

        #region Packet Content

        public byte UniverseIndex { get; set; }

        public string ConnectionString { get; set; }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return HeaderSize + sizeof(byte) + SizeOfUcs1(ConnectionString);
        }

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);
            UniverseIndex = data.ReadByte();
            ConnectionString = data.ReadUcs1();
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);
            data.Write(UniverseIndex);
            data.WriteUcs1(ConnectionString);
        }

        #endregion
    }
}
