using System.Collections.Immutable;
using MediaArchive.Api.MockData;
using MediaArchive.Api.Models;

namespace MediaArchive.Api.Services;

public class MediaService
{
    public  MockMediaData MediaData { get; init; }

    public MediaService(MockMediaData mockMediaData)
    {
        MediaData = mockMediaData;
    }

    public Media? GetById(Guid id)
    {
        for (int i = 0; i < MediaData.MediaList.Length; i++)
        {
            var mediaId = MediaData.MediaList[i].Id;

            if (mediaId == id)
            {
                return MediaData.MediaList[i];
            }
        }

        return null;
    }
}