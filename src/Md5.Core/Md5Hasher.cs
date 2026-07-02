using System.Buffers.Binary;
using System.Text;

namespace Md5.Core;

public sealed class Md5Hasher : IMd5Hasher
{
    private static readonly uint[] Table = CreateTable();

    private static readonly int[] ShiftAmounts =
    [
        7, 12, 17, 22, 7, 12, 17, 22, 7, 12, 17, 22, 7, 12, 17, 22,
        5, 9, 14, 20, 5, 9, 14, 20, 5, 9, 14, 20, 5, 9, 14, 20,
        4, 11, 16, 23, 4, 11, 16, 23, 4, 11, 16, 23, 4, 11, 16, 23,
        6, 10, 15, 21, 6, 10, 15, 21, 6, 10, 15, 21, 6, 10, 15, 21
    ];

    public byte[] ComputeHash(byte[] input)
    {
        ArgumentNullException.ThrowIfNull(input);

        using var stream = new MemoryStream(input, writable: false);
        return ComputeHash(stream);
    }

    public byte[] ComputeHash(Stream input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var state = new IncrementalState();
        var buffer = new byte[4096];
        int bytesRead;

        while ((bytesRead = input.Read(buffer, 0, buffer.Length)) > 0)
        {
            state.Update(buffer.AsSpan(0, bytesRead));
        }

        return state.FinalizeHash();
    }

    public byte[] ComputeHashFromText(string text, Encoding? encoding = null)
    {
        ArgumentNullException.ThrowIfNull(text);

        var resolvedEncoding = encoding ?? Encoding.UTF8;
        return ComputeHash(resolvedEncoding.GetBytes(text));
    }

    public byte[] ComputeHashFromFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return ComputeHash(stream);
    }

    public string ComputeHex(byte[] input)
    {
        return Convert.ToHexString(ComputeHash(input)).ToLowerInvariant();
    }

    public string ComputeHex(Stream input)
    {
        return Convert.ToHexString(ComputeHash(input)).ToLowerInvariant();
    }

    public string ComputeHexFromText(string text, Encoding? encoding = null)
    {
        return Convert.ToHexString(ComputeHashFromText(text, encoding)).ToLowerInvariant();
    }

    public string ComputeHexFromFile(string path)
    {
        return Convert.ToHexString(ComputeHashFromFile(path)).ToLowerInvariant();
    }

    private static uint[] CreateTable()
    {
        var table = new uint[64];

        for (var index = 0; index < table.Length; index++)
        {
            table[index] = (uint)(Math.Abs(Math.Sin(index + 1)) * 4294967296d);
        }

        return table;
    }

    private static void ProcessBlock(ReadOnlySpan<byte> block, IncrementalState state)
    {
        Span<uint> words = stackalloc uint[16];

        for (var index = 0; index < words.Length; index++)
        {
            words[index] = BinaryPrimitives.ReadUInt32LittleEndian(block.Slice(index * 4, 4));
        }

        var a = state.A;
        var b = state.B;
        var c = state.C;
        var d = state.D;

        for (var index = 0; index < 64; index++)
        {
            uint function;
            var wordIndex = 0;

            if (index < 16)
            {
                function = (b & c) | (~b & d);
                wordIndex = index;
            }
            else if (index < 32)
            {
                function = (d & b) | (~d & c);
                wordIndex = (5 * index + 1) % 16;
            }
            else if (index < 48)
            {
                function = b ^ c ^ d;
                wordIndex = (3 * index + 5) % 16;
            }
            else
            {
                function = c ^ (b | ~d);
                wordIndex = (7 * index) % 16;
            }

            var temp = d;
            d = c;
            c = b;
            var rotated = RotateLeft(a + function + Table[index] + words[wordIndex], ShiftAmounts[index]);
            b = unchecked(b + rotated);
            a = temp;
        }

        state.A = unchecked(state.A + a);
        state.B = unchecked(state.B + b);
        state.C = unchecked(state.C + c);
        state.D = unchecked(state.D + d);
    }

    private static uint RotateLeft(uint value, int bits)
    {
        return (value << bits) | (value >> (32 - bits));
    }

    private sealed class IncrementalState
    {
        private readonly byte[] _buffer = new byte[64];
        private int _bufferLength;
        private ulong _totalLength;

        public uint A { get; set; } = 0x67452301;

        public uint B { get; set; } = 0xefcdab89;

        public uint C { get; set; } = 0x98badcfe;

        public uint D { get; set; } = 0x10325476;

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
                    ProcessBlock(_buffer, this);
                    _bufferLength = 0;
                }
            }

            while (data.Length >= 64)
            {
                ProcessBlock(data.Slice(0, 64), this);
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
            var bitLength = _totalLength * 8;
            _buffer[_bufferLength++] = 0x80;

            if (_bufferLength > 56)
            {
                Array.Clear(_buffer, _bufferLength, 64 - _bufferLength);
                ProcessBlock(_buffer, this);
                _bufferLength = 0;
            }

            Array.Clear(_buffer, _bufferLength, 56 - _bufferLength);
            BinaryPrimitives.WriteUInt64LittleEndian(_buffer.AsSpan(56, 8), bitLength);
            ProcessBlock(_buffer, this);

            var digest = new byte[16];
            BinaryPrimitives.WriteUInt32LittleEndian(digest.AsSpan(0, 4), A);
            BinaryPrimitives.WriteUInt32LittleEndian(digest.AsSpan(4, 4), B);
            BinaryPrimitives.WriteUInt32LittleEndian(digest.AsSpan(8, 4), C);
            BinaryPrimitives.WriteUInt32LittleEndian(digest.AsSpan(12, 4), D);
            return digest;
        }
    }
}