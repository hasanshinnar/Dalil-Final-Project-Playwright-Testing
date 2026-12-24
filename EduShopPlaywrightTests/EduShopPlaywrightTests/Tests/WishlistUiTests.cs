using EduShopPlaywrightTests.Helpers;
using EduShopPlaywrightTests.POM;

namespace EduShopPlaywrightTests.Tests;

[TestClass]
public class WishlistUiTests : CustomerSessionTestBase
{
    [TestMethod]
    public async Task PW_UI_03_AddProductToWishlist()
    {
        string uniqueName =
            $"PW_Wish_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..6]}";
        var created = await ApiHelper.CreateProductAsAdminAsync(Playwright, uniqueName, 39.99m, 10);

        try
        {
            var homePage = new HomePage(Page);
            var productList = new ProductListPage(Page);
            var wishlistPage = new WishlistPage(Page);

            await homePage.OpenAsync();
            await homePage.SearchAsync(created.Name);

            await productList.AddToWishlistAsync(created.Name);
            await Expect(homePage.SuccessAlert).ToBeVisibleAsync();

            await wishlistPage.OpenAsync();
            await Expect(wishlistPage.GetProductTitle(created.Name)).ToBeVisibleAsync();
        }
        finally
        {
            await ApiHelper.DeleteProductAsAdminAsync(Playwright, created.Id);
        }
    }
}
