
using Quiz.Models;

public class QuizAttempt
{
    public int Id { get; set; }
    public int TechnologyId { get; set; }
    public int Score { get; set; }
    public int Total { get; set; }

    public string UserId { get; set; }
    public AppUser User { get; set; }   

    public Technology Technology { get; set; }
    public DateTime AttemptedOn { get; set; } = DateTime.UtcNow;
    public int TimeTakenSeconds { get; set; }
}
