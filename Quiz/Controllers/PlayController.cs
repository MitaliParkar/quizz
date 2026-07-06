

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quiz.Data;
using Quiz.Models;
using System.Security.Claims;

namespace Quiz.Controllers
{
    [Authorize(Roles = "Admin,User")]
    [ApiController]
    [Route("api/play")]
    public class PlayController : ControllerBase
    {
        private readonly QuizDbContext _db;
        private readonly Random _rand = new();

        public PlayController(QuizDbContext db)
        {
            _db = db;
        }

        [HttpGet("technologies-with-count")]
        public async Task<IActionResult> GetTechnologies()
        {
            var data = await _db.Technologies
                .Select(t => new
                {
                    t.Id,
                    t.Name,
                    questionCount = t.Questions.Count()
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("questions")]
        public async Task<IActionResult> GetQuestions(int technologyId, string level, int count = 5)
        {
            
            var questions = await _db.Questions
                //.Where(q => q.TechnologyId == technologyId && q.Level == level)
                .Where(q => q.TechnologyId == technologyId &&
                    q.Level != null &&
                    q.Level.Trim().ToLower() == level.Trim().ToLower()
                 )
                .Include(q => q.Options)
                .ToListAsync();

           
            if (!questions.Any())
                return Ok(new List<object>());

            var randomized = questions
                .OrderBy(q => _rand.Next())
                .ToList();

            var selected = randomized
                .Take(count)
                .ToList();

            return Ok(selected.Select(q => new
            {
                q.Id,
                q.QuestionText,
                options = q.Options
                    .OrderBy(o => _rand.Next())
                    .Select(o => new
                    {
                        o.Id,
                        o.OptionText
                    })
            }));
        }

        [HttpGet("levels")]
        public async Task<IActionResult> GetLevels(int technologyId)
        {
            var levels = await _db.Questions
                .Where(q => q.TechnologyId == technologyId)
                .GroupBy(q => q.Level)
                .Select(g => new {
                    level = g.Key,
                    count = g.Count()
                })
                .ToListAsync();

            return Ok(levels);
        }

        [HttpPost("submit")]
        public async Task<IActionResult> Submit([FromBody] SubmitDto dto)
        {
            bool correct = await _db.Options
                .AnyAsync(o =>
                    o.Id == dto.OptionId &&
                    o.QuestionId == dto.QuestionId &&
                    o.IsCorrect);

            return Ok(new { correct });
        }

        [Authorize]
        [HttpPost("save-attempt")]
        public async Task<IActionResult> SaveAttempt([FromBody] SaveAttemptDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var attempt = new QuizAttempt
            {
                TechnologyId = dto.TechnologyId,
                Score = dto.Score,
                Total = dto.Total,
                UserId = userId,
                AttemptedOn = DateTime.UtcNow
            };

            _db.QuizAttempts.Add(attempt);
            await _db.SaveChangesAsync();

            return Ok();
        }

        [Authorize]
        [HttpGet("history/{techId}")]
        public async Task<IActionResult> GetHistory(int techId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var data = await _db.QuizAttempts
                .Where(a => a.UserId == userId && a.TechnologyId == techId)
                .OrderByDescending(a => a.AttemptedOn)
                .Take(3)
                .Select(a => new
                {
                    date = a.AttemptedOn,
                    score = a.Score,
                    total = a.Total
                })
                .ToListAsync();

            return Ok(data);
        }
        //[HttpGet("leaderboard-all")]
        //public async Task<IActionResult> LeaderboardAll()
        //{
        //    var data = await _db.QuizAttempts
        //        .Include(a => a.User)
        //        .Include(a => a.Technology)
        //        .ToListAsync();

        //    var result = data
        //        .GroupBy(a => a.Technology.Name)
        //        .Select(g => new
        //        {
        //            technology = g.Key,

        //            users = g
        //                .GroupBy(x => x.UserId) // ✅ one record per user
        //                .Select(u => u
        //                    .OrderByDescending(x => x.AttemptedOn) // ✅ latest attempt
        //                    .First())
        //                .OrderByDescending(x => x.Score) // ✅ rank by score
        //                .Take(5)
        //                .Select(x => new
        //                {
        //                    // ✅ CLEAN USERNAME (IMPORTANT FIX)
        //                    username = x.User.UserName.Contains("@")
        //                        ? x.User.UserName.Split('@')[0]
        //                        : x.User.UserName,

        //                    score = x.Score,
        //                    total = x.Total
        //                })
        //        });

        //    return Ok(result);
        //}
        [HttpGet("leaderboard-all")]
        public async Task<IActionResult> LeaderboardAll()
        {
            var data = await _db.QuizAttempts
                .Include(a => a.User)
                .Include(a => a.Technology)
                .ToListAsync();

            var result = data
                .GroupBy(a => a.Technology.Name)
                .Select(g => new
                {
                    technology = g.Key,

                    users = g

                        .GroupBy(x => x.UserId)

                        .Select(u =>
                        {
                            var latest = u
                                .OrderByDescending(x => x.AttemptedOn)
                                .First();

                            return new
                            {
                                username = latest.User.UserName.Contains("@")
                                    ? latest.User.UserName.Split('@')[0]
                                    : latest.User.UserName,

                                score = latest.Score,
                                total = latest.Total
                            };
                        })

                        .OrderByDescending(x => x.score)

                        .Take(5)
                });

            return Ok(result);
        }

    }

    public record SubmitDto(int QuestionId, int OptionId);
}