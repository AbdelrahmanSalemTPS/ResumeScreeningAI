namespace ResumeScreeningAI.Backend.Models
{
    public class ResumeAnalysisResult
    {
        public string FileName { get; set; } = string.Empty;
        public int Score { get; set; }
        public List<string> MatchedSkills { get; set; } = [];
        public List<string> MissingSkills { get; set; } = [];
        public string Summary { get; set; } = string.Empty;
    }
}