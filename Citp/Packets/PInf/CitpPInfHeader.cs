namespace LXProtocols.Citp.Packets.PInf
{
    public class CitpPInfHeader : CitpPInfHeaderBase
    {
        public CitpPInfHeader() : base() { }

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return PacketSize + LayerContentType.Length;
        }
    }
}
