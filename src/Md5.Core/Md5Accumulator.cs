namespace Md5.Core;

internal sealed class Md5Accumulator
{
    private readonly byte[] _buffer = new byte[64];
    private readonly Md5State _state = new();
    private int _bufferLength;
    private ulong _totalLength;

    public void Update(ReadOnlySpan<byte> data)
    {
        _totalLength += (ulong)data.Length;

        if (_bufferLength > 0)
        {
            var bytesToCopy = Math.Min(64 - _bufferLength, data.Length);
            data.Slice(0, bytesToCopy).CopyTo(_buffer.AsSpan(_bufferLength));
            _bufferLength += bytesToCopy;
            data = data.Slice(bytesToCopy);

            if (_bufferLength == 64)
            {
                _state.ProcessBlock(_buffer);
                _bufferLength = 0;
            }
        }

        while (data.Length >= 64)
        {
            _state.ProcessBlock(data.Slice(0, 64));
            data = data.Slice(64);
        }

        if (data.Length > 0)
        {
            data.CopyTo(_buffer);
            _bufferLength = data.Length;
        }
    }

    public byte[] FinalizeHash()
    {
        var finalBlocks = Md5Padding.CreateFinalBlocks(_buffer.AsSpan(0, _bufferLength), _totalLength);

        for (var offset = 0; offset < finalBlocks.Length; offset += 64)
        {
            _state.ProcessBlock(finalBlocks.AsSpan(offset, 64));
        }

        return DigestFormatter.ToByteArray(_state);
    }
}