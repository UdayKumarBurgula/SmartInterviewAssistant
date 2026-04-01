using Microsoft.AspNetCore.Mvc;
using SmartInterviewAssistant.Application.DTOs;
using SmartInterviewAssistant.Application.Interfaces;

namespace SmartInterviewAssistant.Api.Controllers;

[ApiController]
[Route("api/interview")]
public sealed class InterviewController : ControllerBase
{
    private readonly IInterviewOrchestrator _interviewOrchestrator;

    public InterviewController(IInterviewOrchestrator interviewOrchestrator)
    {
        _interviewOrchestrator = interviewOrchestrator;
    }

    [HttpPost("start")]
    [ProducesResponseType(typeof(StartInterviewResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Start([FromBody] StartInterviewRequest request, CancellationToken cancellationToken)
    {
        StartInterviewResponse response = await _interviewOrchestrator.StartInterviewAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpPost("answer")]
    [ProducesResponseType(typeof(SubmitAnswerResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> SubmitAnswer([FromBody] SubmitAnswerRequest request, CancellationToken cancellationToken)
    {
        SubmitAnswerResponse response = await _interviewOrchestrator.SubmitAnswerAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{sessionId:guid}")]
    [ProducesResponseType(typeof(SessionStateResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetState([FromRoute] Guid sessionId, CancellationToken cancellationToken)
    {
        SessionStateResponse response = await _interviewOrchestrator.GetSessionStateAsync(sessionId, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{sessionId:guid}/summary")]
    [ProducesResponseType(typeof(FinalSummaryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary([FromRoute] Guid sessionId, CancellationToken cancellationToken)
    {
        FinalSummaryResponse response = await _interviewOrchestrator.GetFinalSummaryAsync(sessionId, cancellationToken);
        return Ok(response);
    }
}
