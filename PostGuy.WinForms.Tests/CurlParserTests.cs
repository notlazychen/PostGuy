using PostGuy.WinForms.Services;
using Xunit;

namespace PostGuy.WinForms.Tests;

public class CurlParserTests
{
    // 1. Simple GET with URL
    [Fact]
    public void Parse_SimpleGet_ReturnsUrl()
    {
        var result = CurlParser.Parse("curl https://example.com");
        Assert.Equal("https://example.com", result.Url);
        Assert.Equal("GET", result.Method);
    }

    // 2. POST with -X flag
    [Fact]
    public void Parse_ExplicitPost_ReturnsPostMethod()
    {
        var result = CurlParser.Parse("curl -X POST https://example.com/api");
        Assert.Equal("POST", result.Method);
        Assert.Equal("https://example.com/api", result.Url);
    }

    // 3. PUT with --request flag
    [Fact]
    public void Parse_RequestFlagPut_ReturnsPutMethod()
    {
        var result = CurlParser.Parse("curl --request PUT https://example.com/api/1");
        Assert.Equal("PUT", result.Method);
        Assert.Equal("https://example.com/api/1", result.Url);
    }

    // 4. DELETE method
    [Fact]
    public void Parse_DeleteMethod_ReturnsDelete()
    {
        var result = CurlParser.Parse("curl -X DELETE https://example.com/api/1");
        Assert.Equal("DELETE", result.Method);
    }

    // 5. PATCH method
    [Fact]
    public void Parse_PatchMethod_ReturnsPatch()
    {
        var result = CurlParser.Parse("curl -X PATCH https://example.com/api/1");
        Assert.Equal("PATCH", result.Method);
    }

    // 6. Header with -H flag
    [Fact]
    public void Parse_SingleHeader_ReturnsHeader()
    {
        var result = CurlParser.Parse("curl -H \"Content-Type: application/json\" https://example.com");
        Assert.Equal("application/json", result.Headers["Content-Type"]);
    }

    // 7. Multiple headers
    [Fact]
    public void Parse_MultipleHeaders_ReturnsAllHeaders()
    {
        var result = CurlParser.Parse("curl -H \"Content-Type: application/json\" -H \"Authorization: Bearer token123\" https://example.com");
        Assert.Equal(2, result.Headers.Count);
        Assert.Equal("application/json", result.Headers["Content-Type"]);
        Assert.Equal("Bearer token123", result.Headers["Authorization"]);
    }

    // 8. Header with --header flag
    [Fact]
    public void Parse_HeaderLongFlag_ReturnsHeader()
    {
        var result = CurlParser.Parse("curl --header \"Accept: text/html\" https://example.com");
        Assert.Equal("text/html", result.Headers["Accept"]);
    }

    // 9. Data with -d flag (should auto-set POST)
    [Fact]
    public void Parse_DataFlag_SetsBodyAndAutoPost()
    {
        var result = CurlParser.Parse("curl -d '{\"key\":\"value\"}' https://example.com/api");
        Assert.Equal("{\"key\":\"value\"}", result.Body);
        Assert.Equal("POST", result.Method); // Auto-detected from data
    }

    // 10. Data with --data-raw flag
    [Fact]
    public void Parse_DataRaw_ReturnsBody()
    {
        var result = CurlParser.Parse("curl --data-raw 'hello world' https://example.com/api");
        Assert.Equal("hello world", result.Body);
    }

    // 11. Data with --data-binary flag
    [Fact]
    public void Parse_DataBinary_ReturnsBody()
    {
        var result = CurlParser.Parse("curl --data-binary 'binary data' https://example.com/api");
        Assert.Equal("binary data", result.Body);
    }

    // 12. Cookie with -b flag
    [Fact]
    public void Parse_CookieShortFlag_SetsCookieHeader()
    {
        var result = CurlParser.Parse("curl -b \"session=abc123\" https://example.com");
        Assert.Equal("session=abc123", result.Headers["Cookie"]);
    }

    // 13. Cookie with --cookie flag
    [Fact]
    public void Parse_CookieLongFlag_SetsCookieHeader()
    {
        var result = CurlParser.Parse("curl --cookie \"session=xyz\" https://example.com");
        Assert.Equal("session=xyz", result.Headers["Cookie"]);
    }

