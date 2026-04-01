using Microsoft.AspNetCore.Mvc;
using SmartInterviewAssistant.Application.DTOs;
using SmartInterviewAssistant.Application.Interfaces;

namespace SmartInterviewAssistant.Api.Controllers;

[ApiController]
[Route("api/candidate")]
public sealed class CandidateController : ControllerBase
{
    private readonly IAIService _aiService;

    public CandidateController(IAIService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("analyze")]
    [ProducesResponseType(typeof(AnalyzeResumeResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> AnalyzeResume([FromBody] AnalyzeResumeRequest request, CancellationToken cancellationToken)
    {
        AnalyzeResumeResponse response = await _aiService.AnalyzeResumeAsync(request.Resume, cancellationToken);
        return Ok(response);
    }

    [HttpPost("questions")]
    [ProducesResponseType(typeof(GenerateQuestionsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GenerateQuestions([FromBody] GenerateQuestionsRequest request, CancellationToken cancellationToken)
    {
        GenerateQuestionsResponse response = await _aiService.GenerateQuestionsAsync(request.Skills, cancellationToken);
        return Ok(response);
    }
}
