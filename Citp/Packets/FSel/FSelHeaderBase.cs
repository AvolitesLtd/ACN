using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.FSel
{
    public abstract class FSelHeaderBase : CitpHeaderBase
    {
        public const string PacketType = "FSEL";
        protected const int HeaderSize = PacketSize + CookieSize;

        #region Setup and Initialisation

        public FSelHeaderBase(string contentType)
            : base(PacketType)
        {
            FSelContentType = contentType;
        }

        #endregion

        #region Packet Content

        public string FSelContentType { get; set; }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);

            FSelContentType = data.ReadCookie();
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);
            data.WriteCookie(FSelContentType);

        }

        #endregion
    }
}
