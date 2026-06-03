using Microsoft.AspNetCore.Mvc;
using VideoNoteExtractor.Api.Models;
using VideoNoteExtractor.Api.Services;

namespace VideoNoteExtractor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProcessController : ControllerBase
{
    private readonly IFileService _fileService;
    private readonly IWhisperService _whisperService;
    private readonly IOpenAiService _openAiService;
    private readonly ILogger<ProcessController> _logger;

    public ProcessController(
        IFileService fileService,
        IWhisperService whisperService,
        IOpenAiService openAiService,
        ILogger<ProcessController> logger)
    {
        _fileService = fileService;
        _whisperService = whisperService;
        _openAiService = openAiService;
        _logger = logger;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadAndProcess([FromForm] IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new ProcessResponse 
                { 
                    Success = false, 
                    Message = "No file provided" 
                });
            }

            _logger.LogInformation($"Processing file: {file.FileName}");

            // Save file
            var filePath = await _fileService.SaveUploadedFileAsync(file);

            // Transcribe audio
            var transcript = await _whisperService.TranscribeAudioAsync(filePath);

            // Generate notes
            var notes = await _openAiService.GenerateNotesAsync(transcript);

            // Save notes to JSON
            var notesPath = await SaveNotesAsync(notes);

            // Clean up uploaded file
            _fileService.DeleteFile(filePath);

            return Ok(new ProcessResponse
            {
                Success = true,
                Message = "Notes generated successfully",
                Notes = notes
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error processing file: {ex.Message}");
            return StatusCode(500, new ProcessResponse
            {
                Success = false,
                Message = $"Error: {ex.Message}"
            });
        }
    }

    [HttpPost("process-text")]
    public async Task<IActionResult> ProcessTranscript([FromBody] ProcessRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(request.FileUrl))
            {
                return BadRequest(new ProcessResponse
                {
                    Success = false,
                    Message = "Transcript text is required"
                });
            }

            _logger.LogInformation("Processing transcript text");

            // Generate notes from transcript
            var notes = await _openAiService.GenerateNotesAsync(request.FileUrl);

            // Save notes to JSON
            var notesPath = await SaveNotesAsync(notes);

            return Ok(new ProcessResponse
            {
                Success = true,
                Message = "Notes generated successfully",
                Notes = notes
            });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error processing transcript: {ex.Message}");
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
