namespace Mihaylov.UI.Mvc.Home.Models.Home;

public record ApiVersionCheck(string UsedBy, string ApiName, string ClientVersion, string ServerVersion)
{
    public string Status => ServerVersion == null ? "Unknown"
                          : ServerVersion == ClientVersion ? "Ok" : "Mismatch";
}
