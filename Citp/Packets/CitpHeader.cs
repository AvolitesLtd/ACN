namespace LXProtocols.Citp.Packets
{
    /// <summary>
    /// The standard CITP header packet from which packets wanting to use a CITP header should derive.
    /// </summary>
    /// <remarks>
    /// Most CITP packets will derive from this header packet.
    /// </remarks>
    /// <seealso cref="Citp.Packets.CitpPacket" />
    public class CitpHeader : CitpHeaderBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CitpHeader"/> class.
        /// </summary>
        /// <param name="contentType">Type of the content.</param>
        public CitpHeader(string contentType) : base(contentType) { }

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return PacketSize;
        }

        /// <summary>
        /// Returns a <see cref="string" /> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="string" /> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            return ContentType;
        }
    }
}
