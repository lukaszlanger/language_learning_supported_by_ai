using LanguageLearningAI.API.Auth;
using LanguageLearningAI.Core.Dtos;
using LanguageLearningAI.Service.Services;
using Microsoft.AspNetCore.Mvc;

namespace LanguageLearningAI.API.Controllers
{
    [Route("api/lesson")]
    [ApiController]
    public class LessonController : ControllerBase
    {
        private readonly LessonService _lessonService;

        public LessonController(LessonService lessonService)
        {
            _lessonService = lessonService;
        }

        [HttpGet("allLessonsByUser/{userId}")]
        public async Task<IActionResult> GetAllLessonsByUser(string userId)
        {
            if (userId != User.GetUserId())
            {
                return Forbid();
            }

            var lessons = await _lessonService.GetLessonsByUserAsync(userId);
            return Ok(lessons);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLessonById(int id)
        {
            if (!await _lessonService.IsOwnedByAsync(id, User.GetUserId()))
            {
                return NotFound();
            }

            var lesson = await _lessonService.GetLessonByIdAsync(id);
            return Ok(lesson);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateLesson([FromBody] LessonCreateDto createLessonDto)
        {
            createLessonDto.UserId = User.GetUserId();
            var lesson = await _lessonService.CreateAsync(createLessonDto);
            return Ok(lesson);
        }
    }
}
