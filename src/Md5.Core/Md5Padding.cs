using System.Buffers.Binary;

namespace Md5.Core;

internal static class Md5Padding
{
    public static byte[] CreateFinalBlocks(ReadOnlySpan<byte> remainingBytes, ulong totalLengthBytes)
    {
        var finalLength = remainingBytes.Length < 56 ? 64 : 128;
        var finalBlocks = new byte[finalLength];

        remainingBytes.CopyTo(finalBlocks);
        finalBlocks[remainingBytes.Length] = 0x80;
        BinaryPrimitives.WriteUInt64LittleEndian(finalBlocks.AsSpan(finalLength - 8, 8), totalLengthBytes * 8);

        return finalBlocks;
    }
}