namespace MediaArchive.Api.Models;

public class AudioMetadata
{
    public required int DurationSeconds { get; init; }
    public required int Bitrate { get; init; }
    public required int SampleRate { get; init; }
}
