using System.Text.RegularExpressions;
using EduShopPlaywrightTests.Helpers;
using EduShopPlaywrightTests.POM;

namespace EduShopPlaywrightTests.Tests;

[TestClass]
public class SecurityUiTests : CustomerSessionTestBase
{
    [TestMethod]
    public async Task PW_UI_05_CustomerCannotAccessAdmin()
    {
        var adminDashboard = new AdminDashboardPage(Page);

        await adminDashboard.OpenAsync();

        await Expect(Page).Not.ToHaveURLAsync(new Regex("/admin"));
        await Expect(adminDashboard.DashboardHeading).Not.ToBeVisibleAsync();
    }
}
