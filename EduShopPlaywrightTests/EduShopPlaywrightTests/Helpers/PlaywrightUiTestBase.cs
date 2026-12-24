using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;

namespace EduShopPlaywrightTests.Helpers;

public abstract class PlaywrightUiTestBase : PageTest
{
    [TestInitialize]
    public async Task BaseTestInitializeAsync()
    {
        await AuthStateSetup.EnsureAuthStatesAsync(Playwright, Browser);

        Page.SetDefaultTimeout(TestSettings.DefaultTimeoutMs);
        await Context.Tracing.StartAsync(
            new()
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true,
            }
        );
    }

    [TestCleanup]
    public async Task BaseTestCleanupAsync()
    {
        if (Context == null || Page == null)
        {
            return;
        }

        bool failed = TestContext.CurrentTestOutcome != UnitTestOutcome.Passed;
        if (failed)
        {
            Directory.CreateDirectory(TestSettings.TracesFolder);
            string testName = TestContext.TestName ?? "UnknownTest";
            string safeName = string.Join("_", testName.Split(Path.GetInvalidFileNameChars()));
            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

            string tracePath = Path.Combine(
                TestSettings.TracesFolder,
                $"{safeName}_{stamp}_trace.zip"
            );
            string screenshotPath = Path.Combine(
                TestSettings.TracesFolder,
                $"{safeName}_{stamp}.png"
            );

            await Context.Tracing.StopAsync(new() { Path = tracePath });
            await Page.ScreenshotAsync(new() { Path = screenshotPath, FullPage = true });

            TestContext.AddResultFile(tracePath);
            TestContext.AddResultFile(screenshotPath);
        }
        else
        {
            await Context.Tracing.StopAsync();
        }
    }
}

public abstract class CustomerSessionTestBase : PlaywrightUiTestBase
{
    public override BrowserNewContextOptions ContextOptions() =>
        new() { StorageStatePath = TestSettings.CustomerStorageStatePath };
}
