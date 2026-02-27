using SageX3OutlookApplication.Interfaces;
using SageX3OutlookApplication.Responses;

namespace SageX3OutlookInfrastructure.Caching;

public class DistributedTokenCacheService : ITokenCacheService
{
    private TokenResponse? _token;

    public Task<TokenResponse?> GetTokenAsync() => Task.FromResult(_token);

    // FIX: Renamed from StoreTokenAsync to SaveTokenAsync to match the interface
    public Task SaveTokenAsync(TokenResponse token)
    {
        _token = token;
        return Task.CompletedTask;
    }

    // FIX: Added the missing ClearTokenAsync method
    public Task ClearTokenAsync()
    {
        _token = null;
        return Task.CompletedTask;
    }
}
