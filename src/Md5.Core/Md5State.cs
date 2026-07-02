using System.Buffers.Binary;

namespace Md5.Core;

internal sealed class Md5State
{
    public uint A { get; private set; } = 0x67452301;

    public uint B { get; private set; } = 0xefcdab89;

    public uint C { get; private set; } = 0x98badcfe;

    public uint D { get; private set; } = 0x10325476;

    public void ProcessBlock(ReadOnlySpan<byte> block)
    {
        Span<uint> words = stackalloc uint[16];

        for (var index = 0; index < words.Length; index++)
        {
            words[index] = BinaryPrimitives.ReadUInt32LittleEndian(block.Slice(index * 4, 4));
        }

        var a = A;
        var b = B;
        var c = C;
        var d = D;
        var shifts = Md5Constants.ShiftAmounts;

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
            var rotated = RotateLeft(a + function + Md5Constants.Table[index] + words[wordIndex], shifts[index]);
            b = unchecked(b + rotated);
            a = temp;
        }

        A = unchecked(A + a);
        B = unchecked(B + b);
        C = unchecked(C + c);
        D = unchecked(D + d);
    }

    private static uint RotateLeft(uint value, int bits)
    {
        return (value << bits) | (value >> (32 - bits));
    }
}