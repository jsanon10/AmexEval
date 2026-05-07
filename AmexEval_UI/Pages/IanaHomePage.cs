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
}
