using Microsoft.Playwright;

namespace EduShopPlaywrightTests.POM;

public class NavBar
{
    private readonly IPage _page;

    public NavBar(IPage page) => _page = page;

    public ILocator UserDropdown => _page.Locator("nav a.dropdown-toggle");
    public ILocator WishlistLink => _page.Locator("nav a[href='/wishlist']");
    public ILocator CartLink => _page.Locator("nav a[href='/cart']");
    public ILocator CartBadge => _page.Locator("nav a[href='/cart'] span.badge");
    public ILocator OrdersLink => _page.Locator("nav a[href='/orders']");
    public ILocator LoginLink => _page.Locator("nav a[href='/login']");
}
