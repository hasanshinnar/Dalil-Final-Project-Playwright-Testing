using EduShopPlaywrightTests.Helpers;
using EduShopPlaywrightTests.POM;

namespace EduShopPlaywrightTests.Tests;

[TestClass]
public class HybridTests : CustomerSessionTestBase
{
    [TestMethod]
    public async Task PW_HYB_01_ApiCreateProductUiSearchApiDelete()
    {
        string uniqueName =
            $"HYB_Prod_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}";
        decimal expectedPrice = 77.25m;
        var created = await ApiHelper.CreateProductAsAdminAsync(
            Playwright,
            uniqueName,
            expectedPrice,
            10
        );

        try
        {
            var homePage = new HomePage(Page);
            var productList = new ProductListPage(Page);
            var navBar = new NavBar(Page);

            await homePage.OpenAsync();
            await Expect(navBar.UserDropdown).ToBeVisibleAsync();

            await homePage.SearchAsync(created.Name);

            var card = productList.GetProductCard(created.Name);
            await Expect(card).ToBeVisibleAsync();
            await Expect(card).ToContainTextAsync(expectedPrice.ToString("0.00"));
        }
        finally
        {
            await ApiHelper.DeleteProductAsAdminAsync(Playwright, created.Id);
        }
    }
}
