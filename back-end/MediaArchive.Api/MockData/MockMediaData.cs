using System.Collections.Immutable;
using MediaArchive.Api.Models;

namespace MediaArchive.Api.MockData;

public class MockMediaData
{
    public ImmutableArray<Media> MediaList { get; }

    public MockMediaData()
    {
        var imageMetadata = new ImageMetadata
        {
            Height = 400,
            Width = 500
        };

        var image = new Media
        {
            Filename = "landscape.jpg",
            MediaType = "image/jpeg",
            SizeBytes = 2048000,
            ImageMetadata = imageMetadata
        };

        var audioMetadata = new AudioMetadata
        {
            DurationSeconds = 225,
            Bitrate = 256000,
            SampleRate = 48000
        };

        var audio = new Media
        {
            Filename = "recording.mp3",
            MediaType = "audio/mpeg",
            SizeBytes = 5120000,
            AudioMetadata = audioMetadata
        };

        var videoMetadata = new VideoMetadata
        {
            Height = 1080,
            Width = 1920,
            DurationSeconds = 240,
            Framerate = 32
        };

        var video = new Media
        {
            Filename = "holiday.mp4",
            MediaType = "video/mp4",
            SizeBytes = 52428800,
            VideoMetadata = videoMetadata
        };

        MediaList = [image, audio, video];
    }
}
