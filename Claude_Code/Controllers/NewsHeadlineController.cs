using Microsoft.AspNetCore.Mvc;

namespace Claude_Code.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NewsHeadlineController : ControllerBase
    {
        private static readonly string[] Categories = new[]
        {
            "Technology", "Science", "Health", "Business", "Sports", "Entertainment", "World"
        };

        private static readonly string[] Titles = new[]
        {
            "Breakthrough Discovery Stuns Scientists",
            "Markets Reach Record Highs Amid Optimism",
            "New Study Links Habits to Long-Term Wellbeing",
            "Tech Giants Announce Major Collaboration",
            "Championship Final Draws Millions of Viewers",
            "Renewable Energy Hits Historic Milestone",
            "Global Leaders Convene for Climate Summit"
        };

        private static readonly string[] Sources = new[]
        {
            "Reuters", "BBC", "AP News", "Bloomberg", "The Guardian"
        };

        private readonly ILogger<NewsHeadlineController> _logger;

        public NewsHeadlineController(ILogger<NewsHeadlineController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetNewsHeadlines")]
        public IEnumerable<NewsHeadline> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new NewsHeadline
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                Category = Categories[Random.Shared.Next(Categories.Length)],
                Title = Titles[Random.Shared.Next(Titles.Length)],
                Source = Sources[Random.Shared.Next(Sources.Length)]
            })
            .ToArray();
        }
    }
}
