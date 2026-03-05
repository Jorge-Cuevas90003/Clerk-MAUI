using MobileAuthApp.Config;
using MobileAuthApp.Helpers;
using MobileAuthApp.Services;
using System.Text.Json;

namespace MobileAuthApp;

public partial class MainPage : ContentPage
{
    private readonly HttpClient _httpClient = new();

    // Constructor necesario para inicializar la UI
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            LoadingOverlay.IsVisible = true;
            LblStatus.Text = "Iniciando autenticación...";

            // 1. Generar PKCE (Seguridad requerida para apps móviles)
            string codeVerifier = PkceHelper.GenerateCodeVerifier();
            string codeChallenge = PkceHelper.GenerateCodeChallenge(codeVerifier);

            // 2. Construir URL de autorización hacia Clerk
            string authUrl = $"{AuthConfig.AuthorizeUrl}" +
                             $"?client_id={AuthConfig.ClientId}" +
                             $"&redirect_uri={AuthConfig.RedirectUri}" +
                             $"&response_type=code" +
                             $"&scope=email profile offline_access" +
                             $"&code_challenge={codeChallenge}" +
                             $"&code_challenge_method=S256";

            // 3. Abrir el navegador nativo (WebAuthenticator)
            var result = await WebAuthenticator.Default.AuthenticateAsync(
                new Uri(authUrl),
                new Uri(AuthConfig.RedirectUri));

            if (result?.Properties != null && result.Properties.ContainsKey("code"))
            {
                LblStatus.Text = "Intercambiando código...";

                // 4. Intercambiar el código recibido por un Token JWT
                string token = await ExchangeCodeForTokenAsync(result.Properties["code"], codeVerifier);

                if (!string.IsNullOrEmpty(token))
                {
                    // 5. Obtener el email del usuario autenticado desde Clerk
                    string email = await GetUserEmailFromClerk(token);

                    if (!string.IsNullOrEmpty(email))
                    {
                        // 6. Guardar sesión de forma segura
                        await SessionService.SaveSessionAsync(token, email);

                        await DisplayAlert("Bienvenido", $"Usuario autenticado: {email}\nSesión guardada.", "OK");
                        LblStatus.Text = "Autenticado correctamente ✅";

                        // Aquí descomentarías esto cuando tengas tu AppShell lista:
                        // Application.Current.MainPage = new AppShell();
                    }
                    else
                    {
                        await DisplayAlert("Error", "No se pudo recuperar el correo del usuario.", "OK");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Login fallido: " + ex.Message, "OK");
            LblStatus.Text = "Error en login.";
        }
        finally
        {
            LoadingOverlay.IsVisible = false;
        }
    }

    private async Task<string> ExchangeCodeForTokenAsync(string code, string codeVerifier)
    {
        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("grant_type", "authorization_code"),
            new KeyValuePair<string, string>("client_id", AuthConfig.ClientId),
            new KeyValuePair<string, string>("code", code),
            new KeyValuePair<string, string>("redirect_uri", AuthConfig.RedirectUri),
            new KeyValuePair<string, string>("code_verifier", codeVerifier)
        });

        // Clerk intercambia el código por el Token
        var response = await _httpClient.PostAsync(AuthConfig.TokenUrl, content);

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("access_token").GetString();
        }

        return null;
    }

    private async Task<string> GetUserEmailFromClerk(string accessToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, AuthConfig.UserInfoUrl);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request);
        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            // Clerk retorna el email en el objeto JSON de usuario
            if (doc.RootElement.TryGetProperty("email", out var emailElement))
            {
                return emailElement.GetString();
            }
        }
        return null;
    }
}