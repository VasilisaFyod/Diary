using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace Kursovai
{
    public static class EncryptionHelper
    {
        private const int MaxInputSize = 10_000_000; 
        private static readonly byte[] Salt = { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 };
        private const string ApplicationSalt = "your_application_salt_value";

        public static string Encrypt(string clearText)
        {
            if (clearText == null)
                throw new ArgumentNullException(nameof(clearText));

            if (clearText.Length > MaxInputSize)
                throw new ArgumentException($"Превышен максимальный размер данных ({MaxInputSize} байт)");

            try
            {
                var encryptionKey = GetUserEncryptionKey();
                byte[] clearBytes = Encoding.UTF8.GetBytes(clearText);

                using (Aes encryptor = Aes.Create())
                {
                    var pdb = new Rfc2898DeriveBytes(encryptionKey, Salt);
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);

                    using (var ms = new MemoryStream())
                    {
                        using (var cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(clearBytes, 0, clearBytes.Length);
                        }
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка шифрования: {ex}");
                throw new CryptographicException("Ошибка при шифровании данных", ex);
            }
        }

        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return cipherText;

            try
            {
                var encryptionKey = GetUserEncryptionKey();
                byte[] cipherBytes = Convert.FromBase64String(cipherText);

                using (Aes encryptor = Aes.Create())
                {
                    var pdb = new Rfc2898DeriveBytes(encryptionKey, Salt);
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);

                    using (var ms = new MemoryStream())
                    {
                        using (var cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                        }
                        return Encoding.UTF8.GetString(ms.ToArray());
                    }
                }
            }
            catch (FormatException)
            {
                Debug.WriteLine("Неверный формат base64 строки");
                throw;
            }
            catch (CryptographicException ex)
            {
                Debug.WriteLine($"Ошибка дешифровки: {ex}");

                if (cipherText?.TrimStart().StartsWith("<") == true)
                    throw new CryptographicException("Ошибка дешифровки XML/XAML данных. Возможно неверный ключ.", ex);

                throw;
            }
        }

        public static string EncryptXml(string xmlContent)
        {
            if (string.IsNullOrWhiteSpace(xmlContent))
                return xmlContent;

            try
            {
                xmlContent = xmlContent.Trim();
                if (!IsValidXml(xmlContent))
                    throw new ArgumentException("Некорректный XML формат");

                return Encrypt(xmlContent);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка шифрования XML: {ex}");
                throw new CryptographicException("Ошибка при шифровании XML", ex);
            }
        }

        public static string DecryptXml(string encryptedXml)
        {
            try
            {
                var decrypted = Decrypt(encryptedXml);
                if (!IsValidXml(decrypted))
                    throw new CryptographicException("Дешифрованные данные не являются валидным XML");

                return decrypted;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка дешифровки XML: {ex}");
                throw new CryptographicException("Ошибка при дешифровке XML", ex);
            }
        }

        private static bool IsValidXml(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml))
                return false;

            try
            {
                if (!xml.TrimStart().StartsWith("<"))
                    return false;

                new XmlDocument().LoadXml(xml);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string GetUserEncryptionKey()
        {
            if (App.CurrentUser == null)
                throw new InvalidOperationException("Пользователь не аутентифицирован");

            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(
                    Encoding.UTF8.GetBytes(App.CurrentUser.Login + ApplicationSalt));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}