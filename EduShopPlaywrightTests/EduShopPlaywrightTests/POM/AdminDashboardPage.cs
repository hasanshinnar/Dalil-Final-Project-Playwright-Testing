using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.POM;

public class AdminDashboardPage
{
    private readonly IPage _page;

    public AdminDashboardPage(IPage page) => _page = page;

    public ILocator DashboardHeading =>
        _page.GetByRole(AriaRole.Heading, new() { Name = "Admin Dashboard" });

    public async Task OpenAsync() => await _page.GotoAsync($"{TestSettings.BaseUrl}/admin");
}
