using System.Security.Claims;
using AiInterview.API.DTOs.Answers;
using AiInterview.API.DTOs.Interviews;
using AiInterview.API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AiInterview.API.Controllers;

[ApiController]
[Route("api/interviews")]
[Authorize]
public class InterviewsController : ControllerBase
{
    private readonly IInterviewService _interviewService;

    public InterviewsController(IInterviewService interviewService)
    {
        _interviewService = interviewService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(InterviewDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateInterview([FromBody] CreateInterviewRequestDto request)
    {
        var userId = GetUserId();
        var result = await _interviewService.CreateInterviewAsync(userId, request);
        return CreatedAtAction(nameof(GetInterview), new { id = result.Id }, result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<InterviewSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetInterviews()
    {
        var userId = GetUserId();
        var result = await _interviewService.GetUserInterviewsAsync(userId);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(InterviewDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInterview(Guid id)
    {
        var userId = GetUserId();
        var result = await _interviewService.GetInterviewAsync(id, userId);
        return Ok(result);
    }

    [HttpPost("{id:guid}/answers")]
    [ProducesResponseType(typeof(AnswerDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmitAnswer(Guid id, [FromBody] SubmitAnswerRequestDto request)
    {
        var userId = GetUserId();
        var result = await _interviewService.SubmitAnswerAsync(id, userId, request);
        return Ok(result);
    }

    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType(typeof(InterviewDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CompleteInterview(Guid id)
    {
        var userId = GetUserId();
        var result = await _interviewService.CompleteInterviewAsync(id, userId);
        return Ok(result);
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
