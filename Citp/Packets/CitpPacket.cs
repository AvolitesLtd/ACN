using LXProtocols.Citp.IO;
using System.Runtime.CompilerServices;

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
        /// Calculates the size of the given ucs1 string in bytes.
        /// </summary>
        /// <param name="value">The string to calculate the size of.</param>
        /// <returns>The size of the string in bytes.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal int SizeOfUcs1(string value)
        {
            return (value?.Length ?? 0) + sizeof(byte);
        }

        /// <summary>
        /// Calculates the size of the given ucs2 string in bytes.
        /// </summary>
        /// <param name="value">The string to calculate the size of.</param>
        /// <returns>The size of the string in bytes.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal int SizeOfUcs2(string value)
        {
            return (value?.Length ?? 0) * sizeof(ushort) + sizeof(ushort);
        }

        /// <summary>
        /// Gets the size a buffer should be to be able to hold the whole packet without resizing,
        /// in bytes.
        /// </summary>
        /// <returns>The required size buffer.<br/>Or -1 if the packet is too complex and we
        /// should just use an expanding buffer.</returns>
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
