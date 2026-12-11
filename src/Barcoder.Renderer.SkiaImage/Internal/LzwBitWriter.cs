namespace Barcoder.Renderer.SkiaImage.Internal
{
    internal sealed class LzwBitWriter : IDisposable
    {
        private readonly MemoryStream _stream = new();
        private uint _bitBuffer;
        private int _bitCount;

        public void WriteBits(int value, int bits)
        {
            _bitBuffer |= ((uint)value & ((1u << bits) - 1u)) << _bitCount;
            _bitCount += bits;

            while (_bitCount >= 8)
            {
                _stream.WriteByte((byte)(_bitBuffer & 0xFFu));
                _bitBuffer >>= 8;
                _bitCount -= 8;
            }
        }

        public byte[] ToArray()
        {
            if (_bitCount > 0)
            {
                _stream.WriteByte((byte)(_bitBuffer & 0xFFu));
                _bitBuffer = 0;
                _bitCount = 0;
            }

            return _stream.ToArray();
        }

        public void Dispose()
        {
            _stream?.Dispose();
        }
    }
}
