using System.Collections.Immutable;
using MediaArchive.Api.MockData;
using MediaArchive.Api.Models;
using MediaArchive.Api.Services;

namespace MediaArchive.Api.Tests;

public class MediaServiceTest
{
    private readonly MediaService _mediaService;
    private readonly MockMediaData _mockMediaData;

    public MediaServiceTest()
    {
        _mockMediaData = new MockMediaData();
        _mediaService = new MediaService(_mockMediaData);
    }

    private Dictionary<Guid, string> GetDataFromMediaList(ImmutableArray<Media> mediaList)
    {
        var mediaData = new Dictionary<Guid, string>();
        foreach (var media in mediaList)
        {
            mediaData.Add(media.Id, media.MediaType);
        }

        return mediaData;
    }

    [Fact]
    public void ValidateGetAll() {
        // Validate the returned list is equivalent in length to what can be directly access in mock data
        var mediaList = _mediaService.GetAll();

        Assert.True(mediaList.Length == _mockMediaData.MediaList.Length);

        // Assert all guids are unique
        var mediaData = GetDataFromMediaList(mediaList);
        Assert.True(mediaData.Keys.Count > 0);
        Assert.True(mediaData.Distinct().Count() == _mockMediaData.MediaList.Length);
    }

    [Fact]
    public void ValidateGetById()
    {
        var mediaList = _mediaService.GetAll();
        var mediaData = GetDataFromMediaList(mediaList);

        Assert.True(mediaData.Keys.Count > 0);

        foreach (var (guid, mediaType) in mediaData)
        {
            var media = _mediaService.GetById(guid);
            Assert.True(media != null);
            Assert.True(media.Id == guid);
            Assert.True(media.MediaType == mediaType);

            if (media.MediaType == "image/jpeg")
            {
                Assert.True(media.ImageMetadata != null);
            } else if (media.MediaType == "audio/mpeg")
            {
                Assert.True(media.AudioMetadata != null);
            } else if (media.MediaType == "video/mp4")
            {
                Assert.True(media.VideoMetadata != null);
            }
        }

        Assert.True(_mediaService.GetById(Guid.NewGuid()) == null);
    }
}
