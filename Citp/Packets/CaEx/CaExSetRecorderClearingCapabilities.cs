using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.CaEx
{
    public enum RecorderClearingAvailability
    {
        Unsupported = 1,
        Unavailable = 1,
        Available = 2
    }

    public class CaExSetRecorderClearingCapabilities : CaExHeader
    {
        #region Setup and Initialisation

        public CaExSetRecorderClearingCapabilities()
            : base(CaExContentCodes.SetRecorderClearingCapabilities)
        {
        }

        #endregion

        #region Packet Content

        public RecorderClearingAvailability Availability { get; set; }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);
            Availability = (RecorderClearingAvailability)data.ReadByte();
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);
            data.Write((byte)Availability);
        }

        #endregion
    }
}
