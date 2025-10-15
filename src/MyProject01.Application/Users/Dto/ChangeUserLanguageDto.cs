using System.ComponentModel.DataAnnotations;

namespace MyProject01.Users.Dto
{
    public class ChangeUserLanguageDto
    {
        [Required]
        public string LanguageName { get; set; }
    }
}