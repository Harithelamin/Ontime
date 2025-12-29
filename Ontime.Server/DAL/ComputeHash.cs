using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;
using System.Text;

namespace Ontime.Server.DAL
{
    public class ComputeHash
    {
        // Using HashAlgorithm.ComputeHash Method
        // https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.hashalgorithm.computehash?view=net-8.0
        public static string GetHash(HashAlgorithm hashAlgorithm, string input)
        {

            // Convert the input string to a byte array and compute the hash.
            byte[] data = hashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(input));

            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            var sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }

        // Verify a hash against a string.
        public static bool VerifyHash(HashAlgorithm hashAlgorithm, string input, string hash)
        {
            // Hash the input.
            var hashOfInput = GetHash(hashAlgorithm, input);

            // Create a StringComparer an compare the hashes.
            StringComparer comparer = StringComparer.OrdinalIgnoreCase;

            return comparer.Compare(hashOfInput, hash) == 0;
        }
        // The example displays the following output:
        //    The SHA256 hash of Hello World! is: 7f83b1657ff1fc53b92dc18148a1d65dfc2d4b1fa3d677284addd200126d9069.
        //    Verifying the hash...
        //    The hashes are the same.



        // More security fuction
        //Important Security Methods
        // derive a 256-bit subkey (use HMACSHA256 with 100,000 iterations)
        public static byte[] Hash(string passord, byte[] salt)
        {
            return KeyDerivation.Pbkdf2(
                               password: passord,
                               salt: salt,
                               prf: KeyDerivationPrf.HMACSHA512,
                               iterationCount: 1000,
                               numBytesRequested: 32);
        }

        // derive a 256-bit subkey (use HMACSHA256 with 100,000 iterations)
        public static string HashString(string passord, byte[] salt)
        {
            return Convert.ToBase64String(KeyDerivation.Pbkdf2(
                               password: passord,
                               salt: salt,
                               prf: KeyDerivationPrf.HMACSHA512,
                               iterationCount: 1000,
                               numBytesRequested: 32));
        }
        public static string GenerateSalt(int nSalt)
        {
            var saltBytes = new byte[nSalt];
            using (var provider = new RNGCryptoServiceProvider())
            {
                provider.GetNonZeroBytes(saltBytes);
            }

            return Convert.ToBase64String(saltBytes);
        }
        public static bool ConfirmPassword(string password, byte[] salt)
        {
            byte[] passwordHash = Hash(password, salt);

            return passwordHash.SequenceEqual(passwordHash);
        }
        public static byte[] LagSalt()
        {
            var csp = new RNGCryptoServiceProvider();
            var salt = new byte[24];
            csp.GetBytes(salt);
            return salt;
        }
    }
}
