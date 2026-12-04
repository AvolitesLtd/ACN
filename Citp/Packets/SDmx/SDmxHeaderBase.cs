using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.SDmx
{
    public abstract class SDmxHeaderBase : CitpHeaderBase
    {
        public const string PacketType = "SDMX";

        protected const int HeaderSize = PacketSize + CookieSize;

        #region Setup and Initialisation

        public SDmxHeaderBase(string contentType)
            : base(PacketType)
        {
            SDmxContentType = contentType;
        }

        #endregion

        #region Packet Content

        public string SDmxContentType { get; set; }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);

            SDmxContentType = data.ReadCookie();
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);
            data.WriteCookie(SDmxContentType);

        }

        #endregion
    }
}
