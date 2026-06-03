using OpenAI.Chat;
using System.ClientModel;
using System.Text.Json;
using VideoNoteExtractor.Api.Models;

namespace VideoNoteExtractor.Api.Services;

public interface IOpenAiService
{
    Task<ExtractedNotes> GenerateNotesAsync(string transcript);
}

public class OpenAiService : IOpenAiService
{
    private readonly string _endpoint;
    private readonly string _apiKey;
    private readonly string _deploymentName;
    private readonly ILogger<OpenAiService> _logger;

    public OpenAiService(IConfiguration config, ILogger<OpenAiService> logger)
    {
        _endpoint = config["AzureOpenAI:Endpoint"] ?? throw new InvalidOperationException("Azure OpenAI endpoint not configured");
        _apiKey = config["AzureOpenAI:ApiKey"] ?? throw new InvalidOperationException("Azure OpenAI API key not configured");
        _deploymentName = config["AzureOpenAI:ChatDeploymentName"] ?? "gpt-4o-mini";
        _logger = logger;
    }

    public async Task<ExtractedNotes> GenerateNotesAsync(string transcript)
    {
        try
        {
            _logger.LogInformation("Starting notes generation from transcript");

            // Initialize OpenAI client with Azure endpoint
            var client = new OpenAI.OpenAIClient(new ApiKeyCredential(_apiKey), new OpenAI.OpenAIClientOptions
            {
                Endpoint = new Uri(_endpoint)
            });
            var chatClient = client.GetChatClient(_deploymentName);

            // Create the prompt for notes extraction
            var prompt = $@"
You are an expert note-taking assistant. Analyze the following transcript and extract:
1. A brief summary (2-3 sentences)
2. Key points (bullet list, 3-5 items)
3. Timestamps with key moments (in MM:SS format where mentioned)
4. Action items/tasks (bullet list, if any)

Respond in JSON format ONLY with this structure:
{{
  ""summary"": ""brief summary here"",
  ""keyPoints"": [""point 1"", ""point 2""],
  ""timestamps"": [
    {{""time"": ""00:00"", ""content"": ""opening content""}},
    {{""time"": ""02:30"", ""content"": ""key moment""}}
  ],
  ""actionItems"": [""task 1"", ""task 2""]
}}

TRANSCRIPT:
{transcript}
";

            var messages = new List<ChatMessage>
            {
                new UserChatMessage(prompt)
            };

            var response = await chatClient.CompleteChatAsync(
                messages,
                new ChatCompletionOptions
                {
                    Temperature = 0.3f,
                    MaxOutputTokenCount = 2000
                });
            var responseText = response.Value.Content[0].Text;

            _logger.LogInformation("Parsing GPT response");

            // Parse JSON response
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            // Find JSON in response (in case there's extra text)
            var jsonStart = responseText.IndexOf('{');
            var jsonEnd = responseText.LastIndexOf('}');
            var jsonContent = responseText.Substring(jsonStart, jsonEnd - jsonStart + 1);

            var extractedNotes = JsonSerializer.Deserialize<ExtractedNotes>(jsonContent, jsonOptions)
                ?? throw new InvalidOperationException("Failed to parse GPT response");

            extractedNotes.RawTranscript = transcript;

            _logger.LogInformation("Notes generation completed successfully");
            return extractedNotes;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Notes generation error: {ex.Message}");
            throw;
        }
    }
}
