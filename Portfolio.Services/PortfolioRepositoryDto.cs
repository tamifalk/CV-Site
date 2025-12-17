using System;
using System.Collections.Generic;

namespace Portfolio.Services
{
    public class PortfolioRepositoryDto
    {
        public string HtmlUrl { get; set; }

        public IReadOnlyList<string> Languages { get; set; }

        public int Stars { get; set; }

        public int OpenPullRequestsCount { get; set; }

        public DateTimeOffset? LastCommitDate { get; set; }

        // נתונים נוספים לזיהוי
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsPrivate { get; set; }
    }
}