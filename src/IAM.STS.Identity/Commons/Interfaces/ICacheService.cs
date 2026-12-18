using System.Threading.Tasks;

namespace IAM.STS.Identity.Commons.Interfaces;

public interface ICacheService
{
    public Task<string> RevokeToken(string userId);
}