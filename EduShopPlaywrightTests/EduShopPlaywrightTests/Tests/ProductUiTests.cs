using EduShopPlaywrightTests.Helpers;
using EduShopPlaywrightTests.POM;

namespace EduShopPlaywrightTests.Tests;

[TestClass]
public class ProductUiTests : PlaywrightUiTestBase
{
    [TestMethod]
    [DataRow("Laptop", true)]
    [DataRow("Clean Code", true)]
    [DataRow("xyznonexistent999", false)]
    public async Task PW_UI_02_SearchByKeyword(string keyword, bool expectResults)
    {
        var homePage = new HomePage(Page);
        var productList = new ProductListPage(Page);

        await homePage.OpenAsync();
        await homePage.SearchAsync(keyword);

        if (expectResults)
        {
            await Expect(productList.CardTitles.First).ToBeVisibleAsync();
            var titles = await productList.CardTitles.AllInnerTextsAsync();
            Assert.IsTrue(
                titles.Any(t => t.Contains(keyword, StringComparison.OrdinalIgnoreCase)),
                $"Expected at least one search result containing '{keyword}'."
            );
        }
        else
        {
            await Expect(homePage.ProductsFoundLabel)
                .ToContainTextAsync("0 products found", new() { IgnoreCase = true });
            await Expect(productList.ProductCards).ToHaveCountAsync(0);
        }
    }
}
