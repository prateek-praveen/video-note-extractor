using Microsoft.AspNetCore.Mvc;
using VideoNoteExtractor.Api.Models;
using VideoNoteExtractor.Api.Services;

namespace VideoNoteExtractor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class YoutubeController : ControllerBase
{
    private readonly IYoutubeService _youtubeService;
    private readonly IWhisperService _whisperService;
    private readonly IOpenAiService _openAiService;
    private readonly IFileService _fileService;
    private readonly ILogger<YoutubeController> _logger;

    public YoutubeController(
        IYoutubeService youtubeService,
        IWhisperService whisperService,
        IOpenAiService openAiService,
        IFileService fileService,
        ILogger<YoutubeController> logger)
    {
        _youtubeService = youtubeService;
        _whisperService = whisperService;
        _openAiService = openAiService;
        _fileService = fileService;
        _logger = logger;
    }

    [HttpPost("process")]
    public async Task<IActionResult> ProcessYoutubeVideo([FromBody] YoutubeRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(request.Url))
            {
                return BadRequest(new ProcessResponse
                {
                    Success = false,
                    Message = "YouTube URL is required"
                });
            }

            _logger.LogInformation($"Processing YouTube video: {request.Url}");

            // Extract audio from YouTube
            var audioPath = await _youtubeService.ExtractAudioAsync(request.Url);

            // Transcribe audio
            var transcript = await _whisperService.TranscribeAudioAsync(audioPath);

            // Generate notes
            var notes = await _openAiService.GenerateNotesAsync(transcript);

            // Save notes to JSON
            var notesPath = await SaveNotesAsync(notes);

            // Clean up audio file
            _fileService.DeleteFile(audioPath);

            return Ok(new ProcessResponse
            {
                Success = true,
                Message = "Notes generated successfully from YouTube video",
                Notes = notes
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error processing YouTube video: {ex.Message}");
            return StatusCode(500, new ProcessResponse
            {
                Success = false,
                Message = $"Error: {ex.Message}"
            });
        }
    }

    private async Task<string> SaveNotesAsync(ExtractedNotes notes)
    {
        try
        {
            var notesDir = Path.Combine(Directory.GetCurrentDirectory(), "data", "notes");
            if (!Directory.Exists(notesDir))
            {
                Directory.CreateDirectory(notesDir);
            }

            var filename = $"notes_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            var filePath = Path.Combine(notesDir, filename);

            var json = System.Text.Json.JsonSerializer.Serialize(notes, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            await System.IO.File.WriteAllTextAsync(filePath, json);

            _logger.LogInformation($"Notes saved to: {filePath}");
            return filePath;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error saving notes: {ex.Message}");
            throw;
        }
    }
}
