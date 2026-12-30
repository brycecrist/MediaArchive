namespace MediaArchive.Api.Models;

public class VideoMetadata
{
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required int DurationSeconds { get; init; }
    public required double Framerate { get; init; }
}
