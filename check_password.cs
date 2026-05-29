using System.Security.Cryptography;

class Program
{
    static void Main()
    {
        string password = "Admin@123";
        string salt = "bG9naXN0aWNzLWRlbW8tc2FsdCEh"; // base64
        string expectedHash = "S7hdMyi3GalkkT1c2/y1NYKeeh2sInDVV1/zTqCWosw=";

        var saltBytes = Convert.FromBase64String(salt);
        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 100000, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(32);
        var hashBase64 = Convert.ToBase64String(hash);

        Console.WriteLine($"Computed hash: {hashBase64}");
        Console.WriteLine($"Expected hash: {expectedHash}");
        Console.WriteLine($"Match: {hashBase64 == expectedHash}");
    }
}</content>
<parameter name="filePath">d:\Logistics\check_password.cs