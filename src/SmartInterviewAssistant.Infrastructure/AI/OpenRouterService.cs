using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using SmartInterviewAssistant.Application.DTOs;
using SmartInterviewAssistant.Application.Interfaces;
using SmartInterviewAssistant.Domain.Entities;
using SmartInterviewAssistant.Infrastructure.Options;

namespace SmartInterviewAssistant.Infrastructure.AI;

public sealed class OpenRouterService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly OpenRouterOptions _options;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public OpenRouterService(HttpClient httpClient, OpenRouterOptions options)
    {
        _httpClient = httpClient;
        _options = options;

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException("OpenRouter ApiKey is missing.");
        }

        if (string.IsNullOrWhiteSpace(_options.Model))
        {
            throw new InvalidOperationException("OpenRouter Model is missing.");
        }
    }

    public Task<AnalyzeResumeResponse> AnalyzeResumeAsync(string resumeText, CancellationToken cancellationToken = default)
    {
        string prompt = """
You are an expert technical recruiter for .NET hiring.
Analyze the following resume text.

Return ONLY valid JSON in this exact shape:
{

"skills": ["string"],
  "experienceLevel": "Fresher|Mid-Level|Senior",
  "rating": 1
}

Rules:
- Extract only relevant technical skills.
- experienceLevel must be exactly one of: Fresher, Mid-Level, Senior.
- rating must be an integer from 1 to 10.
- Do not include markdown.
- Do not include explanations.

Resume:
{RESUME_PLACEHOLDER}
""";

        prompt = prompt.Replace("{RESUME_PLACEHOLDER}", resumeText);

        return ExecuteJsonAsync<AnalyzeResumeResponse>(prompt, 0.2m, cancellationToken);
    }

    public Task<GenerateQuestionsResponse> GenerateQuestionsAsync(IReadOnlyCollection<string> skills, CancellationToken cancellationToken = default)
    {
        string prompt = """
You are a senior .NET interviewer.
Generate 5 interview questions based on these candidate skills.

Skills: {SKILLS_PLACEHOLDER}

Return ONLY valid JSON in this exact shape:
{
  "questions": ["string"]
}

Rules:
- Generate exactly 5 questions.
- Questions must be concise and technical.
- Questions must be relevant to the provided skills.
- Do not include markdown.
- Do not include explanations.
""";

        prompt = prompt.Replace("{SKILLS_PLACEHOLDER}", string.Join(", ", skills));

        return ExecuteJsonAsync<GenerateQuestionsResponse>(prompt, 0.7m, cancellationToken);
    }



    public Task<AnswerEvaluationResponse> EvaluateAnswerAsync(
        string question,
        string answer,
        IReadOnlyCollection<string> skills,
        string experienceLevel,
        CancellationToken cancellationToken = default)
    {
        string prompt = """
You are acting as a technical interviewer.
Evaluate the candidate answer.

Candidate skills: {SKILLS_PLACEHOLDER}
Candidate experience level: {EXPERIENCE_PLACEHOLDER}
Question: {QUESTION_PLACEHOLDER}
Answer: {ANSWER_PLACEHOLDER}

Return ONLY valid JSON in this exact shape:
{
  "score": 1,
  "feedback": "string"
}

Rules:
- score must be an integer from 1 to 10.
- feedback must be short, actionable, and professional.
- Consider correctness, depth, clarity, and relevance.
- Do not include markdown.
- Do not include explanations outside JSON.
""";

        prompt = prompt.Replace("{SKILLS_PLACEHOLDER}", string.Join(", ", skills))
                       .Replace("{EXPERIENCE_PLACEHOLDER}", experienceLevel)
                       .Replace("{QUESTION_PLACEHOLDER}", question)
                       .Replace("{ANSWER_PLACEHOLDER}", answer);

        return ExecuteJsonAsync<AnswerEvaluationResponse>(prompt, 0.2m, cancellationToken);
    }

    public Task<FinalSummaryResponse> GenerateFinalSummaryAsync(CandidateSession session, CancellationToken cancellationToken = default)
    {
        string turns = string.Join(
            Environment.NewLine,
            session.Turns.Select(t =>
                $"Q{t.Order}: {t.Question}{Environment.NewLine}" +
                $"A{t.Order}: {t.Answer}{Environment.NewLine}" +
                $"Score{t.Order}: {t.Score}{Environment.NewLine}" +
                $"Feedback{t.Order}: {t.Feedback}"));

        string prompt = """
You are a hiring evaluation assistant for .NET developer interviews.
Create a final interview summary.

Resume Experience Level: {EXPERIENCE_PLACEHOLDER}
Resume Rating: {RATING_PLACEHOLDER}
Skills: {SKILLS_PLACEHOLDER}
Interview Turns:
{TURNS_PLACEHOLDER}

Return ONLY valid JSON in this exact shape:
{
  "overallRating": 0.0,
  "strengths": ["string"],
  "weaknesses": ["string"],
  "recommendation": "string"
}

Rules:
- overallRating must be a number from 1 to 10.
- strengths must contain 2 to 4 concise points.
- weaknesses must contain 2 to 4 concise points.
- recommendation must be one of: Proceed to next round, Hold for review, Reject.
- Do not include markdown.
- Do not include explanations outside JSON.
""";

        prompt = prompt.Replace("{EXPERIENCE_PLACEHOLDER}", session.ExperienceLevel)
                       .Replace("{RATING_PLACEHOLDER}", session.ResumeRating.ToString())
                       .Replace("{SKILLS_PLACEHOLDER}", string.Join(", ", session.Skills))
                       .Replace("{TURNS_PLACEHOLDER}", turns);

        return ExecuteJsonAsync<FinalSummaryResponse>(prompt, 0.3m, cancellationToken);
    }

    private async Task<T> ExecuteJsonAsync<T>(string prompt, decimal temperature, CancellationToken cancellationToken)
    {
        var request = new OpenRouterChatRequest
        {
            Model = _options.Model,
            Temperature = temperature,
            ResponseFormat = new OpenRouterResponseFormat
            {
                Type = "json_object"
            },
            Messages =
            [
                new OpenRouterMessage
                {
                    Role = "system",
                    Content = "You are a precise AI interviewer. Always follow the required JSON format exactly."
                },
                new OpenRouterMessage
                {
                    Role = "user",
                    Content = prompt
                }
            ]
        };

        using HttpRequestMessage httpRequest = new(HttpMethod.Post, "chat/completions");
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);

        if (!string.IsNullOrWhiteSpace(_options.Referer))
        {
            httpRequest.Headers.TryAddWithoutValidation("HTTP-Referer", _options.Referer);
        }

        if (!string.IsNullOrWhiteSpace(_options.AppTitle))
        {
            httpRequest.Headers.TryAddWithoutValidation("X-Title", _options.AppTitle);
        }

        string requestJson = JsonSerializer.Serialize(request, _jsonOptions);
        httpRequest.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");

        using HttpResponseMessage response = await _httpClient.SendAsync(httpRequest, cancellationToken);
        string responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"OpenRouter request failed. Status: {(int)response.StatusCode}. Response: {responseBody}");
        }

        OpenRouterChatResponse? chatResponse = JsonSerializer.Deserialize<OpenRouterChatResponse>(responseBody, _jsonOptions);
        string? content = chatResponse?.Choices?.FirstOrDefault()?.Message?.Content;

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidOperationException("OpenRouter returned an empty response.");
        }

        string json = ExtractJson(content);
        T? result = JsonSerializer.Deserialize<T>(json, _jsonOptions);

        if (result is null)
        {
            throw new InvalidOperationException($"Unable to deserialize model response to {typeof(T).Name}. Raw content: {content}");
        }

        return result;
    }

    private static string ExtractJson(string content)
    {
        string trimmed = content.Trim();

        if (trimmed.StartsWith("```"))
        {
            int firstBrace = trimmed.IndexOf('{');
            int lastBrace = trimmed.LastIndexOf('}');
            if (firstBrace >= 0 && lastBrace > firstBrace)
            {
                return trimmed[firstBrace..(lastBrace + 1)];
            }
        }

        return trimmed;
    }

    private sealed class OpenRouterChatRequest
    {
        public string Model { get; set; } = string.Empty;
        public decimal Temperature { get; set; }
        public List<OpenRouterMessage> Messages { get; set; } = new();
        public OpenRouterResponseFormat? ResponseFormat { get; set; }
    }

    private sealed class OpenRouterMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    private sealed class OpenRouterResponseFormat
    {
        public string Type { get; set; } = string.Empty;
    }

    private sealed class OpenRouterChatResponse
    {
        public List<OpenRouterChoice>? Choices { get; set; }
    }

    private sealed class OpenRouterChoice
    {
        public OpenRouterMessage? Message { get; set; }
    }
}
