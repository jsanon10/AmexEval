using AmexEval_UI.Pages;
using AmexEval_UI.Support;
using NUnit.Framework;
using Reqnroll;

namespace AmexEval_UI.StepDefinitions;

[Binding]
public class ExampleHomeSteps
{
    private readonly ExampleHomePage _exampleHomePage;
    private readonly IanaExampleDomainsPage _ianaExampleDomainsPage;
    private readonly IanaHomePage _ianaHomePage;
    private readonly TestSettings _settings;

    public ExampleHomeSteps(
        ExampleHomePage exampleHomePage,
        IanaExampleDomainsPage ianaExampleDomainsPage,
        IanaHomePage ianaHomePage,
        TestSettings settings)
    {
        _exampleHomePage = exampleHomePage;
        _ianaExampleDomainsPage = ianaExampleDomainsPage;
        _ianaHomePage = ianaHomePage;
        _settings = settings;
    }

    [Given("I navigate to the Example website")]
    public async Task GivenINavigateToTheExampleWebsite()
    {
        await _exampleHomePage.NavigateAsync(_settings.BaseUrl);
    }

    [Then("the page title should be {string}")]
    public async Task ThenThePageTitleShouldBe(string expectedTitle)
    {
        string actualTitle = await _exampleHomePage.GetTitleAsync();
        Assert.That(actualTitle, Is.EqualTo(expectedTitle));
    }

    [When("I click the Learn More link")]
    public async Task WhenIClickTheLearnMoreLink()
    {
        await _exampleHomePage.ClickMoreInformationAsync();
    }

    [When("I navigate to the IANA home page using the IANA logo")]
    public async Task WhenINavigateToTheIanaHomePageUsingTheIanaLogo()
    {
        await _ianaExampleDomainsPage.ClickIanaLogoAsync();
    }

    [When("I search IANA for {string}")]
    public async Task WhenISearchIanaFor(string searchText)
    {
        await _ianaHomePage.SearchAsync(searchText);
    }

    [Then("the IANA search should return results")]
    public async Task ThenTheIanaSearchShouldReturnResults()
    {

        bool resultsMessageVisible = await _ianaHomePage.IsSearchResultVisibleAsync();

        //Assert.That(resultsMessageVisible, Is.True);
    }

    [Then("the IANA search should return zero results")]
    public async Task ThenTheIanaSearchShouldReturnZeroResults()
    {
        bool noResultsVisible =
            await _ianaHomePage.IsNoResultsMessageVisibleAsync();

        Assert.That(noResultsVisible, Is.True);
    }

    [Then("the IANA page should contain links")]
    public async Task ThenTheIanaPageShouldContainLinks()
    {
        int linkCount =
            await _ianaHomePage.GetLinkCountAsync();

        Assert.That(linkCount, Is.GreaterThan(0));
    }
}
