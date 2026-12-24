using System.Text.Json;
using EduShopPlaywrightTests.Config;
using EduShopPlaywrightTests.Helpers;
using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;

namespace EduShopPlaywrightTests.Tests;

[TestClass]
public class ApiTests : PlaywrightTest
{
    [TestMethod]
    public async Task PW_API_01_LoginWithValidAndWrongCredentials()
    {
        await ApiHelper.EnsureCustomerRegisteredAsync(
            Playwright,
            TestSettings.CustomerEmail,
            TestSettings.CustomerPassword
        );

        await using var api = await ApiHelper.CreateApiContextAsync(Playwright);

        var validResp = await api.PostAsync(
            "Auth/login",
            new()
            {
                DataObject = new
                {
                    email = TestSettings.CustomerEmail,
                    password = TestSettings.CustomerPassword,
                },
            }
        );
        Assert.AreEqual(200, validResp.Status, "Valid login should return 200.");
        var validJson = await validResp.JsonAsync();
        string? token = validJson?.GetProperty("accessToken").GetString();
        Assert.IsFalse(
            string.IsNullOrWhiteSpace(token),
            "Valid login should return a non-empty accessToken."
        );

        var invalidResp = await api.PostAsync(
            "Auth/login",
            new()
            {
                DataObject = new
                {
                    email = TestSettings.CustomerEmail,
                    password = "WrongPassword123!",
                },
            }
        );
        Assert.AreEqual(401, invalidResp.Status, "Wrong password should return 401.");
    }

    [TestMethod]
    public async Task PW_API_02_GetProductList()
    {
        await using var api = await ApiHelper.CreateApiContextAsync(Playwright);
        var resp = await api.GetAsync("Product");

        Assert.AreEqual(200, resp.Status, "GET Product should return 200.");
        var json = await resp.JsonAsync();
        Assert.IsTrue(json.HasValue);

        var items =
            json.Value.ValueKind == JsonValueKind.Array
                ? json.Value.EnumerateArray().ToList()
                : json.Value.GetProperty("items").EnumerateArray().ToList();

        Assert.IsTrue(items.Count > 0, "Product list should not be empty.");
        foreach (var item in items)
        {
            string? name = item.GetProperty("name").GetString();
            decimal price = item.GetProperty("price").GetDecimal();
            Assert.IsFalse(
                string.IsNullOrWhiteSpace(name),
                "Every product must have a non-empty name."
            );
            Assert.IsTrue(price > 0, $"Product '{name}' must have price > 0 (got {price}).");
        }
    }

    [TestMethod]
    public async Task PW_API_03_AdminOnlyEndpointAuthorization()
    {
        await ApiHelper.EnsureCustomerRegisteredAsync(
            Playwright,
            TestSettings.CustomerEmail,
            TestSettings.CustomerPassword
        );
        string customerToken = await ApiHelper.LoginAndGetTokenAsync(
            Playwright,
            TestSettings.CustomerEmail,
            TestSettings.CustomerPassword
        );
        int categoryId = await ApiHelper.GetFirstCategoryIdAsync(Playwright);

        var payload = new
        {
            name = $"Unauthorized_{Guid.NewGuid():N}",
            description = "Should not be created",
            price = 10.0m,
            stock = 5,
            imageUrl = "",
            categoryId,
            discountPercentage = 0,
        };

        await using var customerApi = await ApiHelper.CreateApiContextAsync(
            Playwright,
            customerToken
        );
        var customerResp = await customerApi.PostAsync("Product", new() { DataObject = payload });
        Assert.AreEqual(
            403,
            customerResp.Status,
            "Customer calling admin-only POST Product should return 403."
        );

        await using var anonApi = await ApiHelper.CreateApiContextAsync(Playwright);
        var anonResp = await anonApi.PostAsync("Product", new() { DataObject = payload });
        Assert.AreEqual(
            401,
            anonResp.Status,
            "Unauthenticated call to POST Product should return 401."
        );
    }

