using MediaArchive.Api.MockData;
using MediaArchive.Api.Models;
using MediaArchive.Api.Services;

namespace MediaArchive.Api.Tests;

public class MediaServiceTest
{
    private readonly MediaService _mediaService;
    private readonly MockMediaData _mockMediaData;
    private Dictionary<Guid, string> _uniqueGuids;

    public MediaServiceTest()
    {
        _mockMediaData = new MockMediaData();
        _mediaService = new MediaService(_mockMediaData);
    }

    [Fact]
    public void ValidateGetAll() {
        // Validate the returned list is equivalent in length to what can be directly access in mock data
        var mediaList = _mediaService.GetAll();

        Assert.True(mediaList.Length == _mockMediaData.MediaList.Length);

        // Assert all guids are unique
        var guids = new Dictionary<Guid, string>();
        foreach (var media in mediaList)
        {
            guids.Add(media.Id, media.MediaType);
        }
        
        Assert.True(guids.Distinct().Count() == guids.Count);
        _uniqueGuids = guids;
    }

    [Fact]
    public void ValidateGetById()
    {
        foreach (var guid in _uniqueGuids)
        {
            var media = _mediaService.GetById(guid.Key);
            Assert.True(media != null);
            Assert.True(media.Id == guid.Key);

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
