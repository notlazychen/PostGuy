using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using PostGuy.Wpf.Models;

namespace PostGuy.Wpf.Services;

public static class HttpService
{
    private static readonly HttpClient Client = new(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (_, _, _, _) => true,
        AllowAutoRedirect = true
    }) { Timeout = TimeSpan.FromSeconds(100) };

    public static async Task<(int StatusCode, string Headers, string Body, long ElapsedMs)> SendAsync(
        string method, string url, Dictionary<string, string> headers, string? body,
        string bodyContentType, List<FormDataEntry>? formData, CancellationToken ct = default)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), url);
        var sw = Stopwatch.StartNew();

        switch (bodyContentType)
        {
            case "application/json":
                if (!string.IsNullOrEmpty(body)) request.Content = new StringContent(body, Encoding.UTF8, "application/json");
                break;
            case "application/x-www-form-urlencoded":
                var pairs = formData?.Where(e => e.Enabled && !string.IsNullOrEmpty(e.Key)).Select(e => new KeyValuePair<string, string>(e.Key, e.Value)).ToList() ?? [];
                if (pairs.Count > 0) request.Content = new FormUrlEncodedContent(pairs);
                break;
            case "multipart/form-data":
                var mp = new MultipartFormDataContent();
                if (formData != null) foreach (var e in formData.Where(e => e.Enabled && !string.IsNullOrEmpty(e.Key))) mp.Add(new StringContent(e.Value), e.Key);
                if (mp.Any()) request.Content = mp;
                break;
            default:
                if (!string.IsNullOrEmpty(body)) request.Content = new StringContent(body, Encoding.UTF8);
                break;
        }

        foreach (var (key, value) in headers)
        {
            if (key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase)) continue;
            if (key.StartsWith("Content-", StringComparison.OrdinalIgnoreCase))
            {
                if (request.Content != null) { request.Content.Headers.Remove(key); request.Content.Headers.TryAddWithoutValidation(key, value); }
            }
            else request.Headers.TryAddWithoutValidation(key, value);
        }

        using var response = await Client.SendAsync(request, ct);
        var responseBody = await response.Content.ReadAsStringAsync(ct);
        sw.Stop();
        var sb = new StringBuilder();
        foreach (var h in response.Headers) foreach (var v in h.Value) sb.AppendLine($"{h.Key}: {v}");
        foreach (var h in response.Content.Headers) foreach (var v in h.Value) sb.AppendLine($"{h.Key}: {v}");
        return ((int)response.StatusCode, sb.ToString(), responseBody, sw.ElapsedMilliseconds);
    }

    public static string FormatJson(string json)
    { try { return JsonSerializer.Serialize(JsonDocument.Parse(json), new JsonSerializerOptions { WriteIndented = true }); } catch { return json; } }
}
