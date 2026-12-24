# EduShop Playwright Automation Testing

## Execution Summary

| Browser | Total Tests | Passed | Failed | Skipped | Duration | Report |
| --- | --- | --- | --- | --- | --- | --- |
| **Chromium** | 16 | 16 | 0 | 0 | 15 s | [reports/chromium.html](reports/chromium.html) |
| **Firefox** | 16 | 16 | 0 | 0 | 17 s | [reports/firefox.html](reports/firefox.html) |
| **WebKit** | 16 | 16 | 0 | 0 | 19 s | [reports/webkit.html](reports/webkit.html) |

- **Parallel vs Sequential (5 UI scenarios / 9 cases, Chromium):** `12 s` parallel (`Workers = 4`, `ExecutionScope.ClassLevel`) vs `20 s` sequential (`Workers = 1`).
- **Stability (3 consecutive UI runs):** `3/3` runs passed (`9/9` cases each, `0` flaky results).
- **Bugs Found in Part 3:** None new in the 16 Playwright scenarios; all existing defects (`BUG-01` through `BUG-03`) are consolidated in [docs/Bug_List.xlsx](docs/Bug_List.xlsx).
- **Failure Trace Evidence (`PW-R6`):** [traces/PW_UI_02_SearchByKeyword_20261217_123154_trace.zip](traces/PW_UI_02_SearchByKeyword_20261217_123154_trace.zip) and screenshot [traces/PW_UI_02_SearchByKeyword_20261217_123154.png](traces/PW_UI_02_SearchByKeyword_20261217_123154.png) captured during initial `PW-UI-02` debugging (when searching `"Mouse"`, which is not in the seeded catalog — trace timeline + DOM snapshot confirmed `0 products found` after `GET /api/Product?search=Mouse`).

---

## How to Run (5 Steps or Fewer)

1. Start EduShop locally (`http://localhost:4200` and API `http://localhost:5000`) via `docker compose up --build`.
2. Build the solution once:
   ```powershell
   dotnet build EduShopPlaywrightTests\EduShopPlaywrightTests.slnx
   ```
3. Install Playwright browsers (first time only):
   ```powershell
   powershell -ExecutionPolicy Bypass -File EduShopPlaywrightTests\EduShopPlaywrightTests\bin\Debug\net8.0\playwright.ps1 install
   ```
4. Run against any browser using its `.runsettings` file:
   ```powershell
   dotnet test EduShopPlaywrightTests\EduShopPlaywrightTests.slnx --settings EduShopPlaywrightTests\chromium.runsettings --results-directory reports --logger "html;LogFileName=chromium.html"
   dotnet test EduShopPlaywrightTests\EduShopPlaywrightTests.slnx --settings EduShopPlaywrightTests\firefox.runsettings --results-directory reports --logger "html;LogFileName=firefox.html"
   dotnet test EduShopPlaywrightTests\EduShopPlaywrightTests.slnx --settings EduShopPlaywrightTests\webkit.runsettings --results-directory reports --logger "html;LogFileName=webkit.html"
   ```
5. Open `reports\chromium.html`, `reports\firefox.html`, or `reports\webkit.html` in a browser to view results.

---

## Test Coverage

- **UI Scenarios (`PW-UI-01` – `PW-UI-05`):** Login (`[DataRow]`), Keyword Search (`[DataRow]`), Add to Wishlist (`Filter` + `StorageStateAsync`), End-to-End Checkout & My Orders (`StorageStateAsync`), Admin Route Security (`ToHaveURLAsync`).
- **API Tests (`PW-API-01` – `PW-API-05`):** Auth login (`200`/`401`), Product list validation, Admin endpoint RBAC (`403`/`401`), Cart CRUD, Invalid cart quantity (`0` and `-1` -> `400`).
- **Hybrid Test (`PW-HYB-01`):** Create product via API (admin) -> verify search & price in UI (customer) -> delete product via API.

---

Developed as part of a course for [Dalil Information Technology](https://www.linkedin.com/company/dalil-information-technology-jo).

<img width="1128" height="191" alt="image" src="https://github.com/user-attachments/assets/0e1b05a0-3036-422a-9669-48575e4fb930" />

