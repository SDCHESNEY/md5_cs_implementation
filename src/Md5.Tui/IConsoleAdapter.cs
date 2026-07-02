namespace Md5.Tui;

public interface IConsoleAdapter
{
    void Clear();

    string? ReadLine();

    void Write(string value);

    void WriteLine(string value = "");
}