using Microsoft.Playwright;

namespace AmexEval_UI.Pages;

public class IanaExampleDomainsPage
{
    private readonly IPage _page;

    public IanaExampleDomainsPage(IPage page)
    {
        _page = page;
    }

    public ILocator IanaLogo =>
        _page.Locator("#logo a");

    public async Task ClickIanaLogoAsync()
    {
        await IanaLogo.ClickAsync();
    }
}
