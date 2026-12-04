using LXProtocols.Citp.IO;
using System;
using System.Collections.Generic;

namespace LXProtocols.Citp.Packets.Msex
{
    public class CitpMsexClientInformation : CitpMsexHeader
    {
        public new const string PacketType = "CInf";

        #region Constructors

        public CitpMsexClientInformation()
            : base()
        {
            LayerContentType = PacketType;
        }

        public CitpMsexClientInformation(CitpBinaryReader data)
        {
            ReadData(data);
        }

        #endregion

        #region Packet Content

        private readonly List<Version> supportedMSEXVersions = new List<Version>();

        public List<Version> SupportedMSEXVersions
        {
            get { return supportedMSEXVersions; }
        }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return base.GetBufferSize() + 1 + SupportedMSEXVersions.Count * 2;
        }

        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);

            int count = data.ReadByte();

            for (int n = 0; n < count; n++)
            {
                SupportedMSEXVersions.Add(data.ReadUInt16().ToMsexVersion());
            }
        }

        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);

            data.Write((byte)SupportedMSEXVersions.Count);

            foreach (Version version in SupportedMSEXVersions)
                data.Write(version.ToMsexShort());
        }

        #endregion
    }
}
