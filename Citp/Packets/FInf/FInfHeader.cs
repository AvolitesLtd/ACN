namespace LXProtocols.Citp.Packets.FInf
{
    public class FInfHeader : FInfHeaderBase
    {
        public FInfHeader() : base() { }

        public FInfHeader(string contentType) : base(contentType) { }

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return HeaderSize;
        }
    }
}
