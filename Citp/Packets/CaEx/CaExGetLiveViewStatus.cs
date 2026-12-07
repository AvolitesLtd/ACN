using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.CaEx
{
    public class CaExGetLiveViewStatus : CaExHeader
    {
        #region Setup and Initialisation

        public CaExGetLiveViewStatus()
            : base(CaExContentCodes.GetLiveViewStatus)
        {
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
