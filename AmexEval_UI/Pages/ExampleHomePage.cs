using Microsoft.Playwright;

namespace AmexEval_UI.Pages;

public class ExampleHomePage
{
    private readonly IPage _page;

    public ExampleHomePage(IPage page)
    {
        _page = page;
    }

    public async Task NavigateAsync(string url)
    {
        await _page.GotoAsync(url);
    }

    public async Task<string> GetTitleAsync()
    {
        return await _page.TitleAsync();
    }

    public async Task ClickMoreInformationAsync()
    {
        var learnMoreLink = _page.Locator("xpath=//body/div/p[2]/a");

        await learnMoreLink.ClickAsync();
    }
}
