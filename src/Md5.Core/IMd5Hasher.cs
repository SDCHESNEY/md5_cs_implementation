using System.Text;

namespace Md5.Core;

public interface IMd5Hasher
{
    byte[] ComputeHash(byte[] input);
    byte[] ComputeHash(Stream input);
    byte[] ComputeHashFromText(string text, Encoding? encoding = null);
    byte[] ComputeHashFromFile(string path);
    string ComputeHex(byte[] input);
    string ComputeHex(Stream input);
    string ComputeHexFromText(string text, Encoding? encoding = null);
    string ComputeHexFromFile(string path);
}