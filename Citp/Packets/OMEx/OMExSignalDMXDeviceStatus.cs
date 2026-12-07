using LXProtocols.Citp.IO;
using System.Collections.Generic;

namespace LXProtocols.Citp.Packets.OMEx
{
    public class OMExSignalDMXDeviceStatus : OMExHeaderBase
    {
        public new const string PacketType = "SDDS";

        #region Setup and Initialisation

        public OMExSignalDMXDeviceStatus()
            : base(PacketType)
        {
        }

        #endregion

        #region Packet Content

        public string StatusIdentifier { get; set; }

        public byte Severity { get; set; }

        public string Category { get; set; }

        public string ShortText { get; set; }

        public string LongText { get; set; }

        private List<DeviceInformation> devices = new List<DeviceInformation>();

        public List<DeviceInformation> Devices
        {
            get { return devices; }
            set { devices = value; }
        }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            int totalDevicesSize = 0;
            for (int i = 0; i < Devices.Count; i++)
                totalDevicesSize += SizeOfUcs1(Devices[i].DMXConnectionsString);

            return HeaderSize + SizeOfUcs2(StatusIdentifier) + sizeof(byte) + SizeOfUcs2(Category) + SizeOfUcs2(ShortText) + SizeOfUcs2(LongText) + sizeof(ushort) + totalDevicesSize;
        }

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);

            StatusIdentifier = data.ReadUcs2();
            Severity = data.ReadByte();
            Category = data.ReadUcs2();
            ShortText = data.ReadUcs2();
            LongText = data.ReadUcs2();

            int deviceCount = data.ReadUInt16();
            Devices.Clear();
            for (int n = 0; n < deviceCount; n++)
            {
                DeviceInformation device = new DeviceInformation()
                {
                    DMXConnectionsString = data.ReadUcs1()
                };
                Devices.Add(device);
            }
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);

            data.WriteUcs2(StatusIdentifier);
            data.Write(Severity);
            data.WriteUcs2(Category);
            data.WriteUcs2(ShortText);
            data.WriteUcs2(LongText);

            data.Write((ushort)Devices.Count);
            foreach (DeviceInformation device in Devices)
                data.WriteUcs1(device.DMXConnectionsString);
        }

        #endregion
    }
}
