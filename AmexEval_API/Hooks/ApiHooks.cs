using AmexEval_API.Clients;
using AmexEval_API.Support;
using Reqnroll;
using Reqnroll.BoDi;

namespace AmexEval_API.Hooks;

[Binding]
public class ApiHooks
{
    private readonly IObjectContainer _container;

    public ApiHooks(IObjectContainer container)
    {
        _container = container;
    }

    [BeforeScenario]
    public void BeforeScenario()
    {
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://dummy.restapiexample.com")
        };

        _container.RegisterInstanceAs(httpClient);
        _container.RegisterTypeAs<EmployeeApiClient, EmployeeApiClient>();
        _container.RegisterInstanceAs(new ApiTestContext());
    }
}