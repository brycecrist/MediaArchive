using Microsoft.AspNetCore.Mvc;

namespace MediaArchive.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MediaController: ControllerBase
{
    
    static MockMediaData MediaData { get; } = new MockMediaData();

    [HttpGet(Name = "Media Retrieval")]
    public List<Media> Get()
    {
        return MediaData.MediaList;
    }
}
