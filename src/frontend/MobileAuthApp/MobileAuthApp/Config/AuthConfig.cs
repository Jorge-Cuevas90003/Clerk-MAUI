namespace MobileAuthApp.Config;

public static class AuthConfig
{
    // Credenciales de Clerk (Public Client)
    public const string ClientId = "xxxx";
    public const string Domain = "xxx-xxx-xxx.xxx.xxx.xxx";
    public const string RedirectUri = "xxx://xxx";

    // Endpoints
    public const string AuthorizeUrl = $"xxx://{Domain}/xxx/xxxx";
    public const string TokenUrl = $"https://{Domain}/xxx/xxx";
    public const string UserInfoUrl = $"https://{Domain}/xxx/xxx";
}
