using System.ComponentModel.DataAnnotations;

namespace Quiz.Models
{
    public class Option
    {
        public int Id { get; set; }

      
        public int QuestionId { get; set; }
        public Question? Question { get; set; }

        [Required, MaxLength(500)]
        public string OptionText { get; set; } = string.Empty;

        
        public bool IsCorrect { get; set; }
    }
}