namespace MediaArchive.Api.Models;

public class Media
{
    public Guid Id { get; } = Guid.NewGuid();
    public required string Filename { get; init; }
    public required string MediaType { get; init; }
    public required long SizeBytes { get; init; }
    public AudioMetadata? AudioMetadata { get; init; }
    public ImageMetadata? ImageMetadata { get; init; }
    public VideoMetadata? VideoMetadata { get; init; }
}
