using Microsoft.Playwright;

namespace EduShopPlaywrightTests.Helpers;

[TestClass]
public static class AssemblyHooks
{
    [AssemblyInitialize]
    public static async Task AssemblyInitializeAsync(TestContext _)
    {
        using var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await AuthStateSetup.EnsureAuthStatesAsync(playwright, browser);
    }
}
