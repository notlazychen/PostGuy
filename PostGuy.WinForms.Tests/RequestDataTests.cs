using System.Text.Json;
using PostGuy.WinForms.Models;
using Xunit;

namespace PostGuy.WinForms.Tests;

public class RequestDataTests
{
    // 1. Round-trip serialization
    [Fact]
    public void RoundTrip_SerializeDeserialize_PreservesData()
    {
        var original = new RequestData
        {
            Name = "Test Request",
            Method = "POST",
            Url = "https://api.example.com/test",
            Headers =
            [
                new HeaderEntry { Key = "Content-Type", Value = "application/json", Enabled = true },
                new HeaderEntry { Key = "Authorization", Value = "Bearer token", Enabled = false }
            ],
            Body = "{\"key\":\"value\"}",
            BodyContentType = "application/json",
            FormData =
            [
                new FormDataEntry { Key = "file1", Value = "", Type = "file", FilePath = "/path/to/file", Enabled = true }
            ]
        };

        var json = JsonSerializer.Serialize(original);
        var deserialized = JsonSerializer.Deserialize<RequestData>(json);

        Assert.NotNull(deserialized);
        Assert.Equal(original.Name, deserialized.Name);
        Assert.Equal(original.Method, deserialized.Method);
        Assert.Equal(original.Url, deserialized.Url);
        Assert.Equal(original.Body, deserialized.Body);
        Assert.Equal(original.BodyContentType, deserialized.BodyContentType);
        Assert.Equal(2, deserialized.Headers.Count);
        Assert.Equal("Content-Type", deserialized.Headers[0].Key);
        Assert.True(deserialized.Headers[0].Enabled);
        Assert.False(deserialized.Headers[1].Enabled);
        Assert.Single(deserialized.FormData);
        Assert.Equal("file", deserialized.FormData[0].Type);
        Assert.Equal("/path/to/file", deserialized.FormData[0].FilePath);
    }

    // 2. Default values
    [Fact]
    public void DefaultValues_AreCorrect()
    {
        var data = new RequestData();
        Assert.Equal("", data.Name);
        Assert.Equal("GET", data.Method);
        Assert.Equal("", data.Url);
        Assert.Empty(data.Headers);
        Assert.Equal("", data.Body);
        Assert.Equal("none", data.BodyContentType);
        Assert.Empty(data.FormData);
    }

    // 3. Large body serialization
    [Fact]
    public void LargeBody_SerializeDeserialize_PreservesData()
    {
        var largeBody = new string('A', 10_000_000); // 10MB
        var original = new RequestData
        {
            Name = "Large",
            Method = "POST",
            Url = "https://example.com",
            Body = largeBody
        };

        var json = JsonSerializer.Serialize(original);
        var deserialized = JsonSerializer.Deserialize<RequestData>(json);

        Assert.NotNull(deserialized);
        Assert.Equal(largeBody, deserialized.Body);
    }

    // 4. HeaderEntry default enabled
    [Fact]
    public void HeaderEntry_DefaultEnabled_IsTrue()
    {
        var entry = new HeaderEntry();
        Assert.True(entry.Enabled);
    }

    // 5. FormDataEntry defaults
    [Fact]
    public void FormDataEntry_Defaults_AreCorrect()
    {
        var entry = new FormDataEntry();
        Assert.Equal("text", entry.Type);
        Assert.Equal("", entry.FilePath);
        Assert.True(entry.Enabled);
    }

    // 6. JSON output is indented when requested
    [Fact]
    public void Serialize_WithIndentedOption_ProducesFormattedJson()
    {
        var data = new RequestData { Name = "Test", Method = "GET", Url = "https://example.com" };
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        Assert.Contains("\n", json);
        Assert.Contains("  ", json);
    }
}
