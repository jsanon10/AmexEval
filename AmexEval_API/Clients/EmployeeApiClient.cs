namespace AmexEval_API.Clients;

public class EmployeeApiClient
{
    private readonly HttpClient _httpClient;

    public EmployeeApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<HttpResponseMessage> GetAllEmployeesAsync()
    {
        return await _httpClient.GetAsync("/api/v1/employees");
    }

    public async Task<HttpResponseMessage> GetEmployeeByIdAsync(string employeeId)
    {
        return await _httpClient.GetAsync($"/api/v1/employee/{employeeId}");
    }
}
