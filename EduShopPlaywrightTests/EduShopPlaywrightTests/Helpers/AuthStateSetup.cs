using EduShopPlaywrightTests.Config;
using EduShopPlaywrightTests.POM;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.Helpers;

public static class AuthStateSetup
{
    private static readonly SemaphoreSlim InitLock = new(1, 1);
    private static bool _initialized;

    public static async Task EnsureAuthStatesAsync(IPlaywright playwright, IBrowser browser)
    {
        if (
            _initialized
            && File.Exists(TestSettings.CustomerStorageStatePath)
            && File.Exists(TestSettings.AdminStorageStatePath)
        )
        {
            return;
        }

        await InitLock.WaitAsync();
        try
        {
            if (
                _initialized
                && File.Exists(TestSettings.CustomerStorageStatePath)
                && File.Exists(TestSettings.AdminStorageStatePath)
            )
            {
                return;
            }

            Directory.CreateDirectory(TestSettings.AuthStateFolder);

            // Ensure customer account exists via API
            await using var api = await playwright.APIRequest.NewContextAsync(
                new() { BaseURL = TestSettings.ApiBaseUrl.TrimEnd('/') + "/" }
            );

            var loginResp = await api.PostAsync(
                "Auth/login",
                new()
                {
                    DataObject = new
                    {
                        email = TestSettings.CustomerEmail,
                        password = TestSettings.CustomerPassword,
                    },
                }
            );

            if (!loginResp.Ok)
            {
                await api.PostAsync(
                    "Auth/register",
                    new()
                    {
                        DataObject = new
                        {
                            firstName = TestSettings.CustomerFirstName,
                            lastName = TestSettings.CustomerLastName,
                            email = TestSettings.CustomerEmail,
                            password = TestSettings.CustomerPassword,
                            confirmPassword = TestSettings.CustomerPassword,
                        },
                    }
                );
            }

            await SaveUiSessionAsync(
                browser,
                TestSettings.CustomerEmail,
                TestSettings.CustomerPassword,
                TestSettings.CustomerStorageStatePath
            );
            await SaveUiSessionAsync(
                browser,
                TestSettings.AdminEmail,
                TestSettings.AdminPassword,
                TestSettings.AdminStorageStatePath
            );

            _initialized = true;
        }
        finally
        {
            InitLock.Release();
        }
    }

    private static async Task SaveUiSessionAsync(
        IBrowser browser,
        string email,
        string password,
        string outputPath
    )
    {
        await using var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();
        var loginPage = new LoginPage(page);
        var navBar = new NavBar(page);

        await loginPage.OpenAsync();
        await loginPage.LoginAsync(email, password);
        await navBar.UserDropdown.WaitForAsync(new() { Timeout = TestSettings.DefaultTimeoutMs });

        await context.StorageStateAsync(new() { Path = outputPath });
    }
}
