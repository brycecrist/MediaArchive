class MockMediaData
{
    public List<Media>          MediaList { get; }

    public MockMediaData()
    {
        var imageMetadata = new ImageMetadata
        {
            Height = 400,
            Width = 500
        };

        var image = new Media
        {
            Filename = "landscape.png",
            MediaType = "image/jpeg",
            SizeBytes = 2048000,
            ImageMetadata = imageMetadata
        };

        var audioMetadata = new AudioMetadata
        {
            Duration = "3:45",
            Bitrate = "256 kbit/s",
            SampleRate = "48 kHz"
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
            Duration = "4:00",
            Framerate = 32
        };

        var video = new Media
        {
            Filename = "holiday.mp4",
            MediaType = "video/mp4",
            SizeBytes = 52428800,
            VideoMetadata = videoMetadata
        };

        MediaList = new List<Media>
        {
            image,
            audio,
            video
        };
    }
} 