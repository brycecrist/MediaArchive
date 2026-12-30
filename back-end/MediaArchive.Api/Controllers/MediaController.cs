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
    public ImmutableArray<Media> GetAll()
    {
        return MediaData.MediaList;
    }

    [HttpGet("{id}")]
    public ActionResult<Media> GetById(Guid id)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        for (int i = 0; i < MediaData.MediaList.Length; i++)
        {
            var mediaId = MediaData.MediaList[i].Id;
            if (mediaId == id)
            {
                return Ok(MediaData.MediaList[i]);
            }
        }

        return NotFound();
    }
}
