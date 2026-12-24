using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.POM;

public class WishlistPage
{
    private readonly IPage _page;

    public WishlistPage(IPage page) => _page = page;

    public ILocator LoadingSpinner => _page.Locator("div.spinner-overlay");
    public ILocator EmptyHeading =>
        _page.GetByRole(AriaRole.Heading, new() { Name = "Your wishlist is empty" });
    public ILocator CardTitles => _page.Locator("div.card.product-card h6.card-title");

    public ILocator GetProductTitle(string productName) =>
        CardTitles.Filter(new() { HasTextString = productName });

    public async Task OpenAsync()
    {
        await _page.GotoAsync($"{TestSettings.BaseUrl}/wishlist");
        await LoadingSpinner.WaitForAsync(new() { State = WaitForSelectorState.Hidden });
    }
}
