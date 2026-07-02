using System.Buffers.Binary;

namespace Md5.Core;

internal static class DigestFormatter
{
    public static byte[] ToByteArray(Md5State state)
    {
        var digest = new byte[16];

        BinaryPrimitives.WriteUInt32LittleEndian(digest.AsSpan(0, 4), state.A);
        BinaryPrimitives.WriteUInt32LittleEndian(digest.AsSpan(4, 4), state.B);
        BinaryPrimitives.WriteUInt32LittleEndian(digest.AsSpan(8, 4), state.C);
        BinaryPrimitives.WriteUInt32LittleEndian(digest.AsSpan(12, 4), state.D);

        return digest;
    }

    public static string ToLowerHex(ReadOnlySpan<byte> digest)
    {
        return Convert.ToHexString(digest).ToLowerInvariant();
    }
}