using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.FInf
{
    public abstract class FInfHeaderBase : CitpHeaderBase
    {
        public const string PacketType = "FINF";
        protected const int HeaderSize = PacketSize + CookieSize;

        #region Setup and Initialisation
        public FInfHeaderBase() : base(PacketType) { }

        public FInfHeaderBase(string contentType)
            : base(PacketType)
        {
            FInfContentType = contentType;
        }

        #endregion

        #region Packet Content

        public string FInfContentType { get; set; }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);

            FInfContentType = data.ReadCookie();
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);
            data.WriteCookie(FInfContentType);
        }

        #endregion
    }
}
