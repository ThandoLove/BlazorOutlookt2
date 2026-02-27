using SageX3OutlookApplication.Interfaces;
using SageX3OutlookApplication.Responses;
using System;
using System.Threading.Tasks;

namespace SageX3OutlookInfrastructure.SageX3;

public class MockSageAuthService : ISageAuthService
{
    private readonly ITokenCacheService _cache;

    public MockSageAuthService(ITokenCacheService cache)
    {
        _cache = cache;
    }

    // Fixed: Now returns a fake token instead of crashing
    public async Task<TokenResponse?> AuthenticateAsync(string username, string password)
    {
        return await GetTokenAsync();
    }

    // Fixed: Always returns true so you can access the dashboard in Mock mode
    public Task<bool> IsAuthenticatedAsync()
    {
        return Task.FromResult(true);
    }

    // Fixed: Completes without error
    public Task LogoutAsync()
    {
        return Task.CompletedTask;
    }

    // This handles the fake token generation logic
    public async Task<TokenResponse?> GetTokenAsync()
    {
        var cached = await _cache.GetTokenAsync();

        if (cached != null && cached.ExpiresAt > DateTime.UtcNow)
            return cached;

        // Simulate token retrieval for testing
        var token = new TokenResponse
        {
            AccessToken = Guid.NewGuid().ToString(),
            ExpiresAt = DateTime.UtcNow.AddMinutes(60)
        };

        await _cache.SaveTokenAsync(token);  


        return token;
    }
}