    // 14. Single-quoted data
    [Fact]
    public void Parse_SingleQuotedData_ReturnsBody()
    {
        var result = CurlParser.Parse("curl -d 'hello \"world\"' https://example.com");
        Assert.Equal("hello \"world\"", result.Body);
    }

    // 15. Double-quoted data with escape
    [Fact]
    public void Parse_DoubleQuotedDataEscaped_ReturnsUnescaped()
    {
        var result = CurlParser.Parse("curl -d \"hello \\\"world\\\"\" https://example.com");
        Assert.Equal("hello \"world\"", result.Body);
    }

    // 16. ANSI-C quoted data with escape sequences
    [Fact]
    public void Parse_AnsiCQuotedData_ProcessesEscapes()
    {
        var result = CurlParser.Parse("curl -d $'hello\\nworld' https://example.com");
        Assert.Equal("hello\nworld", result.Body);
    }

    // 17. ANSI-C quoting with tab
    [Fact]
    public void Parse_AnsiCQuotedTab_ProcessesTabEscape()
    {
        var result = CurlParser.Parse("curl -d $'col1\\tcol2' https://example.com");
        Assert.Equal("col1\tcol2", result.Body);
    }

    // 18. Backslash line continuation
    [Fact]
    public void Parse_LineContinuation_JoinsLines()
    {
        var input = "curl \\\n-H \"Content-Type: application/json\" \\\nhttps://example.com";
        var result = CurlParser.Parse(input);
        Assert.Equal("application/json", result.Headers["Content-Type"]);
        Assert.Equal("https://example.com", result.Url);
    }

    // 19. Backslash CRLF continuation
    [Fact]
    public void Parse_CRLFContinuation_JoinsLines()
    {
        var input = "curl \\\r\nhttps://example.com";
        var result = CurlParser.Parse(input);
        Assert.Equal("https://example.com", result.Url);
    }

    // 20. Complex real-world curl command
    [Fact]
    public void Parse_ComplexCommand_ParsesAllParts()
    {
        var input = "curl -X POST https://api.example.com/v1/users -H \"Content-Type: application/json\" -H \"Authorization: Bearer mytoken123\" -d '{\"name\":\"test\",\"email\":\"test@example.com\"}'";
        var result = CurlParser.Parse(input);
        Assert.Equal("POST", result.Method);
        Assert.Equal("https://api.example.com/v1/users", result.Url);
        Assert.Equal(2, result.Headers.Count);
        Assert.Equal("application/json", result.Headers["Content-Type"]);
        Assert.Equal("Bearer mytoken123", result.Headers["Authorization"]);
        Assert.Contains("test", result.Body);
    }

    // 21. No curl prefix (just flags)
    [Fact]
    public void Parse_WithoutCurlCommand_ParsesFlags()
    {
        var result = CurlParser.Parse("-X GET https://example.com");
        Assert.Equal("GET", result.Method);
        Assert.Equal("https://example.com", result.Url);
    }

    // 22. GET with data should become POST
    [Fact]
    public void Parse_GetWithData_AutoUpgradesToPost()
    {
        var result = CurlParser.Parse("curl -X GET -d 'some data' https://example.com");
        Assert.Equal("POST", result.Method);
    }

    // 23. URL is not consumed by flags
    [Fact]
    public void Parse_UrlNotConsumedByFlags_ReturnsCorrectUrl()
    {
        var result = CurlParser.Parse("curl -H \"Accept: */*\" https://api.example.com/test");
        Assert.Equal("https://api.example.com/test", result.Url);
    }

    // 24. Empty input
    [Fact]
    public void Parse_EmptyInput_ReturnsEmptyResult()
    {
        var result = CurlParser.Parse("");
        Assert.Equal("", result.Url);
        Assert.Equal("GET", result.Method);
    }

    // 25. Just curl command, no URL
    [Fact]
    public void Parse_JustCurl_NoUrl()
    {
        var result = CurlParser.Parse("curl");
        Assert.Equal("", result.Url);
    }

    // 26. Header parsing with colon in value
    [Fact]
    public void Parse_HeaderWithColonInValue_ParsesCorrectly()
    {
        var result = CurlParser.Parse("curl -H \"Authorization: Basic abc:def:ghi\" https://example.com");
        Assert.Equal("Basic abc:def:ghi", result.Headers["Authorization"]);
    }
}
