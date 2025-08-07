using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace ResumeScreeningAI.Services
{
    public class ResumeParser
    {
        public string ExtractText(IFormFile file)
        {
            using Stream stream = file.OpenReadStream();
            using PdfDocument pdf = PdfDocument.Open(stream);

            StringBuilder text = new();

            foreach (Page page in pdf.GetPages())
                text.AppendLine(page.Text);

            return text.ToString();
        }
    }
}