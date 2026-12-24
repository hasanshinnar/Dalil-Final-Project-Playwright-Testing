using System.Text.Json;
using EduShopPlaywrightTests.Config;
using Microsoft.Playwright;

namespace EduShopPlaywrightTests.Helpers;

public static class ApiHelper
{
    public static async Task<IAPIRequestContext> CreateApiContextAsync(
        IPlaywright playwright,
        string? bearerToken = null
    )
    {
        var options = new APIRequestNewContextOptions
        {
            BaseURL = TestSettings.ApiBaseUrl.TrimEnd('/') + "/",
        };

        if (!string.IsNullOrWhiteSpace(bearerToken))
        {
            options.ExtraHTTPHeaders = new Dictionary<string, string>
            {
                ["Authorization"] = $"Bearer {bearerToken}",
            };
        }

        return await playwright.APIRequest.NewContextAsync(options);
    }

    public static async Task<string> LoginAndGetTokenAsync(
        IPlaywright playwright,
        string email,
        string password
    )
    {
        await using var api = await CreateApiContextAsync(playwright);
        var resp = await api.PostAsync(
            "Auth/login",
            new() { DataObject = new { email, password } }
        );

        Assert.AreEqual(200, resp.Status, $"Expected 200 on login for {email}, got {resp.Status}.");
        var json = await resp.JsonAsync();
        string? token = json?.GetProperty("accessToken").GetString();
        Assert.IsFalse(string.IsNullOrWhiteSpace(token), "accessToken should be non-empty.");
        return token!;
    }

    public static async Task EnsureCustomerRegisteredAsync(
        IPlaywright playwright,
        string email,
        string password
    )
    {
        await using var api = await CreateApiContextAsync(playwright);
        var loginResp = await api.PostAsync(
            "Auth/login",
            new() { DataObject = new { email, password } }
        );

        if (loginResp.Ok)
        {
            return;
        }

        var regResp = await api.PostAsync(
            "Auth/register",
            new()
            {
                DataObject = new
                {
                    firstName = TestSettings.CustomerFirstName,
                    lastName = TestSettings.CustomerLastName,
                    email,
                    password,
                    confirmPassword = password,
                },
            }
        );
        Assert.IsTrue(regResp.Ok, $"Customer registration failed with status {regResp.Status}.");
    }

    public static async Task<int> GetFirstCategoryIdAsync(IPlaywright playwright)
    {
        await using var api = await CreateApiContextAsync(playwright);
        var resp = await api.GetAsync("Category");
        Assert.AreEqual(200, resp.Status, "GET Category should return 200.");
        var json = await resp.JsonAsync();
        return json!.Value.EnumerateArray().First().GetProperty("id").GetInt32();
    }

    public static async Task<(int Id, string Name, decimal Price)> CreateProductAsAdminAsync(
        IPlaywright playwright,
        string name,
        decimal price,
        int stock = 10
    )
    {
        string adminToken = await LoginAndGetTokenAsync(
            playwright,
            TestSettings.AdminEmail,
            TestSettings.AdminPassword
        );
        int categoryId = await GetFirstCategoryIdAsync(playwright);

        await using var api = await CreateApiContextAsync(playwright, adminToken);
        var resp = await api.PostAsync(
            "Product",
            new()
            {
                DataObject = new
                {
                    name,
                    description = "Automated Playwright test product",
                    price,
                    stock,
                    imageUrl = "",
                    categoryId,
                    discountPercentage = 0,
                },
            }
        );

        Assert.IsTrue(resp.Ok, $"Admin product creation failed with status {resp.Status}.");
        var json = await resp.JsonAsync();
        int id = json!.Value.GetProperty("id").GetInt32();
        return (id, name, price);
    }

    public static async Task DeleteProductAsAdminAsync(IPlaywright playwright, int productId)
    {
        string adminToken = await LoginAndGetTokenAsync(
            playwright,
            TestSettings.AdminEmail,
            TestSettings.AdminPassword
        );
        await using var api = await CreateApiContextAsync(playwright, adminToken);
        await api.DeleteAsync($"Product/{productId}");
    }
}
