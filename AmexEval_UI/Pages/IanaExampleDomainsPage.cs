using Microsoft.Playwright;

namespace AmexEval_UI.Pages;

public class IanaExampleDomainsPage
{
    private readonly IPage _page;

    public IanaExampleDomainsPage(IPage page)
    {
        _page = page;
    }

    public async Task ClickIanaLogoAsync()
    {
        var iAnalogo = _page.Locator("#logo a");

        await iAnalogo.ClickAsync();
    }
}
