namespace LXProtocols.Citp.Packets.FSel
{
    public class FSelHeader : FSelHeaderBase
    {
        public FSelHeader(string contentType) : base(contentType) { }

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return HeaderSize;
        }
    }
}
