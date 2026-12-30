using System.Collections.Immutable;
using MediaArchive.Api.MockData;
using MediaArchive.Api.Models;

using Microsoft.AspNetCore.Mvc;
using MediaArchive.Api.Services;

namespace MediaArchive.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MediaController: ControllerBase
{
    
    private MediaService MediaService { get; init; }

    public MediaController(MediaService mediaService)
    {
        MediaService = mediaService;
    }


    [HttpGet]
    public ImmutableArray<Media> GetAll()
    {
        return MediaService.MediaData.MediaList;
    }

    [HttpGet("{id}")]
    public ActionResult<Media> GetById(Guid id)
    {
        if (id == Guid.Empty)
        {
            return BadRequest();
        }

        var media = MediaService.GetById(id);

        if (media != null)
        {
            return media;
        }

        return NotFound();
    }
}
