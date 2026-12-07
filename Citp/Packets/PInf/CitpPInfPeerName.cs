using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.PInf
{
    public class CitpPInfPeerName : CitpPInfHeaderBase
    {
        public new const string PacketType = "PNam";

        #region Constructors

        public CitpPInfPeerName()
        {
            LayerContentType = PacketType;
        }

        public CitpPInfPeerName(CitpBinaryReader data)
        {
            ReadData(data);
        }

        #endregion

        #region Packet Content

        public string Name { get; set; }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return HeaderSize + SizeOfUcs1(Name);
        }

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);
            Name = data.ReadUcs1();
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);

            data.WriteUcs1(Name);
        }

        #endregion
    }
}
