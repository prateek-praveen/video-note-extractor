namespace VideoNoteExtractor.Api.Services;

public interface IFileService
{
    Task<string> SaveUploadedFileAsync(IFormFile file);
    void DeleteFile(string filePath);
}

public class FileService : IFileService
{
    private readonly ILogger<FileService> _logger;
    private readonly string _uploadPath = Path.Combine(Path.GetTempPath(), "video-note-extractor", "uploads");

    public FileService(ILogger<FileService> logger)
    {
        _logger = logger;
        
        // Ensure upload directory exists
        if (!Directory.Exists(_uploadPath))
        {
            Directory.CreateDirectory(_uploadPath);
        }
    }

    public async Task<string> SaveUploadedFileAsync(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File is empty");
            }

            _logger.LogInformation($"Saving uploaded file: {file.FileName}");

            // Generate unique filename
            var filename = $"{DateTime.Now.Ticks}_{file.FileName}";
            var filePath = Path.Combine(_uploadPath, filename);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            _logger.LogInformation($"File saved successfully: {filePath}");
            return filePath;
        }
        catch (Exception ex)
        {
            _logger.LogError($"File save error: {ex.Message}");
            throw;
        }
    }

    public void DeleteFile(string filePath)
    {
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                _logger.LogInformation($"File deleted: {filePath}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"File deletion error: {ex.Message}");
        }
    }
}
