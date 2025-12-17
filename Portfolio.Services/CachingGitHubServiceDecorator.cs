using Octokit;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory; // נחוץ ל-Caching
using System;
using System.Linq;

namespace Portfolio.Services
{
    public class CachingGitHubServiceDecorator : IGitHubService
    {
        private readonly IGitHubService _innerService; 
        private readonly IMemoryCache _cache;
        private const string DataKey = "MyPortfolioData";
        private const string LastUpdateTimeKey = "GitHubUserLastPushTime";
        private const int CacheDurationMinutes = 60;

        public CachingGitHubServiceDecorator(IGitHubService innerService, IMemoryCache cache)
        {
            _innerService = innerService;
            _cache = cache;
        }
        public async Task<IReadOnlyList<PortfolioRepositoryDto>> GetPortfolio()
        {
            _cache.TryGetValue(LastUpdateTimeKey, out DateTimeOffset? cachedLastPushTime);

            var userEvents = await _innerService.GetAllUserPerformed( 
                 _innerService.GetUserName()); 

            var latestPushTime = userEvents
                .Where(e => e.Type == "PushEvent")
                .Select(e => e.CreatedAt)
                .DefaultIfEmpty(DateTimeOffset.MinValue) 
                .Max();

            if (cachedLastPushTime.HasValue && latestPushTime <= cachedLastPushTime.Value)
            {
                if (_cache.TryGetValue(DataKey, out IReadOnlyList<PortfolioRepositoryDto> cachedRepos))
                {
                    return cachedRepos; // ✅ Cache Hit
                }
            }

            // קורא לשירות הפנימי האמיתי
            var resultList = await _innerService.GetPortfolio();

            // שמירה ב-Cache: גם את הנתונים וגם את תאריך העדכון האחרון
            if (resultList != null && resultList.Any())
            {
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(CacheDurationMinutes));

                // 🛠️ שמור את הנתונים
                _cache.Set(DataKey, resultList, cacheEntryOptions);

                // 🛠️ שמור את תאריך העדכון האחרון שנבדק
                _cache.Set(LastUpdateTimeKey, latestPushTime, cacheEntryOptions);
            }

            return resultList;
        }

        public Task<IReadOnlyList<Repository>> SearchRepositories(
            string repoName,
            string language,
            string userName)
        {
            return _innerService.SearchRepositories(repoName, language, userName);
        }

        public Task<IReadOnlyList<Activity>> GetAllUserPerformed(string userName)
        {
            return _innerService.GetAllUserPerformed(userName);
        }

        public string GetUserName()
        {
            return _innerService.GetUserName();
        }
    }
}