using Microsoft.Extensions.Caching.Memory;
using Training.Web.Api.Models;

namespace Training.Web.Api.Services
{
    public interface ILandingPageConfigService
    {
        LandingPageConfigModel? GetConfig();
    }

    public class LandingPageConfigService : ILandingPageConfigService
    {
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;
        private const string CacheKey = "LandingPageConfig";

        public LandingPageConfigService(IConfiguration configuration, IMemoryCache cache)
        {
            _configuration = configuration;
            _cache = cache;
        }

        public LandingPageConfigModel? GetConfig()
        {
            // Tenta obter do cache
            if (_cache.TryGetValue(CacheKey, out LandingPageConfigModel? cachedConfig))
            {
                return cachedConfig;
            }

            // Lê do appsettings.json
            var config = _configuration.GetSection("LandingPage").Get<LandingPageConfigModel>();
            if (config == null)
                return null;

            // Armazena no cache por 10 minutos
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));

            _cache.Set(CacheKey, config, cacheOptions);

            return config;
        }
    }
}
