namespace VideoNoteExtractor.Api.Models;

public class ProcessRequest
{
    public string? FileUrl { get; set; } // File uploaded/converted to base64 or file path
    public string? YoutubeUrl { get; set; } // YouTube URL
}

public class YoutubeRequest
{
    public string Url { get; set; } = string.Empty;
}
