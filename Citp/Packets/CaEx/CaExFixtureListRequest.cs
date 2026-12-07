using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.CaEx
{
    public class CaExFixtureListRequest : CaExHeader
    {
        #region Setup and Initialisation

        public CaExFixtureListRequest()
            : base(CaExContentCodes.FixtureListRequest)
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
