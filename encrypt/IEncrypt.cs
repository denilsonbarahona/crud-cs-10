

namespace Course1.Encrypt;

public interface IEncrypt
{
    public string Hash(string value);
    public bool Verify(string value, string hash);
}