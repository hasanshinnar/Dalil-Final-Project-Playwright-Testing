using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.POM;

public class HomePage
{
    private readonly IPage _page;

    public HomePage(IPage page) => _page = page;

    public ILocator SearchInput =>
        _page.GetByPlaceholder("Search for textbooks, courses, supplies...");
    public ILocator SearchButton =>
        _page.Locator("div.hero-search").GetByRole(AriaRole.Button, new() { Name = "Search" });
    public ILocator ProductsFoundLabel => _page.Locator("div.filter-bar div.text-end");
    public ILocator LoadingSpinner => _page.Locator("div.spinner-overlay");
    public ILocator SuccessAlert => _page.Locator("div.alert.alert-success");

    public async Task OpenAsync()
    {
        await _page.GotoAsync(TestSettings.BaseUrl);
        await LoadingSpinner.WaitForAsync(new() { State = WaitForSelectorState.Hidden });
        await ProductsFoundLabel.WaitForAsync();
    }

    public async Task SearchAsync(string keyword)
    {
        await SearchInput.FillAsync(keyword);
        await SearchButton.ClickAsync();
        await LoadingSpinner.WaitForAsync(new() { State = WaitForSelectorState.Hidden });
    }
}
