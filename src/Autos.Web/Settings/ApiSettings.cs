namespace Autos.Web.Settings;

public class ApiSettings
{
    public const string SectionName = "ApiSettings";

    public string BaseUrl { get; set; } = "https://localhost:7001/";
}