    [TestMethod]
    public async Task PW_API_04_AddReadAndRemoveCartItem()
    {
        await ApiHelper.EnsureCustomerRegisteredAsync(
            Playwright,
            TestSettings.CustomerEmail,
            TestSettings.CustomerPassword
        );
        string customerToken = await ApiHelper.LoginAndGetTokenAsync(
            Playwright,
            TestSettings.CustomerEmail,
            TestSettings.CustomerPassword
        );
        var created = await ApiHelper.CreateProductAsAdminAsync(
            Playwright,
            $"API_Cart_{Guid.NewGuid():N}"[..18],
            25.00m,
            10
        );

        try
        {
            await using var api = await ApiHelper.CreateApiContextAsync(Playwright, customerToken);

            var addResp = await api.PostAsync(
                "Cart/items",
                new() { DataObject = new { productId = created.Id, quantity = 2 } }
            );
            Assert.IsTrue(
                addResp.Ok,
                $"Expected 2xx when adding item to cart, got {addResp.Status}."
            );

            var getResp = await api.GetAsync("Cart");
            Assert.AreEqual(200, getResp.Status);
            var cartJson = await getResp.JsonAsync();
            var items = cartJson!.Value.GetProperty("items").EnumerateArray().ToList();
            var addedItem = items.FirstOrDefault(i =>
                i.GetProperty("productId").GetInt32() == created.Id
            );
            Assert.AreNotEqual(default, addedItem, "Cart should contain the added product.");
            Assert.AreEqual(
                2,
                addedItem.GetProperty("quantity").GetInt32(),
                "Cart item quantity should match."
            );

            int cartItemId = addedItem.GetProperty("id").GetInt32();
            var delResp = await api.DeleteAsync($"Cart/items/{cartItemId}");
            Assert.IsTrue(
                delResp.Ok,
                $"Expected 2xx when removing cart item, got {delResp.Status}."
            );

            var getAfterResp = await api.GetAsync("Cart");
            Assert.AreEqual(200, getAfterResp.Status);
            var afterJson = await getAfterResp.JsonAsync();
            bool stillExists = afterJson!
                .Value.GetProperty("items")
                .EnumerateArray()
                .Any(i => i.GetProperty("productId").GetInt32() == created.Id);
            Assert.IsFalse(stillExists, "Cart should no longer contain the removed item.");
        }
        finally
        {
            await ApiHelper.DeleteProductAsAdminAsync(Playwright, created.Id);
        }
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public async Task PW_API_05_AddToCartWithInvalidQuantity(int invalidQuantity)
    {
        await ApiHelper.EnsureCustomerRegisteredAsync(
            Playwright,
            TestSettings.CustomerEmail,
            TestSettings.CustomerPassword
        );
        string customerToken = await ApiHelper.LoginAndGetTokenAsync(
            Playwright,
            TestSettings.CustomerEmail,
            TestSettings.CustomerPassword
        );
        var created = await ApiHelper.CreateProductAsAdminAsync(
            Playwright,
            $"API_Qty_{Guid.NewGuid():N}"[..18],
            15.00m,
            10
        );

        try
        {
            await using var api = await ApiHelper.CreateApiContextAsync(Playwright, customerToken);
            var resp = await api.PostAsync(
                "Cart/items",
                new() { DataObject = new { productId = created.Id, quantity = invalidQuantity } }
            );

            string body = await resp.TextAsync();
            Assert.AreEqual(
                400,
                resp.Status,
                $"Expected 400 Bad Request for quantity={invalidQuantity}, got {resp.Status}. Body: {body}"
            );
            Assert.IsFalse(
                string.IsNullOrWhiteSpace(body),
                "400 response should include a clear error message."
            );
        }
        finally
        {
            await ApiHelper.DeleteProductAsAdminAsync(Playwright, created.Id);
        }
    }
}
