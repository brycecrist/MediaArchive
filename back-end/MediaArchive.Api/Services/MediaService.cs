using System.Collections.Immutable;
using MediaArchive.Api.MockData;
using MediaArchive.Api.Models;

namespace MediaArchive.Api.Services;

public class MediaService
{
    private MockMediaData _mediaData { get; init; }

    public MediaService(MockMediaData mockMediaData)
    {
        _mediaData = mockMediaData;
    }

    public ImmutableArray<Media> GetAll()
    {
        return _mediaData.MediaList;
    }

    public Media? GetById(Guid id)
    {
        for (int i = 0; i < _mediaData.MediaList.Length; i++)
        {
            var mediaId = _mediaData.MediaList[i].Id;

            if (mediaId == id)
            {
                return _mediaData.MediaList[i];
            }
        }

        return null;
    }
}
