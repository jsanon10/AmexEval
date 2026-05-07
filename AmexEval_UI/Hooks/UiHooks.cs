using AmexEval_UI.Drivers;
using AmexEval_UI.Pages;
using AmexEval_UI.Support;
using Reqnroll;
using Reqnroll.BoDi;

namespace AmexEval_UI.Hooks;

[Binding]
public class UiHooks
{
    private readonly IObjectContainer _container;
    private PlaywrightDriver _driver = null!;

    public UiHooks(IObjectContainer container)
    {
        _container = container;
    }

    [BeforeScenario]
    public async Task BeforeScenario()
    {
        TestSettings settings = ConfigurationReader.GetTestSettings();

        _driver = new PlaywrightDriver(settings);
        await _driver.InitializeAsync();

        _container.RegisterInstanceAs(settings);
        _container.RegisterInstanceAs(_driver);
        _container.RegisterInstanceAs(_driver.Page);

        _container.RegisterTypeAs<ExampleHomePage, ExampleHomePage>();
        _container.RegisterTypeAs<IanaExampleDomainsPage, IanaExampleDomainsPage>();
        _container.RegisterTypeAs<IanaHomePage, IanaHomePage>();
    }

    [AfterScenario]
    public async Task AfterScenario()
    {
        await _driver.DisposeAsync();
    }
}