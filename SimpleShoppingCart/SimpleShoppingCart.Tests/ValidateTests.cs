using Microsoft.Extensions.Logging.Abstractions;
using SimpleShoppingCart.Helpers;
using SimpleShoppingCart.Models;

namespace SimpleShoppingCart.Tests;

public class ValidateTests
{
    private static Validate NewValidator() => new(NullLogger<Validate>.Instance);

    [Theory]
    [InlineData("", "pass", "pass")]
    [InlineData("anna", "", "pass")]
    [InlineData("anna", "pass", "")]
    [InlineData("  ", "pass", "pass")]
    public async Task IsContainsItem_MissingRequiredField_ReturnsFalse(string login, string password, string confirm)
    {
        var model = new RegistrationUserModel { Login = login, Password = password, ConfirmPassword = confirm };

        Assert.False(await NewValidator().IsContainsItem(model));
    }

    [Fact]
    public async Task IsContainsItem_AllRequiredFieldsPresent_ReturnsTrue()
    {
        var model = new RegistrationUserModel { Login = "anna", Password = "pass", ConfirmPassword = "pass" };

        Assert.True(await NewValidator().IsContainsItem(model));
    }
}
