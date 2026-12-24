namespace EduShopPlaywrightTests.Config;

public static class TestSettings
{
    public const string BaseUrl = "http://localhost:4200";
    public const string ApiBaseUrl = "http://localhost:5000/api";
    public const float DefaultTimeoutMs = 10_000f;

    public const string AdminEmail = "admin@test.com";
    public const string AdminPassword = "Admin123!";

    public const string CustomerEmail = "pw.customer@edushop.test";
    public const string CustomerPassword = "Test@1234";
    public const string CustomerFirstName = "Playwright";
    public const string CustomerLastName = "Customer";

    public const string DefaultShippingAddress = "123 University Ave, Amman 11942";
    public const string DefaultPaymentMethod = "Card";

    public static string RepoRoot =>
        Path.GetFullPath(
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "..")
        );

    public static string TracesFolder => Path.Combine(RepoRoot, "traces");

    public static string AuthStateFolder =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AuthState");
    public static string CustomerStorageStatePath => Path.Combine(AuthStateFolder, "customer.json");
    public static string AdminStorageStatePath => Path.Combine(AuthStateFolder, "admin.json");
}
