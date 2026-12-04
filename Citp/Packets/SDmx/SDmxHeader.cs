namespace LXProtocols.Citp.Packets.SDmx
{
    public class SDmxHeader : SDmxHeaderBase
    {
        public SDmxHeader(string contentType) : base(contentType) { }

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return HeaderSize;
        }
    }
}
