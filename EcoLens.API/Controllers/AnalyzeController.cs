using Microsoft.AspNetCore.Mvc;
using EcoLens.API.Services;
using EcoLens.API.Models;

namespace EcoLens.API.Controllers
{
    public class AnalyzeRequest
    {
        public IFormFile? Image { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class AnalyzeController : ControllerBase
    {
        private readonly GeminiService _geminiService;
        private readonly ILogger<AnalyzeController> _logger;

        public AnalyzeController(GeminiService geminiService, ILogger<AnalyzeController> logger)
        {
            _geminiService = geminiService;
            _logger = logger;
        }

        [HttpGet("health")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult Health()
        {
            return Ok(new
            {
                status = "Ecolens API is running",
                version = "1.0.0",
                timestamp = DateTime.UtcNow
            });
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(15 * 1024 * 1024)]
        [ProducesResponseType(typeof(AnalysisResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Analyze([FromForm] AnalyzeRequest request)
        {
            var image = request.Image;

            if (image == null || image.Length == 0)
                return BadRequest(new { error = "No image provided. Please upload an image." });

            var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp", "image/gif" };

            if (!allowedTypes.Contains(image.ContentType.ToLowerInvariant()))
                return BadRequest(new { error = "Unsupported format. Please use JPG, PNG, or WebP." });

            if (image.Length > 10 * 1024 * 1024)
                return BadRequest(new { error = "Image is too large. Maximum size: 10 MB." });

            try
            {
                _logger.LogInformation("Analysis started for: {Filename} ({size} bytes)",
                    image.FileName, image.Length);

                using var memoryStream = new MemoryStream();
                await image.CopyToAsync(memoryStream);

                var base64Image = Convert.ToBase64String(memoryStream.ToArray());
                var result = await _geminiService.AnalyzeImageAsync(base64Image, image.ContentType);

                _logger.LogInformation("Analysis complete: {ObjectName}, Score: {Score}",
                    result.ObjectName, result.CarbonScore);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while analyzing the image");
                return StatusCode(500, new { error = $"Server Error: {ex.Message}" });
            }
        }
    }
}