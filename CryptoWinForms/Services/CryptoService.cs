using System.Security.Cryptography;
using System.Text;

namespace CryptoWinForms.Services;

public interface ICryptoService
{
    (string CipherText, string IV) AesEncrypt(string plainText, string password);
    string AesDecrypt(string cipherText, string iv, string password);

    (string PublicKey, string PrivateKey) RsaGenerateKeys();
    string RsaEncrypt(string plainText, string publicKeyXml);
    string RsaDecrypt(string cipherText, string privateKeyXml);
}

public class CryptoService : ICryptoService
{

    public (string CipherText, string IV) AesEncrypt(string plainText, string password)
    {
        using var aes = Aes.Create();
        var key = DeriveKey(password);
        aes.Key = key;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream();
        using var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
        using var sw = new StreamWriter(cs);
        sw.Write(plainText);
        sw.Close(); 
        
        return (Convert.ToBase64String(ms.ToArray()), Convert.ToBase64String(aes.IV));
    }

    public string AesDecrypt(string cipherText, string iv, string password)
    {
        try
        {
            using var aes = Aes.Create();
            var key = DeriveKey(password);
            aes.Key = key;
            aes.IV = Convert.FromBase64String(iv);

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream(Convert.FromBase64String(cipherText));
            using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var sr = new StreamReader(cs);
            return sr.ReadToEnd();
        }
        catch
        {
            return "Erro: Não foi possível descriptografar (Senha ou IV incorretos).";
        }
    }

    private byte[] DeriveKey(string password)
    {
        var salt = Encoding.UTF8.GetBytes("SaltFixoParaAulaDeSeguranca"); 
        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
        return pbkdf2.GetBytes(32); // AES-256
    }

    public (string PublicKey, string PrivateKey) RsaGenerateKeys()
    {
        using var rsa = RSA.Create(2048);
        
        var privateKey = Convert.ToBase64String(rsa.ExportPkcs8PrivateKey());
        var publicKey = Convert.ToBase64String(rsa.ExportSubjectPublicKeyInfo());

        return (publicKey, privateKey);
    }

    public string RsaEncrypt(string plainText, string publicKeyBase64)
    {
        using var rsa = RSA.Create();
        rsa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKeyBase64), out _);
        
        var data = Encoding.UTF8.GetBytes(plainText);
        var cipher = rsa.Encrypt(data, RSAEncryptionPadding.Pkcs1);
        return Convert.ToBase64String(cipher);
    }

    public string RsaDecrypt(string cipherText, string privateKeyBase64)
    {
        try 
        {
            using var rsa = RSA.Create();
            rsa.ImportPkcs8PrivateKey(Convert.FromBase64String(privateKeyBase64), out _);
            
            var cipher = Convert.FromBase64String(cipherText);
            var data = rsa.Decrypt(cipher, RSAEncryptionPadding.Pkcs1);
            return Encoding.UTF8.GetString(data);
        }
        catch
        {
            return "Erro: Falha na descriptografia (Chave incorreta).";
        }
    }
}
