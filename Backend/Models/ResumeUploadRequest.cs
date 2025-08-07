namespace ResumeScreeningAI.Backend.Models
{
    public class ResumeUploadRequest
    {
        public string JobDescription { get; set; } = string.Empty;
        public IFormFileCollection Resumes { get; set; } = default!;
    }
}