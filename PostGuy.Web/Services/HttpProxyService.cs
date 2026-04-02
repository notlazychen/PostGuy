using System.Diagnostics;
using System.Text;
using PostGuy.Web.Models;

namespace PostGuy.Web.Services;

public static class HttpProxyService
{
    private static readonly HttpClient Client = new(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (_, _, _, _) => true,
        AllowAutoRedirect = true
    })
    { Timeout = TimeSpan.FromSeconds(100) };

    public static async Task<SendResponse> SendAsync(SendRequest req, CancellationToken ct = default)
    {
        var request = new HttpRequestMessage(new HttpMethod(req.Method), req.Url);
        var sw = Stopwatch.StartNew();

        switch (req.BodyContentType)
        {
            case "application/json":
                if (!string.IsNullOrEmpty(req.Body))
                    request.Content = new StringContent(req.Body, Encoding.UTF8, "application/json");
                break;
            case "application/x-www-form-urlencoded":
                {
                    var pairs = req.FormData?
                        .Where(e => e.Enabled && !string.IsNullOrEmpty(e.Key))
                        .Select(e => new KeyValuePair<string, string>(e.Key, e.Value))
                        .ToList() ?? [];
                    if (pairs.Count > 0)
                        request.Content = new FormUrlEncodedContent(pairs);
                    break;
                }
            case "multipart/form-data":
                {
                    var multipart = new MultipartFormDataContent();
                    if (req.FormData != null)
                        foreach (var entry in req.FormData.Where(e => e.Enabled && !string.IsNullOrEmpty(e.Key)))
                            multipart.Add(new StringContent(entry.Value), entry.Key);
                    if (multipart.Any())
                        request.Content = multipart;
                    break;
                }
            default:
                if (!string.IsNullOrEmpty(req.Body))
                    request.Content = new StringContent(req.Body, Encoding.UTF8);
                break;
        }

        foreach (var h in req.Headers.Where(h => h.Enabled && !string.IsNullOrEmpty(h.Key)))
        {
            if (h.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase)) continue;
            if (h.Key.StartsWith("Content-", StringComparison.OrdinalIgnoreCase))
            {
                if (request.Content != null)
                {
                    request.Content.Headers.Remove(h.Key);
                    request.Content.Headers.TryAddWithoutValidation(h.Key, h.Value);
                }
            }
            else
            {
                request.Headers.TryAddWithoutValidation(h.Key, h.Value);
            }
        }

        using var response = await Client.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        sw.Stop();

        var sb = new StringBuilder();
        FormatHeaders(response.Headers, sb);
        FormatHeaders(response.Content.Headers, sb);

        return new SendResponse
        {
            StatusCode = (int)response.StatusCode,
            Headers = sb.ToString(),
            Body = body,
            ElapsedMs = sw.ElapsedMilliseconds
        };
    }

    private static void FormatHeaders(System.Net.Http.Headers.HttpHeaders headers, StringBuilder sb)
    {
        foreach (var h in headers)
            foreach (var v in h.Value)
                sb.AppendLine($"{h.Key}: {v}");
    }
}
