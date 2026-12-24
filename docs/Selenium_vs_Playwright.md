# Selenium vs Playwright Comparison (EduShop)

**Project:** EduShop Black Friday Readiness — Part 3  
**Scope:** Fair side-by-side comparison across the same 5 UI scenarios (`SEL-01 / PW-UI-01`, `SEL-03 / PW-UI-02`, `SEL-07 / PW-UI-03`, `SEL-08 / PW-UI-04`, `SEL-13 / PW-UI-05`), plus parallelization and cross-browser execution.

---

## 1. Side-by-Side Measurements

| Point | Selenium (`.NET 8` + `Selenium.WebDriver`) | Playwright (`.NET 8` + `Microsoft.Playwright.MSTest`) |
| --- | --- | --- |
| **Effort (Code Size)** | `1,894` lines of C# across the full solution (explicit `WebDriverWait` helpers, `ExcelHelper`, `ExtentReportHelper`, `BasePage`, 14 POMs) | `757` lines of C# total for 5 UI + 5 API + 1 Hybrid tests, 9 POMs, `StorageStateAsync` setup, and failure tracing |
| **Run Time (5 Scenarios)** | `60 s` (`1 m`, 12 cases, sequential single-browser) | `12 s` parallel (`Workers = 4`, 9 cases) / `20 s` sequential (`Workers = 1`) — **5× faster** in parallel |
| **Stability (3 Runs)** | `2` consecutive full runs verified (`24/25` passed, `1` real bug `SEL-06`); `0` flaky tests once explicit waits were tuned | `3/3` consecutive runs of the 5 UI scenarios passed (`9/9` cases each, `0` flaky results) |
| **Waits** | Manual `WebDriverWait` (`WaitAndFindElement`, `WaitUntilInvisible(spinner)`, `WaitForUrlContains`) required on every interaction | Built-in auto-waiting + web-first assertions (`Expect(...).ToBeVisibleAsync()`, `ToHaveURLAsync()`); zero manual waits |
| **Locators** | `By.CssSelector` and `By.XPath` with custom `XPathLiteral` escaping for product cards | Semantic `GetByRole`, `GetByPlaceholder`, and `.Filter(new() { Has = ... })` on `div.card.product-card` |
| **Debugging** | `ExtentReports` HTML log + static `.png` screenshot on failure | Playwright Trace `.zip` (DOM snapshots, network requests, console logs, action timeline) + `.png` screenshot on failure |
| **Cross-Browser** | Chrome only (`ChromeDriver`); adding Firefox/Safari requires separate WebDriver binaries and driver management | Chromium, Firefox, and WebKit out of the box via `.runsettings` (`chromium.runsettings`, `firefox.runsettings`, `webkit.runsettings`) — **16/16 passed on all 3** |

---

## 2. Code Examples: Waits & Locators

### Waiting
**Selenium** requires explicit `WebDriverWait` predicates after navigation and spinner overlays:
```csharp
WaitUntilInvisible(_loadingSpinner);
Wait.Until(d => d.FindElement(_productsFoundLabel).Displayed
    && d.FindElement(_productsFoundLabel).Text.Contains("products found", StringComparison.OrdinalIgnoreCase));
```
**Playwright** retries the web-first assertion automatically until the condition is met or the timeout expires:
```csharp
await Expect(homePage.ProductsFoundLabel).ToContainTextAsync("0 products found", new() { IgnoreCase = true });
```

### Locators (Product Card Action)
**Selenium** uses a hand-written XPath predicate with custom quote-escaping (`XPathLiteral`):
```csharp
var wishBtn = By.XPath(
    $"//div[contains(@class,'product-card')][.//h6[contains(@class,'card-title') and normalize-space()={XPathLiteral(productName)}]]//button[contains(@class,'btn-outline-danger')]");
```
**Playwright** composes a readable, type-safe `Filter` locator:
```csharp
public ILocator GetProductCard(string productName) =>
    ProductCards.Filter(new() { Has = _page.Locator("h6.card-title", new() { HasTextString = productName }) });
```

---

## 3. Debugging Evidence: Trace vs Screenshot

During initial `PW-UI-02` development, searching `"Mouse"` failed. With Selenium, debugging a failure relies on a static PNG screenshot and text log. With Playwright's trace (`traces/PW_UI_02_SearchByKeyword_20261217_123154_trace.zip`), opening the trace in `playwright.ps1 show-trace` showed:
1. The exact `GET /api/Product?search=Mouse` network response (`200 OK`, `items: []`).
2. The DOM snapshot showing `0 products found` on the page.
3. The exact assertion line (`Expect(productList.CardTitles.First).ToBeVisibleAsync()`) that timed out after 5,000 ms.

This immediately confirmed the issue was test data (`"Mouse"` is not in the seeded EduShop catalog) rather than a selector or timing bug.

---

## 4. Recommendation

**Recommendation:** The EduShop team should adopt **Playwright for .NET** for all new UI, API, and hybrid test automation.

**Why:**
1. **5× faster feedback (`12 s` vs `60 s`):** Native browser-context isolation enables safe `ExecutionScope.ClassLevel` parallel execution (`Workers = 4`) and `StorageStateAsync` session reuse without login overhead on every test.
2. **Zero-cost cross-browser coverage:** Running the full suite on Chromium (`15 s`), Firefox (`17 s`), and WebKit (`19 s`) required only changing `--settings <browser>.runsettings`.
3. **API + UI in one framework:** `IAPIRequestContext` lets tests seed/clean products via API in milliseconds (`PW-HYB-01`) and validate API contracts (`PW-API-01`–`05`) in the same C# MSTest project.
4. **Superior failure diagnostics:** Trace `.zip` files capture full network, console, and DOM timeline state automatically on failure, eliminating guesswork.
