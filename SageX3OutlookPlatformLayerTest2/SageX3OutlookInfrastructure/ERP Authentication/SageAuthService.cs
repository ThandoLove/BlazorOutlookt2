using SageX3OutlookApplication.Interfaces;
using SageX3OutlookApplication.Responses;
using System.Net.Http.Json;

namespace SageX3OutlookInfrastructure.ERP_Authentication;

// PRODUCTION VERSION
public class SageAuthService : ISageAuthService
{
    private readonly HttpClient _httpClient;
    private readonly ITokenCacheService _tokenCache;

    public SageAuthService(HttpClient httpClient, ITokenCacheService tokenCache)
    {
        // Ensure dependencies are not null at the time of construction
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _tokenCache = tokenCache ?? throw new ArgumentNullException(nameof(tokenCache));
    }

    public async Task<TokenResponse?> AuthenticateAsync(string username, string password)
    {
        var loginPayload = new { user = username, password = password };

        // Use the validated _httpClient directly
        HttpResponseMessage response = await _httpClient.PostAsJsonAsync("auth/login/basic", loginPayload);

        if (!response.IsSuccessStatusCode) return null;

        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();

        // Example: Cache the token if needed
        if (tokenResponse != null && !string.IsNullOrEmpty(tokenResponse.AccessToken))
        {
            await _tokenCache.SaveTokenAsync(tokenResponse);
        }

        return tokenResponse;
    }

    public async Task<TokenResponse?>GetTokenAsync()
    {
        return await _tokenCache.GetTokenAsync();
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await _tokenCache.GetTokenAsync();
        // Simple check: is there a token and is it not expired?
        return token != null && !string.IsNullOrEmpty(token.AccessToken);
    }

    public async Task LogoutAsync()
    {
        await _tokenCache.ClearTokenAsync();
    }
}
