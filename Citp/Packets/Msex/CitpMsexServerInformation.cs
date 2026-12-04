using LXProtocols.Citp.IO;
using System;
using System.Collections.Generic;

namespace LXProtocols.Citp.Packets.Msex
{
    public class CitpMsexServerInformation : CitpMsexHeader
    {
        public new const string PacketType = "SInf";

        #region Constructors

        public CitpMsexServerInformation() : base()
        {
            LayerContentType = PacketType;
        }

        public CitpMsexServerInformation(CitpBinaryReader data)
        {
            ReadData(data);
        }

        #endregion

        #region Packet Content

        public string UUID { get; set; }

        public string ProductName { get; set; }

        public byte ProductVersionMajor { get; set; }

        public byte ProductVersionMinor { get; set; }

        public byte ProductVersionBugfix { get; set; }

        private readonly List<Version> supportedMsexVersions = new List<Version>();

        public List<Version> SupportedMsexVersions
        {
            get { return supportedMsexVersions; }
        }

        public UInt16 SupportedLibraryTypes { get; set; }

        private readonly List<string> thumbnailFormats = new List<string>();

        public List<string> ThumbnailFormats
        {
            get { return thumbnailFormats; }
        }

        private readonly List<string> streamFormats = new List<string>();

        public List<string> StreamFormats
        {
            get { return streamFormats; }
        }

        private readonly List<DmxDescriptor> dmxLayers = new List<DmxDescriptor>();

        public List<DmxDescriptor> DmxLayers
        {
            get { return dmxLayers; }
        }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            int totalThumbnailFormatSize = 0;
            int totalStreamFormatSize = 0;
            int totalDmxDescSize = 0;
            return base.GetBufferSize() + UUID.Length + 1 + ProductName.Length * 2 + 2 + 1 + 1 + 1 + 1 + SupportedMsexVersions.Count * 2 + 2 + 1 + totalThumbnailFormatSize + 1 + totalStreamFormatSize + 1 + totalDmxDescSize;
        }

        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);

            if (MsexVersion > CitpMsexVersions.Msex11Version) UUID = data.ReadUcs1();
            ProductName = data.ReadUcs2();
            ProductVersionMajor = data.ReadByte();
            ProductVersionMinor = data.ReadByte();

            if (MsexVersion > CitpMsexVersions.Msex11Version)
            {
                ProductVersionBugfix = data.ReadByte();

                int versionCount = data.ReadByte();
                for (int n = 0; n < versionCount; n++)
                    SupportedMsexVersions.Add(data.ReadUInt16().ToMsexVersion());

                SupportedLibraryTypes = data.ReadUInt16();

                int thumbnailFormatsCount = data.ReadByte();
                for (int n = 0; n < thumbnailFormatsCount; n++)
                    ThumbnailFormats.Add(data.ReadCookie());

                int streamFormatsCount = data.ReadByte();
                for (int n = 0; n < streamFormatsCount; n++)
                    StreamFormats.Add(data.ReadCookie());
            }

            int layerCount = data.ReadByte();
            for (int n = 0; n < layerCount; n++)
            {
                DmxDescriptor dmx;
                if (DmxDescriptor.TryParse(data.ReadUcs1(), out dmx))
                    DmxLayers.Add(dmx);
            }

        }

        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);

            if (MsexVersion > CitpMsexVersions.Msex11Version) data.WriteUcs1(UUID);
            data.WriteUcs2(ProductName);
            data.Write(ProductVersionMajor);
            data.Write(ProductVersionMinor);

            if (MsexVersion > CitpMsexVersions.Msex11Version)
            {
                data.Write(ProductVersionBugfix);

                data.Write((byte)SupportedMsexVersions.Count);
                foreach (Version version in SupportedMsexVersions)
                    data.Write(version.ToMsexShort());

                data.Write(SupportedLibraryTypes);

                data.Write((byte)ThumbnailFormats.Count);
                foreach (string format in ThumbnailFormats)
                    data.WriteCookie(format.PadRight(4, ' '));

                data.Write((byte)StreamFormats.Count);
                foreach (string format in StreamFormats)
                    data.WriteCookie(format.PadRight(4, ' '));
            }

            data.Write((byte)DmxLayers.Count);

            if (MsexVersion > CitpMsexVersions.Msex11Version)
            {
                foreach (DmxDescriptor layer in DmxLayers)
                    data.WriteUcs1(layer.ToVersion1_2String());
            }
            else
            {
                foreach (DmxDescriptor layer in DmxLayers)
                    data.WriteUcs1(layer.ToString());
            }
        }

        #endregion
    }
}
