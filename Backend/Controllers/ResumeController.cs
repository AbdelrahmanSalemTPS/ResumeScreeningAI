using Microsoft.AspNetCore.Mvc;
using ResumeScreeningAI.Backend.Models;
using ResumeScreeningAI.Services;

namespace ResumeScreeningAI.Backend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ResumeController : ControllerBase
    {
        private readonly ResumeParser _parser;
        private readonly GroqEvaluator _evaluator;
        private readonly ILogger<ResumeController> _logger;

        public ResumeController(ResumeParser parser, GroqEvaluator evaluator, ILogger<ResumeController> logger)
        {
            _parser = parser;
            _evaluator = evaluator;
            _logger = logger;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> Analyze([FromForm] string jobDescription, [FromForm] List<IFormFile> resumes)
        {
            List<ResumeAnalysisResult> results = [];

            try
            {
                _logger.LogInformation("🔍 Received {Count} resumes for analysis.", resumes.Count);

                foreach (IFormFile file in resumes)
                {
                    string text = _parser.ExtractText(file);
                    ResumeAnalysisResult result = await _evaluator.EvaluateAsync(text, jobDescription, file.FileName);
                    results.Add(result);
                }

                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ An error occurred during resume analysis.");
                return StatusCode(500, "Something went wrong while analyzing resumes.");
            }
        }
    }
}