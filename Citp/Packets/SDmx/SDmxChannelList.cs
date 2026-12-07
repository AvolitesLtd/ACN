using LXProtocols.Citp.IO;
using System.Collections.Generic;

namespace LXProtocols.Citp.Packets.SDmx
{
    public class SDmxChannelList : SDmxHeaderBase
    {
        public new const string PacketType = "ChLs";

        #region Setup and Initialisation

        public SDmxChannelList()
            : base(PacketType)
        {
        }

        #endregion

        #region Packet Content

        public struct ChannelLevel
        {
            public byte UniverseIndex;
            public ushort Channel;
            public byte Level;
        }

        private List<ChannelLevel> channelLevels = new List<ChannelLevel>();

        public List<ChannelLevel> ChannelLevels
        {
            get { return channelLevels; }
            set { channelLevels = value; }
        }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return HeaderSize + sizeof(ushort) + ChannelLevels.Count * (sizeof(byte) + sizeof(ushort) + sizeof(byte));
        }

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);

            int count = data.ReadUInt16();
            for (int n = 0; n < count; n++)
            {
                ChannelLevel level = new ChannelLevel()
                {
                    UniverseIndex = data.ReadByte(),
                    Channel = data.ReadUInt16(),
                    Level = data.ReadByte()
                };
                ChannelLevels.Add(level);
            }
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);

            data.Write((ushort)ChannelLevels.Count);
            foreach (ChannelLevel capability in ChannelLevels)
            {
                data.Write(capability.UniverseIndex);
                data.Write(capability.Channel);
                data.Write(capability.Level);
            }
        }

        #endregion

    }
}
