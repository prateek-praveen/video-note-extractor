using OpenAI.Audio;
using System.ClientModel;
using System.Diagnostics;

namespace VideoNoteExtractor.Api.Services;

public interface IWhisperService
{
    Task<string> TranscribeAudioAsync(string filePath);
}

public class WhisperService : IWhisperService
{
    private readonly string _endpoint;
    private readonly string _apiKey;
    private readonly string _deploymentName;
    private readonly ILogger<WhisperService> _logger;

    public WhisperService(IConfiguration config, ILogger<WhisperService> logger)
    {
        _endpoint = config["AzureOpenAI:Endpoint"] ?? throw new InvalidOperationException("Azure OpenAI endpoint not configured");
        _apiKey = config["AzureOpenAI:ApiKey"] ?? throw new InvalidOperationException("Azure OpenAI API key not configured");
        _deploymentName = config["AzureOpenAI:WhisperDeploymentName"] ?? "whisper";
        _logger = logger;
    }

    public async Task<string> TranscribeAudioAsync(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Audio file not found: {filePath}");
            }

            // Initialize OpenAI client with Azure endpoint
            var client = new OpenAI.OpenAIClient(new ApiKeyCredential(_apiKey), new OpenAI.OpenAIClientOptions
            {
                Endpoint = new Uri(_endpoint)
            });
            var audioClient = client.GetAudioClient(_deploymentName);

            _logger.LogInformation($"Starting transcription for file: {filePath}");

            // Read file as stream
            using var fileStream = File.OpenRead(filePath);

            // Call Whisper API
            var transcription = await audioClient.TranscribeAudioAsync(
                fileStream,
                Path.GetFileName(filePath)
            );

            _logger.LogInformation("Transcription completed successfully");
            return transcription.Value.Text;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Transcription error: {ex.Message}");
            throw;
        }
    }
}
