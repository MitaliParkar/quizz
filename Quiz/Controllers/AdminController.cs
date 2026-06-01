




using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quiz.Data;
using Quiz.Models;

namespace Quiz.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly QuizDbContext _db;

        public AdminController(QuizDbContext db)
        {
            _db = db;
        }

        [HttpGet("dashboard/technology-question-count")]
        public async Task<IActionResult> Dashboard()
        {
            var data = await _db.Technologies
                .Select(t => new
                {
                    technology = t.Name,
                    questionCount = t.Questions.Count()
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("technologies")]
        public async Task<IActionResult> GetTechnologies()
        {
            return Ok(await _db.Technologies
                .Select(t => new { t.Id, t.Name })
                .ToListAsync());
        }

        [HttpPost("technology")]
        public async Task<IActionResult> CreateTechnology([FromBody] CreateTechnologyDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest();

            if (await _db.Technologies.AnyAsync(t => t.Name == dto.Name))
                return BadRequest();

            var tech = new Technology { Name = dto.Name };
            _db.Technologies.Add(tech);
            await _db.SaveChangesAsync();

            return Ok(new { tech.Id });
        }

        [HttpGet("questions/by-technology/{technologyId}")]
        public async Task<IActionResult> GetQuestionsByTechnology(int technologyId)
        {
            return Ok(await _db.Questions
                .Where(q => q.TechnologyId == technologyId)
                .Include(q => q.Options)
                .Select(q => new
                {
                    q.Id,
                    q.QuestionText,
                    q.Level,   
                    options = q.Options.Select(o => new
                    {
                        text = o.OptionText,
                        isCorrect = o.IsCorrect
                    })
                })
                .ToListAsync());
        }

        [HttpPost("question")]
        public async Task<IActionResult> CreateQuestion([FromBody] CreateQuestionDto dto)
        {
            if (dto.Options.Count(o => o.IsCorrect) != 1)
                return BadRequest();

            var question = new Question
            {
                TechnologyId = dto.TechnologyId,
                QuestionText = dto.QuestionText,
                Level = dto.Level,   
                Options = dto.Options.Select(o => new Option
                {
                    OptionText = o.Text,
                    IsCorrect = o.IsCorrect
                }).ToList()
            };

            _db.Questions.Add(question);
            await _db.SaveChangesAsync();

            return Ok(new { question.Id });
        }

        [HttpPut("question/{id}")]
        public async Task<IActionResult> UpdateQuestion(int id, [FromBody] UpdateQuestionDto dto)
        {
            var question = await _db.Questions
                .Include(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
                return NotFound();

            question.QuestionText = dto.QuestionText;
            question.Level = dto.Level;   

            var optionList = question.Options.ToList();
            for (int i = 0; i < optionList.Count; i++)
            {
                optionList[i].OptionText = dto.Options[i].Text;
                optionList[i].IsCorrect = dto.Options[i].IsCorrect;
            }

            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("question/{id}")]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            var q = await _db.Questions
                .Include(x => x.Options)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (q == null)
                return NotFound();

            _db.Options.RemoveRange(q.Options);
            _db.Questions.Remove(q);
            await _db.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("technology/{technologyId}")]
        public async Task<IActionResult> DeleteTechnology(int technologyId)
        {
            var tech = await _db.Technologies
                .Include(t => t.Questions)
                .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(t => t.Id == technologyId);

            if (tech == null)
                return NotFound();

            _db.Technologies.Remove(tech);
            await _db.SaveChangesAsync();

            return Ok();
        }
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _db.Users
                .Include(u => u.QuizAttempts) 
                .Select(u => new
                {
                    name = u.UserName,
                    email = u.Email,
                    attempts = u.QuizAttempts.Count(),
                    score = u.QuizAttempts.Sum(a => (int?)a.Score) ?? 0
                })
                .ToListAsync();

            return Ok(users);
        }

    }
}
