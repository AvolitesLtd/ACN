namespace LXProtocols.Citp.Packets.FPtc
{
    public class FPtcHeader : FPtcHeaderBase
    {
        public FPtcHeader(string contentType) : base(contentType) { }

        /// <inheritdoc/>
        public override int GetBufferSize()
        {
            return HeaderSize;
        }
    }
}
