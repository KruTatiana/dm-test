using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;

namespace dm365news.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MockController : ControllerBase
    {
        private readonly string _mockDataPath = Path.Combine(Directory.GetCurrentDirectory(), "NewsData", "NewsData.json");

        [HttpGet]
        public async Task<IActionResult> GetMockData()
        {
            if (!System.IO.File.Exists(_mockDataPath))
                return NotFound("Mock data file not found");

            var json = await System.IO.File.ReadAllTextAsync(_mockDataPath);
            return Content(json, "application/json");
        }
    }
}
