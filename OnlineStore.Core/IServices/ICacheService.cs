using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Core.IServices
{
    public interface ICacheService
    {
        Task SetCacheKeyAsync(string cacheKey,object response,TimeSpan expireTime);
        Task<string> GetCacheKeyAsync(string cacheKey);
    }
}
