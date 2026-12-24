using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.POM;

public class CheckoutPage
{
    private readonly IPage _page;

    public CheckoutPage(IPage page) => _page = page;

    public ILocator ShippingAddressTextarea =>
        _page.Locator("textarea[formcontrolname='shippingAddress']");
    public ILocator PaymentMethodSelect => _page.Locator("select[formcontrolname='paymentMethod']");
    public ILocator PlaceOrderButton =>
        _page.GetByRole(AriaRole.Button, new() { Name = "Place Order" });
    public ILocator SuccessHeading =>
        _page.GetByRole(AriaRole.Heading, new() { Name = "Order Placed Successfully!" });
    public ILocator OrderConfirmationText =>
        _page.Locator("p", new() { HasTextString = "Your order #" });
    public ILocator ViewOrdersLink =>
        _page.GetByRole(AriaRole.Link, new() { Name = "View Orders" });

    public async Task OpenAsync()
    {
        await _page.GotoAsync($"{TestSettings.BaseUrl}/checkout");
        await ShippingAddressTextarea.WaitForAsync();
    }

    public async Task FillAndSubmitOrderAsync(string shippingAddress, string paymentMethod)
    {
        await ShippingAddressTextarea.FillAsync(shippingAddress);
        await PaymentMethodSelect.SelectOptionAsync(paymentMethod);
        await PlaceOrderButton.ClickAsync();
    }

    public async Task<int> WaitForOrderConfirmationAndGetIdAsync()
    {
        await SuccessHeading.WaitForAsync();
        string text = (await OrderConfirmationText.InnerTextAsync()).Trim();
        string digits = new string(text.Where(char.IsDigit).ToArray());
        return int.Parse(digits);
    }

    public async Task ClickViewOrdersAsync() => await ViewOrdersLink.ClickAsync();
}
