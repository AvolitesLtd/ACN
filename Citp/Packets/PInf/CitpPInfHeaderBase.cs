using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.PInf
{
    public abstract class CitpPInfHeaderBase : CitpHeaderBase
    {
        public const string PacketType = "PINF";

        protected const int HeaderSize = PacketSize + CookieSize;

        public CitpPInfHeaderBase() : base(PacketType) { }

        #region Packet Content

        public string LayerContentType { get; set; }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);
            LayerContentType = data.ReadCookie();
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);

            data.WriteCookie(LayerContentType);
        }

        #endregion
    }
}
