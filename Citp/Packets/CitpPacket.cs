using LXProtocols.Citp.IO;

namespace LXProtocols.Citp.Packets
{
    /// <summary>
    /// The base class for all CITP packets.
    /// </summary>
    /// <remarks>
    /// All CITP packets should derive from this abstract class.
    /// </remarks>
    public abstract class CitpPacket
    {
        protected const int CookieSize = 4;
        protected const int VersionSize = 2;

        /// <summary>
        /// Gets the size a buffer should be to be able to hold the whole packet without resizing in bytes.
        /// </summary>
        /// <returns>The required size buffer.</returns>
        public abstract int GetBufferSize();

        /// <summary>
        /// Reads the packet information from the specified stream.
        /// </summary>
        /// <remarks>
        /// Use to create a packet from a network stream.
        /// </remarks>
        /// <param name="data">The stream to read the packet information from.</param>
        public abstract void ReadData(CitpBinaryReader data);

        /// <summary>
        /// Writes the information in this packet to the specified stream.
        /// </summary>
        /// <param name="data">The stream to write the packet information to.</param>
        public abstract void WriteData(CitpBinaryWriter data);

    }
}
