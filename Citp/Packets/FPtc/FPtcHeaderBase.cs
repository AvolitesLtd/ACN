using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.FPtc
{
    public abstract class FPtcHeaderBase : CitpHeaderBase
    {
        public const string PacketType = "FPTC";
        protected const int HeaderSize = PacketSize + CookieSize + sizeof(uint);

        #region Setup and Initialisation

        public FPtcHeaderBase(string contentType)
            : base(PacketType)
        {
            FPtcContentType = contentType;
        }

        #endregion

        #region Packet Content

        public string FPtcContentType { get; set; }

        public uint FPtcContentHint { get; set; }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);

            FPtcContentType = data.ReadCookie();
            FPtcContentHint = data.ReadUInt32();
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);
            data.WriteCookie(FPtcContentType);
            data.Write(FPtcContentHint);
        }

        #endregion
    }
}
