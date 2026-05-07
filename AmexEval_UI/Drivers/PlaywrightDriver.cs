using AmexEval_UI.Support;
using Microsoft.Playwright;

namespace AmexEval_UI.Drivers;

public class PlaywrightDriver
{
    private readonly TestSettings _settings;

    public IPlaywright Playwright { get; private set; } = null!;
    public IBrowser Browser { get; private set; } = null!;
    public IBrowserContext Context { get; private set; } = null!;
    public IPage Page { get; private set; } = null!;

    public PlaywrightDriver(TestSettings settings)
    {
        _settings = settings;
    }

    public async Task InitializeAsync()
    {
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();

        Browser = _settings.BrowserType.ToLower() switch
        {
            "firefox" => await Playwright.Firefox.LaunchAsync(GetLaunchOptions()),
            "webkit" => await Playwright.Webkit.LaunchAsync(GetLaunchOptions()),
            _ => await Playwright.Chromium.LaunchAsync(GetLaunchOptions())
        };

        Context = await Browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize
            {
                Width = 1920,
                Height = 1080
            }
        });

        Page = await Context.NewPageAsync();
    }

    private BrowserTypeLaunchOptions GetLaunchOptions()
    {
        return new BrowserTypeLaunchOptions
        {
            Headless = _settings.Headless,
            SlowMo = _settings.SlowMo
        };
    }

    public async Task DisposeAsync()
    {
        if (Context != null)
            await Context.CloseAsync();

        if (Browser != null)
            await Browser.CloseAsync();

        Playwright?.Dispose();
    }
}
