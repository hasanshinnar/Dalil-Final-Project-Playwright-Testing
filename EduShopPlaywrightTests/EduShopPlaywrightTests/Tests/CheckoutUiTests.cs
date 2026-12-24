using System.Text.RegularExpressions;
using EduShopPlaywrightTests.Config;
using EduShopPlaywrightTests.Helpers;
using EduShopPlaywrightTests.POM;

namespace EduShopPlaywrightTests.Tests;

[TestClass]
public class CheckoutUiTests : CustomerSessionTestBase
{
    [TestMethod]
    public async Task PW_UI_04_PlaceOrderEndToEnd()
    {
        string uniqueName =
            $"PW_Order_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}";
        var created = await ApiHelper.CreateProductAsAdminAsync(Playwright, uniqueName, 49.50m, 10);

        try
        {
            var homePage = new HomePage(Page);
            var productList = new ProductListPage(Page);
            var navBar = new NavBar(Page);
            var cartPage = new CartPage(Page);
            var checkoutPage = new CheckoutPage(Page);
            var ordersPage = new OrdersPage(Page);

            await homePage.OpenAsync();
            await homePage.SearchAsync(created.Name);
            await productList.AddToCartAsync(created.Name);
            await Expect(navBar.CartBadge).ToBeVisibleAsync();

            await cartPage.OpenAsync();
            await Expect(cartPage.GetCartItemTitle(created.Name)).ToBeVisibleAsync();
            await cartPage.ProceedToCheckoutAsync();
            await Expect(Page).ToHaveURLAsync(new Regex("/checkout"));

            await checkoutPage.FillAndSubmitOrderAsync(
                TestSettings.DefaultShippingAddress,
                TestSettings.DefaultPaymentMethod
            );

            int orderId = await checkoutPage.WaitForOrderConfirmationAndGetIdAsync();
            await checkoutPage.ClickViewOrdersAsync();
            await Expect(Page).ToHaveURLAsync(new Regex("/orders"));

            await Expect(ordersPage.GetOrderCard(orderId)).ToBeVisibleAsync();
            await Expect(ordersPage.GetOrderStatusBadge(orderId))
                .ToContainTextAsync("Pending", new() { IgnoreCase = true });
        }
        finally
        {
            await ApiHelper.DeleteProductAsAdminAsync(Playwright, created.Id);
        }
    }
}
