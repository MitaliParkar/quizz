using System.ComponentModel.DataAnnotations;

namespace Quiz.Models
{
    public class Technology
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty; 

        public bool IsActive { get; set; } = true;

        public DateTime? StartDateTime { get; set; }

        public DateTime? EndDateTime { get; set; }



        public ICollection<Question> Questions { get; set; } = new List<Question>();
    }
}