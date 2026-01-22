using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Kursovai.ViewModel.HintAndPassword
{
    public class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        internal const int Iterations = 10000;
        internal static readonly HashAlgorithmName _hashAlgorithmName = HashAlgorithmName.SHA256;
        private const char SaltDelimeter = ';';
        public string Hash(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty");

            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                _hashAlgorithmName,
                KeySize);

            return $"{Convert.ToBase64String(salt)};{Convert.ToBase64String(hash)}";
        }
        public bool Validate(string passwordHash, string inputPassword)
        {
            if (string.IsNullOrWhiteSpace(inputPassword))
                return false;

            if (string.IsNullOrWhiteSpace(passwordHash))
                return false;

            var parts = passwordHash.Split(SaltDelimeter);
            if (parts.Length != 2)
                return false;

            try
            {
                var salt = Convert.FromBase64String(parts[0]);
                var hash = Convert.FromBase64String(parts[1]);

                var inputHash = Rfc2898DeriveBytes.Pbkdf2(
                    inputPassword,
                    salt,
                    Iterations,
                    _hashAlgorithmName,
                    hash.Length);

                return CryptographicOperations.FixedTimeEquals(hash, inputHash);
            }
            catch (FormatException) 
            {
                return false;
            }
        }
    }
}
