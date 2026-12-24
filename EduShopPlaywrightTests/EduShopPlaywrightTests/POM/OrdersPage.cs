using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.POM;

public class OrdersPage
{
    private readonly IPage _page;

    public OrdersPage(IPage page) => _page = page;

    public ILocator LoadingSpinner => _page.Locator("div.spinner-overlay");
    public ILocator OrderCards => _page.Locator("div.card.order-card");

    public ILocator GetOrderCard(int orderId) =>
        OrderCards.Filter(
            new() { Has = _page.Locator("strong", new() { HasTextString = $"Order #{orderId}" }) }
        );

    public ILocator GetOrderStatusBadge(int orderId) => GetOrderCard(orderId).Locator("span.badge");

    public ILocator GetOrderTotal(int orderId) =>
        GetOrderCard(orderId).Locator("div.col-md-4 div.fw-bold");

    public async Task OpenAsync()
    {
        await _page.GotoAsync($"{TestSettings.BaseUrl}/orders");
        await LoadingSpinner.WaitForAsync(new() { State = WaitForSelectorState.Hidden });
    }
}
