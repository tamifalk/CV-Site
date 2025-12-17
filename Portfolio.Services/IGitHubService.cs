using Octokit;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portfolio.Services
{
    public interface IGitHubService
    {
        // מחזירה את הפורטפוליו האישי המורחב (משתמש ב-DTO)
        Task<IReadOnlyList<PortfolioRepositoryDto>> GetPortfolio();

        // פונקציית החיפוש: מקבלת פרמטרים אופציונליים ומחזירה את מודל Octokit
        Task<IReadOnlyList<Repository>> SearchRepositories(
            string repoName,
            string language,
            string userName);

        Task<IReadOnlyList<Activity>> GetAllUserPerformed(string userName);
        string GetUserName();
    }
}