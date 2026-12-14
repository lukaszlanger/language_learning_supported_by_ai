using LanguageLearningAI.API.Auth;
using LanguageLearningAI.Core.Dtos;
using LanguageLearningAI.Service.Services;
using Microsoft.AspNetCore.Mvc;

namespace LanguageLearningAI.API.Controllers
{
    [ApiController]
    [Route("api/flashcard")]
    public class FlashcardController : ControllerBase
    {
        private readonly FlashcardService _flashcardService;
        private readonly LessonService _lessonService;
        private readonly AuthService _authService;

        public FlashcardController(
            FlashcardService flashcardService,
            LessonService lessonService,
            AuthService authService)
        {
            _flashcardService = flashcardService;
            _lessonService = lessonService;
            _authService = authService;
        }

        [HttpGet("allByLessonId/{lessonId}")]
        public async Task<ActionResult<IEnumerable<FlashcardDto>>> GetAllFlashcardsByLessonId(int lessonId)
        {
            if (!await _lessonService.IsOwnedByAsync(lessonId, User.GetUserId()))
            {
                return NotFound();
            }

            var flashcards = await _flashcardService.GetFlashcardsByLessonIdAsync(lessonId);

            return Ok(flashcards);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateFlashcard([FromBody] FlashcardCreateDto flashcardCreateDto)
        {
            var userId = User.GetUserId();
            if (!await _lessonService.IsOwnedByAsync(flashcardCreateDto.LessonId, userId))
            {
                return NotFound();
            }

            var lessonDetails = await _lessonService.GetLessonByIdAsync(flashcardCreateDto.LessonId);
            var userDetails = await _authService.GetUserByIdAsync(userId);
            if (userDetails == null)
            {
                return Unauthorized();
            }

            return Ok(await _flashcardService.CreateAsync(
                userDetails.NativeLanguage,
                lessonDetails.LearningLanguage,
                lessonDetails.Topic,
                lessonDetails.DifficultyLevel,
                lessonDetails.Id,
                flashcardCreateDto.Term,
                flashcardCreateDto.Translation,
                flashcardCreateDto.Details,
                flashcardCreateDto.Usage));
        }

        [HttpPost("generateWithAI")]
        public async Task<IActionResult> GenerateFlashcardsWithAI([FromQuery] int lessonId)
        {
            var userId = User.GetUserId();
            if (!await _lessonService.IsOwnedByAsync(lessonId, userId))
            {
                return NotFound();
            }

            return Ok(await _flashcardService.GenerateAndSaveFlashcardsAsync(userId, lessonId));
        }
    }
}
