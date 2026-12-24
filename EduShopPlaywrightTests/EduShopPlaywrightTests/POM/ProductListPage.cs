using Microsoft.Playwright;

namespace EduShopPlaywrightTests.POM;

public class ProductListPage
{
    private readonly IPage _page;

    public ProductListPage(IPage page) => _page = page;

    public ILocator ProductCards => _page.Locator("div.card.product-card");
    public ILocator CardTitles => _page.Locator("div.card.product-card h6.card-title");

    // PW-R3: Use Filter to find elements inside a repeated product card
    public ILocator GetProductCard(string productName) =>
        ProductCards.Filter(
            new() { Has = _page.Locator("h6.card-title", new() { HasTextString = productName }) }
        );

    public ILocator GetAddToCartButton(string productName) =>
        GetProductCard(productName).GetByRole(AriaRole.Button, new() { Name = "Add" });

    public ILocator GetAddToWishlistButton(string productName) =>
        GetProductCard(productName).Locator("button.btn-outline-danger");

    public async Task AddToCartAsync(string productName) =>
        await GetAddToCartButton(productName).ClickAsync();

    public async Task AddToWishlistAsync(string productName) =>
        await GetAddToWishlistButton(productName).ClickAsync();
}
