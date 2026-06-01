

using Quiz.Models;
using System.ComponentModel.DataAnnotations;

namespace Quiz.Models
{
    public class Question
    {
        public int Id { get; set; }

        public int TechnologyId { get; set; }
        public Technology? Technology { get; set; }

        [Required, MaxLength(1000)]
        public string QuestionText { get; set; } = string.Empty;

        public string Level { get; set; } = "";

        public bool IsActive { get; set; } = true;

        public ICollection<Option> Options { get; set; } = new List<Option>();
    }
}
