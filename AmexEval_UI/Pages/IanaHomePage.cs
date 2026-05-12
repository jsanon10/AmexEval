using Microsoft.Playwright;

namespace AmexEval_UI.Pages;

public class IanaHomePage
{
    private readonly IPage _page;

    public IanaHomePage(IPage page)
    {
        _page = page;
    }


    public async Task SearchAsync(string searchText)
    {
       var searchBox = _page.Locator("input[name='search']");
       var searchButton = _page.Locator("xpath=//td[@class='gsc-search-button']");


        await searchBox.FillAsync(searchText);
        await searchBox.PressAsync("Enter");
    }


    public async Task<bool> IsSearchResultVisibleAsync()
    {
        var resultBox = _page.Locator("xpath=//div[@class='gsc-resultsbox-visible']");

        return await resultBox.IsVisibleAsync();
    }

    public async Task<bool> IsNoResultsMessageVisibleAsync()
    {
        var noResultsMessage = _page.Locator("xpath=//div[contains(text(),'Your search did not match any results.')]");

    await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        return await noResultsMessage.IsVisibleAsync();
    }

    public async Task<int> GetLinkCountAsync()
    {
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        return await _page
            .GetByRole(AriaRole.Link)
            .CountAsync();
    }
}
