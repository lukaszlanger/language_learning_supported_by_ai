using LanguageLearningAI.API.Auth;
using LanguageLearningAI.Core.Dtos;
using LanguageLearningAI.Service.Services;
using Microsoft.AspNetCore.Mvc;

namespace LanguageLearningAI.API.Controllers
{
    [ApiController]
    [Route("api/quiz")]
    public class QuizController : ControllerBase
    {
        private readonly QuizService _quizService;
        private readonly LessonService _lessonService;

        public QuizController(QuizService quizService, LessonService lessonService)
        {
            _quizService = quizService;
            _lessonService = lessonService;
        }

        [HttpPost("generateWithAI")]
        public async Task<IActionResult> GenerateQuiz([FromQuery] int lessonId)
        {
            if (!await _lessonService.IsOwnedByAsync(lessonId, User.GetUserId()))
            {
                return NotFound();
            }

            var quiz = await _quizService.GenerateAndSaveQuizAsync(lessonId);

            return Ok(quiz);
        }

        [HttpGet("allByLessonId/{lessonId}")]
        public async Task<ActionResult<IEnumerable<QuizDto>>> GetAllQuizzesByLesson(int lessonId)
        {
            if (!await _lessonService.IsOwnedByAsync(lessonId, User.GetUserId()))
            {
                return NotFound();
            }

            var quizzes = await _quizService.GetAllQuizzesByLessonAsync(lessonId);
            return Ok(quizzes);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateQuiz([FromBody] QuizDto quiz)
        {
            var lessonId = await _quizService.GetLessonIdForQuizAsync(quiz.Id);
            if (lessonId == null || !await _lessonService.IsOwnedByAsync(lessonId.Value, User.GetUserId()))
            {
                return NotFound();
            }

            await _quizService.UpdateQuizAsync(quiz);
            return Ok();
        }
    }

}
