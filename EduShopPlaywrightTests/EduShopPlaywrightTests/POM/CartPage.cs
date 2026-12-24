using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.POM;

public class CartPage
{
    private readonly IPage _page;

    public CartPage(IPage page) => _page = page;

    public ILocator LoadingSpinner => _page.Locator("div.spinner-overlay");
    public ILocator ProceedToCheckoutLink =>
        _page.GetByRole(AriaRole.Link, new() { Name = "Proceed to Checkout" });
    public ILocator OrderSummaryTotal =>
        _page
            .Locator("div.card", new() { HasTextString = "Order Summary" })
            .Locator("div.fw-bold span")
            .Nth(1);

    public ILocator GetCartItemTitle(string productName) =>
        _page.Locator("div.card-body h6", new() { HasTextString = productName });

    public async Task OpenAsync()
    {
        await _page.GotoAsync($"{TestSettings.BaseUrl}/cart");
        await LoadingSpinner.WaitForAsync(new() { State = WaitForSelectorState.Hidden });
    }

    public async Task ProceedToCheckoutAsync() => await ProceedToCheckoutLink.ClickAsync();
}
