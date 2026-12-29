using System.Collections.Immutable;
using MediaArchive.Api.MockData;
using MediaArchive.Api.Models;

using Microsoft.AspNetCore.Mvc;

namespace MediaArchive.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MediaController: ControllerBase
{
    
    static MockMediaData MediaData { get; } = new MockMediaData();

    [HttpGet]
    public ImmutableArray<Media> Get()
    {
        return MediaData.MediaList;
    }
}
