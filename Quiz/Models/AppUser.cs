using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Quiz.Models
{
   

        public class AppUser : IdentityUser
        {
        public ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
    }

    }

