using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.CaEx
{
    public class CaExClearRecorder : CaExHeader
    {
        #region Setup and Initialisation

        public CaExClearRecorder()
            : base(CaExContentCodes.ClearRecorder)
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
