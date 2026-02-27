using SageX3OutlookApplication.Responses;

namespace SageX3OutlookApplication.Interfaces;
public interface ISageAuthService
{
    Task<TokenResponse?> GetTokenAsync();

    // Authenticates with Sage X3 and returns a token
    Task<TokenResponse?> AuthenticateAsync(string username, string password);

    // Checks if the current cached token is still valid
    Task<bool> IsAuthenticatedAsync();

    // Clears the token from the cache
    Task LogoutAsync();
}