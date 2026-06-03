namespace VideoNoteExtractor.Api.Models;

public class ProcessResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public ExtractedNotes? Notes { get; set; }
}

public class ExtractedNotes
{
    public string Summary { get; set; } = string.Empty;
    public List<string> KeyPoints { get; set; } = [];
    public List<Timestamp> Timestamps { get; set; } = [];
    public List<string> ActionItems { get; set; } = [];
    public string RawTranscript { get; set; } = string.Empty;
}

public class Timestamp
{
    public string Time { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}
