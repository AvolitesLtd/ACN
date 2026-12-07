using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.Msex
{
    public class CitpMsexGetVideoSources : CitpMsexHeader
    {
        public new const string PacketType = "GVSr";

        #region Constructors

        public CitpMsexGetVideoSources()
        {
            LayerContentType = PacketType;
        }

        public CitpMsexGetVideoSources(CitpBinaryReader data)
        {
            ReadData(data);
        }

        #endregion

        #region Packet Content

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);
        }

        #endregion
    }
}
