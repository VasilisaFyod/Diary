using Kursovai.ViewModel.HintAndPassword;
using System;
using System.Security.Cryptography;
using Xunit;

namespace KursovaiTests
{
    public class PasswordHasherTests
    {
        private readonly PasswordHasher _hasher = new PasswordHasher();
        private const string TestPassword = "Password123!";
        private const string WrongPassword = "Password456!";

        [Fact]
        public void Hash_ValidPassword_ReturnsNonEmptyString()
        {
            // Act
            var hash = _hasher.Hash(TestPassword);

            // Assert
            Assert.NotNull(hash);
            Assert.NotEmpty(hash);
            Assert.Contains(';', hash);
        }

        [Fact]
        public void Hash_EmptyPassword_ThrowsArgumentException()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => _hasher.Hash(""));
            Assert.Throws<ArgumentException>(() => _hasher.Hash(null));
            Assert.Throws<ArgumentException>(() => _hasher.Hash("   "));
        }

        [Fact]
        public void Validate_CorrectPassword_ReturnsTrue()
        {
            // Arrange
            var hash = _hasher.Hash(TestPassword);

            // Act
            var isValid = _hasher.Validate(hash, TestPassword);

            // Assert
            Assert.True(isValid);
        }

        [Fact]
        public void Validate_WrongPassword_ReturnsFalse()
        {
            // Arrange
            var hash = _hasher.Hash(TestPassword);

            // Act
            var isValid = _hasher.Validate(hash, WrongPassword);

            // Assert
            Assert.False(isValid);
        }

        [Fact]
        public void Hash_SamePassword_DifferentHashes()
        {
            // Act
            var hash1 = _hasher.Hash(TestPassword);
            var hash2 = _hasher.Hash(TestPassword);

            // Assert
            Assert.NotEqual(hash1, hash2);
        }

        [Fact]
        public void Hash_And_Validate_LongPassword()
        {
            // Arrange
            var longPassword = new string('a', 1000);

            // Act
            var hash = _hasher.Hash(longPassword);
            var isValid = _hasher.Validate(hash, longPassword);

            // Assert
            Assert.True(isValid);
        }

        [Fact]
        public void Validate_InvalidHashFormat_ReturnsFalse()
        {
            //Arrange
            var invalidHash = "invalid_format";

            //Act
            Assert.False(_hasher.Validate(invalidHash, TestPassword));
        }
    }
}