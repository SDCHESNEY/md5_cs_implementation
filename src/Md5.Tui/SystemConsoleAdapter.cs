namespace Md5.Tui;

internal sealed class SystemConsoleAdapter : IConsoleAdapter
{
    public void Clear()
    {
        Console.Clear();
    }

    public string? ReadLine()
    {
        return Console.ReadLine();
    }

    public void Write(string value)
    {
        Console.Write(value);
    }

    public void WriteLine(string value = "")
    {
        Console.WriteLine(value);
    }
}