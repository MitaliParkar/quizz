



namespace Quiz.Models
{
    public class LoginDto
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class RegisterDto
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class ForgotPasswordDto
    {
        public string Email { get; set; } = "";
    }

    public class ChangePasswordDto
    {
        public string NewPassword { get; set; } = "";
    }

    public class SaveAttemptDto
    {
        public int TechnologyId { get; set; }
        public int Score { get; set; }
        public int Total { get; set; }
        public int TimeTakenSeconds { get; set; }
    }

    public class CreateTechnologyDto
    {
        public string Name { get; set; } = "";
    }

    public class OptionDto
    {
        public string Text { get; set; } = "";
        public bool IsCorrect { get; set; }
    }

    public class CreateQuestionDto
    {
        public int TechnologyId { get; set; }
        public string Level { get; set; } = "";
        public string QuestionText { get; set; } = "";
        public List<OptionDto> Options { get; set; } = new();
    }

    public class UpdateQuestionDto
    {
        public string Level { get; set; } = "";
        public string QuestionText { get; set; } = "";
        public List<OptionDto> Options { get; set; } = new();
    }
}