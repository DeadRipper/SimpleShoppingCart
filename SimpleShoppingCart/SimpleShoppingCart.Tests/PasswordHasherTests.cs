using System.Security.Cryptography;
using SimpleShoppingCart.Helpers;

namespace SimpleShoppingCart.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void Hash_ReturnsVersionedFormat()
    {
        var hash = PasswordHasher.Hash("secret");

        var parts = hash.Split('.');
        Assert.Equal(4, parts.Length);
        Assert.Equal("v1", parts[0]);
        Assert.Equal("210000", parts[1]);
        Assert.True(hash.Length < 200); // must fit the widened Password column
    }

    [Fact]
    public void Hash_SamePasswordTwice_ProducesDifferentHashes()
    {
        Assert.NotEqual(PasswordHasher.Hash("secret"), PasswordHasher.Hash("secret"));
    }

    [Fact]
    public void Hash_EmptyPassword_Throws()
    {
        Assert.Throws<ArgumentException>(() => PasswordHasher.Hash(""));
    }

    [Fact]
    public void Verify_CorrectPassword_ReturnsTrueWithoutRehash()
    {
        var hash = PasswordHasher.Hash("secret");

        Assert.True(PasswordHasher.Verify("secret", hash, out var needsRehash));
        Assert.False(needsRehash);
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        var hash = PasswordHasher.Hash("secret");

        Assert.False(PasswordHasher.Verify("other", hash, out _));
    }

    [Fact]
    public void Verify_LegacyPlaintext_CorrectPassword_ReturnsTrueAndNeedsRehash()
    {
        Assert.True(PasswordHasher.Verify("plain", "plain", out var needsRehash));
        Assert.True(needsRehash);
    }

    [Fact]
    public void Verify_LegacyPlaintext_WrongPassword_ReturnsFalse()
    {
        Assert.False(PasswordHasher.Verify("nope", "plain", out var needsRehash));
        Assert.False(needsRehash);
    }

    [Fact]
    public void Verify_HashWithOutdatedIterations_SucceedsAndNeedsRehash()
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2("secret", salt, 1000, HashAlgorithmName.SHA256, 32);
        var stored = $"v1.1000.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";

        Assert.True(PasswordHasher.Verify("secret", stored, out var needsRehash));
        Assert.True(needsRehash);
    }

    [Theory]
    [InlineData("", "stored")]
    [InlineData("secret", "")]
    public void Verify_EmptyInput_ReturnsFalse(string password, string stored)
    {
        Assert.False(PasswordHasher.Verify(password, stored, out var needsRehash));
        Assert.False(needsRehash);
    }
}
