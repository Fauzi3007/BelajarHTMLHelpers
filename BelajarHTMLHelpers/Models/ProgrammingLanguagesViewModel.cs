namespace BelajarHTMLHelpers.Models
{
    public class ProgrammingLanguagesViewModel
    {
        public List<LanguageOption> LanguageOptions { get; set; }
    }

    public class LanguageOption
    {
        public string LanguageName { get; set; }
        public bool IsSelected { get; set; }
    }
}
