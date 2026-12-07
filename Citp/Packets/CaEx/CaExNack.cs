using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.CaEx
{
    public enum CaExNackReason
    {
        UnknownRequest = 0,
        MalformedPacket = 1,
        InternalError = 2,
        RequestRefused = 3
    }

    public class CaExNack : CaExHeader
    {
        #region Setup and Initialisation

        public CaExNack()
            : base(CaExContentCodes.Nack)
        {
        }

        #endregion

        #region Packet Content

        public CaExNackReason Reason { get; set; }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);
            Reason = (CaExNackReason)data.ReadByte();
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);
            data.Write((byte)Reason);
        }

        #endregion
    }
}
