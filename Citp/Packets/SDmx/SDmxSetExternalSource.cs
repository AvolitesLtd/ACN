using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.SDmx
{
    public class SDmxSetExternalSource : SDmxHeaderBase
    {
        public new const string PacketType = "SXSr";

        #region Setup and Initialisation

        public SDmxSetExternalSource()
            : base(PacketType)
        {
        }

        #endregion

        #region Packet Content

        public string ConnectionString { get; set; }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return HeaderSize + ConnectionString?.Length ?? 0 + 1;
        }

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);
            ConnectionString = data.ReadUcs1();
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);
            data.WriteUcs1(ConnectionString);
        }

        #endregion
    }
}
