using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using SimpleShoppingCart.Data;
using SimpleShoppingCart.Helpers;
using SimpleShoppingCart.Models;
using SimpleShoppingCart.Models.DBModels;

namespace SimpleShoppingCart.Tests;

public class DBWorkerTests
{
    private static SimpleShoppingCartContext NewContext()
    {
        var options = new DbContextOptionsBuilder<SimpleShoppingCartContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new SimpleShoppingCartContext(options);
    }

    private static DBWorker NewWorker(SimpleShoppingCartContext context) =>
        new(context, NullLogger<DBWorker>.Instance);

    private static async Task SeedUser(SimpleShoppingCartContext context, string login, string storedPassword)
    {
        context.LoginModel.Add(new LoginModel { Login = login, Password = storedPassword });
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task SaveDataInDB_StoresHashNotPlaintext()
    {
        using var context = NewContext();
        var worker = NewWorker(context);

        await worker.SaveDataInDB(new RegistrationUserModel
        {
            Login = "anna",
            Password = "secret",
            ConfirmPassword = "secret",
            Email = "anna@example.com"
        });

        var saved = await context.LoginModel.SingleAsync();
        Assert.NotEqual("secret", saved.Password);
        Assert.StartsWith("v1.", saved.Password);
        Assert.True(PasswordHasher.Verify("secret", saved.Password, out _));
    }

    [Fact]
    public async Task UserExists_ReturnsTrueOnlyForExistingLogin()
    {
        using var context = NewContext();
        await SeedUser(context, "anna", PasswordHasher.Hash("secret"));
        var worker = NewWorker(context);

        Assert.True(await worker.UserExists("anna"));
        Assert.False(await worker.UserExists("bob"));
    }

    [Fact]
    public async Task ValidateCredentials_CorrectPair_ReturnsTrue()
    {
        using var context = NewContext();
        await SeedUser(context, "anna", PasswordHasher.Hash("secret"));

        Assert.True(await NewWorker(context).ValidateCredentials("anna", "secret"));
    }

    [Fact]
    public async Task ValidateCredentials_WrongPassword_ReturnsFalse()
    {
        using var context = NewContext();
        await SeedUser(context, "anna", PasswordHasher.Hash("secret"));

        Assert.False(await NewWorker(context).ValidateCredentials("anna", "wrong"));
    }

    [Fact]
    public async Task ValidateCredentials_UnknownLogin_ReturnsFalse()
    {
        using var context = NewContext();
        await SeedUser(context, "anna", PasswordHasher.Hash("secret"));

        Assert.False(await NewWorker(context).ValidateCredentials("ghost", "secret"));
    }

    [Fact]
    public async Task ValidateCredentials_LoginOfOneUserWithPasswordOfAnother_ReturnsFalse()
    {
        // Regression: sign-in used to pass when the login OR any user's password matched.
        using var context = NewContext();
        await SeedUser(context, "anna", PasswordHasher.Hash("anna-pass"));
        await SeedUser(context, "bob", PasswordHasher.Hash("bob-pass"));

        Assert.False(await NewWorker(context).ValidateCredentials("anna", "bob-pass"));
    }

    [Fact]
    public async Task ValidateCredentials_LegacyPlaintextPassword_IsRehashedAfterSuccessfulSignIn()
    {
        using var context = NewContext();
        await SeedUser(context, "anna", "plain");
        var worker = NewWorker(context);

        Assert.True(await worker.ValidateCredentials("anna", "plain"));

        var saved = await context.LoginModel.SingleAsync();
        Assert.StartsWith("v1.", saved.Password);
        Assert.True(await worker.ValidateCredentials("anna", "plain"));
    }

    [Fact]
    public async Task CheckAdminAuth_AdminWithCorrectPassword_ReturnsTrue()
    {
        using var context = NewContext();
        await SeedUser(context, "admin", PasswordHasher.Hash("admin-pass"));

        Assert.True(await NewWorker(context).CheckAdminAuth("admin", "admin-pass"));
    }

    [Fact]
    public async Task CheckAdminAuth_NonAdminOrWrongAdminPassword_ReturnsFalse()
    {
        // Regression: admin access used to be granted for the admin password with any login.
        using var context = NewContext();
        await SeedUser(context, "admin", PasswordHasher.Hash("admin-pass"));
        await SeedUser(context, "anna", PasswordHasher.Hash("anna-pass"));
        var worker = NewWorker(context);

        Assert.False(await worker.CheckAdminAuth("anna", "anna-pass"));
        Assert.False(await worker.CheckAdminAuth("anna", "admin-pass"));
        Assert.False(await worker.CheckAdminAuth("admin", "anna-pass"));
    }
}
