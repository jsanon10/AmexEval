using AmexEval_API.Clients;
using AmexEval_API.Support;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Reqnroll;

namespace AmexEval_API.StepDefinitions;

[Binding]
public class EmployeeApiSteps
{
    private readonly EmployeeApiClient _employeeApiClient;
    private readonly ApiTestContext _apiTestContext;

    public EmployeeApiSteps(EmployeeApiClient employeeApiClient, ApiTestContext apiTestContext)
    {
        _employeeApiClient = employeeApiClient;
        _apiTestContext = apiTestContext;
    }

    [Given("I send a GET request to retrieve all employees")]
    public async Task GivenISendAGetRequestToRetrieveAllEmployees()
    {
        _apiTestContext.Response = await _employeeApiClient.GetAllEmployeesAsync();
        _apiTestContext.ResponseBody = await _apiTestContext.Response.Content.ReadAsStringAsync();
    }

    [Given("I send a GET request for employee ID {string}")]
    public async Task GivenISendAGetRequestForEmployeeId(string employeeId)
    {
        _apiTestContext.Response =
            await _employeeApiClient.GetEmployeeByIdAsync(employeeId);

        _apiTestContext.ResponseBody =
            await _apiTestContext.Response.Content.ReadAsStringAsync();
    }

    [Then("the API response status code should be {int}")]
    public void ThenTheApiResponseStatusCodeShouldBe(int expectedStatusCode)
    {
        Assert.That(_apiTestContext.Response, Is.Not.Null);
        Assert.That((int)_apiTestContext.Response!.StatusCode, Is.EqualTo(expectedStatusCode));
    }

    [Then("the API response should contain employee data")]
    public void ThenTheApiResponseShouldContainEmployeeData()
    {
        Assert.That(_apiTestContext.ResponseBody, Is.Not.Null.And.Not.Empty);

        var json = JObject.Parse(_apiTestContext.ResponseBody!);

        Assert.That(json["status"]?.ToString(), Is.EqualTo("success"));
        Assert.That(json["data"], Is.Not.Null);
        Assert.That(json["data"]!.HasValues, Is.True);
    }
}
