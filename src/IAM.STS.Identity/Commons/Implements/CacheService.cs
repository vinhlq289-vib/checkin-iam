using EasyCaching.Core;
using IAM.STS.Identity.Commons.Interfaces;
using IAM.STS.Identity.Commons.Models;
using IdentityServer4.EntityFramework.Interfaces;
using System;
using System.Threading.Tasks;

namespace IAM.STS.Identity.Commons.Implements;

public class CacheService : ICacheService
{
    private readonly IPersistedGrantDbContext _persistedGrantDb;
    private readonly IEasyCachingProvider _cachingProvider;

    public CacheService(
        IPersistedGrantDbContext persistedGrantDb,
        IEasyCachingProvider cachingProvider)
    {
        _persistedGrantDb = persistedGrantDb;
        _cachingProvider = cachingProvider;
    }

    public async Task<string> RevokeToken(string userId)
    {
        try
        {
            await _cachingProvider.RemoveAsync(userId);
            await _cachingProvider.SetAsync(userId, new RevokeTokenModel
            {
                CreateDate = DateTime.UtcNow,
                UserId = userId,
            }, TimeSpan.FromHours(1));

            return userId;
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }
}