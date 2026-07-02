namespace Md5.Core;

internal static class Md5Constants
{
    public static readonly uint[] Table = CreateTable();

    public static ReadOnlySpan<int> ShiftAmounts =>
    [
        7, 12, 17, 22, 7, 12, 17, 22, 7, 12, 17, 22, 7, 12, 17, 22,
        5, 9, 14, 20, 5, 9, 14, 20, 5, 9, 14, 20, 5, 9, 14, 20,
        4, 11, 16, 23, 4, 11, 16, 23, 4, 11, 16, 23, 4, 11, 16, 23,
        6, 10, 15, 21, 6, 10, 15, 21, 6, 10, 15, 21, 6, 10, 15, 21
    ];

    private static uint[] CreateTable()
    {
        var table = new uint[64];

        for (var index = 0; index < table.Length; index++)
        {
            table[index] = (uint)(Math.Abs(Math.Sin(index + 1)) * 4294967296d);
        }

        return table;
    }
}