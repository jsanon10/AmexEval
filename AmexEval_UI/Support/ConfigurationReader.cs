using Microsoft.Extensions.Configuration;

namespace AmexEval_UI.Support;

public static class ConfigurationReader
{
    public static TestSettings GetTestSettings()
    {
        IConfiguration config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        return config.GetSection("TestSettings").Get<TestSettings>()!;
    }
}
