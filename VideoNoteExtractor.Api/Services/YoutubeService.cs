using System.Diagnostics;

namespace VideoNoteExtractor.Api.Services;

public interface IYoutubeService
{
    Task<string> ExtractAudioAsync(string youtubeUrl);
}

public class YoutubeService : IYoutubeService
{
    private readonly ILogger<YoutubeService> _logger;
    private readonly string _tempAudioPath = Path.Combine(Path.GetTempPath(), "video-note-extractor");

    public YoutubeService(ILogger<YoutubeService> logger)
    {
        _logger = logger;
        
        // Ensure temp directory exists
        if (!Directory.Exists(_tempAudioPath))
        {
            Directory.CreateDirectory(_tempAudioPath);
        }
    }

    public async Task<string> ExtractAudioAsync(string youtubeUrl)
    {
        try
        {
            _logger.LogInformation($"Starting YouTube audio extraction: {youtubeUrl}");

            // Generate unique output filename
            var timestamp = DateTime.Now.Ticks;
            var outputPath = Path.Combine(_tempAudioPath, $"audio_{timestamp}.m4a");

            // Use yt-dlp to download audio
            var processInfo = new ProcessStartInfo
            {
                FileName = "/opt/homebrew/bin/yt-dlp",
                Arguments = $@"-f bestaudio --extract-audio --audio-format m4a --audio-quality 128K -o ""{outputPath.Replace(".m4a", "")}.%(ext)s"" ""{youtubeUrl}""",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process { StartInfo = processInfo };
            process.Start();

            var output = await process.StandardOutput.ReadToEndAsync();
            var error = await process.StandardError.ReadToEndAsync();

            var exitCode = process.ExitCode;

            _logger.LogInformation($"yt-dlp exit code: {exitCode}");

            if (exitCode != 0)
            {
                _logger.LogError($"yt-dlp error: {error}");
                throw new Exception($"Failed to extract audio from YouTube: {error}");
            }

            // Find the actual output file (might be .m4a or other format)
            var actualFile = FindAudioFile(outputPath);
            
            if (!File.Exists(actualFile))
            {
                throw new FileNotFoundException($"Audio file not created: {actualFile}");
            }

            _logger.LogInformation($"YouTube audio extraction completed: {actualFile}");
            return actualFile;
        }
        catch (Exception ex)
        {
            _logger.LogError($"YouTube extraction error: {ex.Message}");
            throw;
        }
    }

    private string FindAudioFile(string basePath)
    {
        // Try common formats
        var formats = new[] { ".m4a", ".mp3", ".wav", ".aac" };
        var dir = Path.GetDirectoryName(basePath) ?? Path.GetTempPath();
        var filename = Path.GetFileNameWithoutExtension(basePath);

        foreach (var format in formats)
        {
            var fullPath = Path.Combine(dir, filename + format);
            if (File.Exists(fullPath))
            {
                return fullPath;
            }
        }

        // Fallback to original path
        return basePath;
    }
}
