using System.Text.RegularExpressions;
using EduShopPlaywrightTests.Config;
using EduShopPlaywrightTests.Helpers;
using EduShopPlaywrightTests.POM;

namespace EduShopPlaywrightTests.Tests;

[TestClass]
public class AccountUiTests : PlaywrightUiTestBase
{
    [TestMethod]
    [DataRow(TestSettings.CustomerEmail, TestSettings.CustomerPassword, true, "")]
    [DataRow(TestSettings.CustomerEmail, "WrongPassword123!", false, "Invalid")]
    [DataRow("", "", false, "required")]
    public async Task PW_UI_01_LoginDataDriven(
        string email,
        string password,
        bool expectSuccess,
        string expectedErrorFragment
    )
    {
        var loginPage = new LoginPage(Page);
        var navBar = new NavBar(Page);

        await loginPage.OpenAsync();
        await loginPage.LoginAsync(email, password);

        if (expectSuccess)
        {
            await Expect(navBar.UserDropdown).ToBeVisibleAsync();
            await Expect(Page).Not.ToHaveURLAsync(new Regex("/login"));
        }
        else
        {
            await Expect(loginPage.ErrorMessages.First).ToBeVisibleAsync();
            await Expect(loginPage.ErrorMessages.First)
                .ToContainTextAsync(expectedErrorFragment, new() { IgnoreCase = true });
        }
    }
}
