using Microsoft.AspNetCore.Mvc.Testing;
using MediaArchive.Api.MockData;
using System.Net.Http.Json;
using MediaArchive.Api.Models;
using System.Collections.Immutable;
using System.Text.Json;
using System.Net;

namespace MediaArchive.Api.Tests;

public class MediaControllerTest : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly MockMediaData _mockMediaData;

    public MediaControllerTest(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _mockMediaData = new MockMediaData();
    }

    private async Task<JsonElement> GetMediaList(HttpClient client)
    {
        using var response = await client.GetAsync("/api/media");
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();
        var mediaList = JsonDocument.Parse(body).RootElement;
        Assert.Equal(JsonValueKind.Array, mediaList.ValueKind);

        return mediaList;
    }

    private Dictionary<Guid, string?> GetDataFromMediaList(JsonElement mediaList)
    {
        var mediaData = new Dictionary<Guid, string?>();
        // Console.Write("Media List\n" + mediaList);
        foreach (var media in mediaList.EnumerateArray())
        {
            Console.WriteLine("Media:\n" + media);
            Assert.True(media.TryGetProperty("id", out _));
            Assert.True(media.TryGetProperty("mediaType", out _));
            var id = media.GetProperty("id").GetGuid();
            var mediaType = media.GetProperty("mediaType").GetString();
            mediaData.Add(id, mediaType);
        }

        return mediaData;
    }

    private HttpClient CreateClient()
    {
        return _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            }
        );
    }

    [Fact]
    public async Task ValidateGetAll()
    {
        using var client = CreateClient();
        var mediaList = await GetMediaList(client);

        Assert.True(mediaList.EnumerateArray().Count() == _mockMediaData.MediaList.Length);

        // Assert all guids are unique
        var mediaData = GetDataFromMediaList(mediaList);
        
        Assert.True(mediaData.Keys.Count > 0);
        Assert.True(mediaData.Distinct().Count() == _mockMediaData.MediaList.Length);

        // Ensure a repeated call does not retrieve different information
        var newMediaList = await GetMediaList(client);
        var newMediaData = GetDataFromMediaList(newMediaList);

        Assert.False(mediaData.Except(newMediaData).Any());
    }


    [Fact]
    public async Task ValidateGetById()
    {
        using var client = CreateClient();
        var mediaList = await GetMediaList(client);
        var mediaData = GetDataFromMediaList(mediaList);

        Assert.True(mediaData.Keys.Count > 0);

        foreach (var (guid, mediaType) in mediaData)
        {
            var mediaResponse = await client.GetAsync("/api/media/" + guid);
            mediaResponse.EnsureSuccessStatusCode();
            var body = await mediaResponse.Content.ReadAsStringAsync();
            var media = JsonDocument.Parse(body).RootElement;
            
            Assert.Equal(JsonValueKind.Object, media.ValueKind);

            // Ensure a new request does not return differing data
            var newBody = await mediaResponse.Content.ReadAsStringAsync();
            var newMedia = JsonDocument.Parse(body).RootElement;

            Assert.True(JsonElement.DeepEquals(media, newMedia));

            Assert.True(media.TryGetProperty("id", out _));
            var bodyGuid = media.GetProperty("id").GetGuid();
            Assert.Equal(guid, bodyGuid);

            Assert.True(media.TryGetProperty("mediaType", out _));
            var bodyMediaType = media.GetProperty("mediaType").GetString();
            Assert.Equal(mediaType, bodyMediaType);

            if (bodyMediaType == "image/jpeg")
            {
                Assert.True(media.TryGetProperty("imageMetadata", out _));
            } else if (bodyMediaType == "audio/mpeg")
            {
                Assert.True(media.TryGetProperty("audioMetadata", out _));
            } else if (bodyMediaType == "video/mp4")
            {
                Assert.True(media.TryGetProperty("videoMetadata", out _));
            }
        }

        var response = await client.GetAsync("/api/media/" + Guid.NewGuid());
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
