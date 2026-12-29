public class Media
{
    public Guid                 ID { get; } = Guid.NewGuid();
    public required string      Filename { get; init; }
    public required string      MediaType { get; init; }
    public long                 SizeBytes { get; init; }
    public AudioMetadata?       AudioMetadata { get; init; }
    public ImageMetadata?       ImageMetadata { get; init; }
    public VideoMetadata?       VideoMetadata { get; init; }
}