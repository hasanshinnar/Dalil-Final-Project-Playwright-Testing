using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.POM;

public class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page) => _page = page;

    public ILocator EmailInput => _page.Locator("input[formcontrolname='email']");
    public ILocator PasswordInput => _page.Locator("input[formcontrolname='password']");
    public ILocator SubmitButton => _page.Locator("button[type='submit']");
    public ILocator ErrorMessages => _page.Locator("div.alert-danger, div.invalid-feedback");

    public async Task OpenAsync()
    {
        await _page.GotoAsync($"{TestSettings.BaseUrl}/login");
        await EmailInput.WaitForAsync();
    }

    public async Task LoginAsync(string email, string password)
    {
        await EmailInput.FillAsync(email);
        await PasswordInput.FillAsync(password);
        await SubmitButton.ClickAsync();
    }
}
