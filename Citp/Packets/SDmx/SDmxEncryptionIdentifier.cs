using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets.SDmx
{
    public class SDmxEncryptionIdentifier : SDmxHeaderBase
    {
        public new const string PacketType = "EnId";

        #region Setup and Initialisation

        public SDmxEncryptionIdentifier()
            : base(PacketType)
        {
        }

        #endregion

        #region Packet Content

        public string Identifier { get; set; }

        #endregion

        #region Read/Write

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return HeaderSize + Identifier?.Length ?? 0 + 1;
        }

        /// <inheritdoc/>
        public override void ReadData(CitpBinaryReader data)
        {
            base.ReadData(data);
            Identifier = data.ReadUcs1();
        }

        /// <inheritdoc/>
        public override void WriteData(CitpBinaryWriter data)
        {
            base.WriteData(data);
            data.WriteUcs1(Identifier);
        }

        #endregion
    }
}
