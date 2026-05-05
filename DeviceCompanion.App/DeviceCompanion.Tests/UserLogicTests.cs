using Xunit;
using DeviceCompanion.Business;

namespace DeviceCompanion.Tests;

public class UserLogicTests
{
    [Fact]
    public void Login_WithEmptyUsername_ReturnsFalse()
    {
        string username = "";
        string password = "password123";

        bool result = AuthService.ValidateLogin(username, password);

        Assert.False(result);
    }

    [Theory]
    [InlineData(50, 70)]
    [InlineData(120, 0)]
    public void CalculateRemainingProtein_ReturnsCorrectAmount(int consumed, int expected)
    {
        int remaining = NutritionService.GetRemainingProtein(consumed);

        Assert.Equal(expected, remaining);
    }
}