using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using Octokit;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Portfolio.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public PortfolioController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("GetPortfolio")]
        public async Task<ActionResult<IEnumerable<PortfolioRepositoryDto>>> GetPortfolio()
        {
            var repos = await _gitHubService.GetPortfolio();

            if (repos == null || !repos.Any())
            {
                return Unauthorized("כשל בהזדהות או לא נמצאו מאגרים אישיים.");
            }

            return Ok(repos);
        }

        [HttpGet("SearchRepositories")]
        public async Task<ActionResult<IEnumerable<Repository>>> SearchRepositories(
            [FromQuery] string? repoName,
            [FromQuery] string? language,
            [FromQuery] string? userName)
        {
            // קורא לפונקציה בשם המדויק
            var searchResults = await _gitHubService.SearchRepositories(repoName, language, userName);

            if (searchResults == null || !searchResults.Any())
            {
                return NotFound("לא נמצאו מאגרים העונים לקריטריוני החיפוש.");
            }

            return Ok(searchResults);
        }
    }
}