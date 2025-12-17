using Octokit;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Options;
using System;

namespace Portfolio.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly string _userName;

        // הקונסטרקטור מקבל רק את הטוקן, כיוון שה-Caching מטופל על ידי ה-Decorator
        public GitHubService(IOptions<GitHubOptions> options)
        {
            if (string.IsNullOrEmpty(options.Value.UserName))
            {
                throw new ArgumentNullException(nameof(options.Value.UserName), "GitHub User Name must be provided.");
            }

            _userName = options.Value.UserName;
            _client = new GitHubClient(new ProductHeaderValue("PortfolioApp-by-User"));

            if (!string.IsNullOrEmpty(options.Value.PersonalAccessToken))
            {
                _client.Credentials = new Credentials(options.Value.PersonalAccessToken);
            }
        }

        public async Task<IReadOnlyList<PortfolioRepositoryDto>> GetPortfolio()
        {
            // 1. קורא לכל המאגרים האישיים
            var reposFromGitHub = await _client.Repository.GetAllForUser(_userName);
            var resultList = new List<PortfolioRepositoryDto>();

            // 2. לולאה על כל מאגר לאיסוף הנתונים המורכבים
            foreach (var repo in reposFromGitHub)
            {
                
                var lastCommitDate = await GetLastCommitDateAsync(_userName, repo.Name);
                var languages = await _client.Repository.GetAllLanguages(_userName, repo.Name);
                var totalSize = languages.Sum(l => l.NumberOfBytes);
                var languagesList = languages
                    .Where(l => l.NumberOfBytes > 0) 
                    .Select(l =>
                    {
                         double percentage = (totalSize > 0) ? Math.Round((double)l.NumberOfBytes / totalSize * 100, 2) : 0;
                        return $"{l.Name} ({percentage}%)";
                    })
                    .ToList();

                // **מיפוי ל-DTO הנדרש**
                resultList.Add(new PortfolioRepositoryDto
                {
                    Name = repo.Name,
                    Description = repo.Description,
                    HtmlUrl = repo.HtmlUrl,
                    Languages = languagesList,
                    Stars = repo.StargazersCount,
                    // Octokit: OpenIssuesCount כולל Pull Requests פתוחים
                    OpenPullRequestsCount = repo.OpenIssuesCount,
                    LastCommitDate = lastCommitDate,
                    IsPrivate = repo.Private
                });
            }

            return resultList;
        }

        // פונקציית עזר פרטית: שולפת את תאריך הקומיט האחרון (משתמשת בפונקציה שונה של Octokit)
        private async Task<DateTimeOffset?> GetLastCommitDateAsync(string owner, string repoName)
        {
            try
            {
                // Octokit: קוראים רק לקומיט הראשון (הכי חדש)
                var commit = await _client.Repository.Commit.GetAll(owner, repoName, new ApiOptions { PageSize = 1, PageCount = 1 });
                return commit.FirstOrDefault()?.Commit.Author.Date;
            }
            catch (Exception ex)
            {
                // ניתן לכתוב ל-Log כאן אם יש צורך
                return null;
            }
        }

        // ** SearchRepositories: חיפוש רפוזיטורים ציבוריים **
        public async Task<IReadOnlyList<Repository>> SearchRepositories(
            string repoName,
            string language,
            string userName)
        {

            var queryBuilder = new List<string>();
            if (!string.IsNullOrWhiteSpace(repoName))
            {
                queryBuilder.Add(repoName);
            }
            if (!string.IsNullOrWhiteSpace(language))
            {
                queryBuilder.Add($"language:{language}");
            }
            if (!string.IsNullOrWhiteSpace(userName))
            {
                queryBuilder.Add($"user:{userName}");
            }

            var mainSearchTerm = string.Join(" ", queryBuilder);
            if (string.IsNullOrWhiteSpace(mainSearchTerm))
            {
                return new List<Repository>(); 
            }
            var request = new SearchRepositoriesRequest(mainSearchTerm)
            {
                SortField = RepoSearchSort.Stars,
                Order = SortDirection.Descending
            };
            var searchResult = await _client.Search.SearchRepo(request);

            return searchResult.Items;
        }
        public async Task<IReadOnlyList<Activity>> GetAllUserPerformed(string userName)
        {
            // Octokit יחזיר רק את הדף הראשון של האירועים, וזה מספיק לבדיקת עדכון.
            return await _client.Activity.Events.GetAllUserPerformed(userName, new ApiOptions { PageSize = 10, PageCount = 1 });
        }

        // 🛠️ מימוש חדש: מחזיר את שם המשתמש שהוזרק
        public string GetUserName()
        {
            return _userName;
        }

    }
}