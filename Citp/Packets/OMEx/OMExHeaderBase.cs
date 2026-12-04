using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.OMEx
{
    public abstract class OMExHeaderBase : CitpHeaderBase
    {
        public const string PacketType = "OMEX";
        protected const int HeaderSize = PacketSize + VersionSize + CookieSize;

        #region Setup and Initialisation

        public OMExHeaderBase(string contentType)
            : base(PacketType)
        {
            OMExContentType = contentType;
        }

        #endregion

        #region Packet Content

        public float OMExVersion { get; set; }

        public string OMExContentType { get; set; }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);

            OMExVersion = data.ReadByte();
            OMExVersion += (float)data.ReadByte() / 10;
            OMExContentType = data.ReadCookie();
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);

            byte majorVersion = (byte)OMExVersion;
            byte minorVersion = (byte)((OMExVersion - majorVersion) * 10);
            data.Write(majorVersion);
            data.Write(minorVersion);
            data.WriteCookie(OMExContentType);

        }

        #endregion
    }
}
