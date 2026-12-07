namespace LXProtocols.Citp.Packets.OMEx
{
    public class OMExHeader : OMExHeaderBase
    {
        public OMExHeader(string contentType) : base(contentType) { }

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return HeaderSize;
        }
    }
}
