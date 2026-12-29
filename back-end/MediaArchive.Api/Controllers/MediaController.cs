using Microsoft.AspNetCore.Mvc;

namespace MediaArchive.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class MediaController: ControllerBase
{
    
    static MockMediaData MediaData { get; } = new MockMediaData();

    [HttpGet(Name = "media")]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }
}
