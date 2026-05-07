namespace AmexEval_UI.Support;

public class TestSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string BrowserType { get; set; } = "chromium";
    public bool Headless { get; set; }
    public int SlowMo { get; set; }
}
