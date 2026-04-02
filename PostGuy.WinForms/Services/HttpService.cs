using System.Text;
using PostGuy.WinForms.Models;

namespace PostGuy.WinForms.Services;

public static class HttpService
{
    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(100) };

    public static async Task<(int StatusCode, string Headers, string Body)> SendAsync(
        string method, string url, Dictionary<string, string> headers, string? body,
        string bodyContentType, List<FormDataEntry>? formData,
        CancellationToken ct = default)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), url);

        // Set content based on bodyContentType
        switch (bodyContentType)
        {
            case "application/json":
                if (!string.IsNullOrEmpty(body))
                    request.Content = new StringContent(body, Encoding.UTF8, "application/json");
                break;

            case "application/x-www-form-urlencoded":
                {
                    var pairs = new List<KeyValuePair<string, string>>();
                    if (formData != null)
                    {
                        foreach (var entry in formData)
                        {
                            if (entry.Enabled && !string.IsNullOrEmpty(entry.Key))
                                pairs.Add(new KeyValuePair<string, string>(entry.Key, entry.Value));
                        }
                    }
                    if (pairs.Count > 0)
                        request.Content = new FormUrlEncodedContent(pairs);
                    break;
                }

            case "multipart/form-data":
                {
                    var multipart = new MultipartFormDataContent();
                    if (formData != null)
                    {
                        foreach (var entry in formData)
                        {
                            if (!entry.Enabled || string.IsNullOrEmpty(entry.Key)) continue;
                            if (entry.Type == "file" && !string.IsNullOrEmpty(entry.FilePath) && File.Exists(entry.FilePath))
                            {
                                var fileStream = File.OpenRead(entry.FilePath);
                                var streamContent = new StreamContent(fileStream);
                                var fileName = Path.GetFileName(entry.FilePath);
                                multipart.Add(streamContent, entry.Key, fileName);
                            }
                            else
                            {
                                multipart.Add(new StringContent(entry.Value), entry.Key);
                            }
                        }
                    }
                    request.Content = multipart;
                    break;
                }

            default: // "none" or fallback
                if (!string.IsNullOrEmpty(body))
                    request.Content = new StringContent(body, Encoding.UTF8);
                break;
        }

        foreach (var (key, value) in headers)
        {
            if (key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                continue; // Let the content object handle it

            if (key.StartsWith("Content-", StringComparison.OrdinalIgnoreCase))
            {
                if (request.Content != null)
                {
                    request.Content.Headers.Remove(key);
                    request.Content.Headers.TryAddWithoutValidation(key, value);
                }
            }
            else
            {
                request.Headers.TryAddWithoutValidation(key, value);
            }
        }

        using var response = await Client.SendAsync(request, ct);
        var responseBody = await response.Content.ReadAsStringAsync(ct);

        var sb = new StringBuilder();
        FormatHeaders(response.Headers, sb);
        FormatHeaders(response.Content.Headers, sb);

        return ((int)response.StatusCode, sb.ToString(), responseBody);
    }

    private static void FormatHeaders(System.Net.Http.Headers.HttpHeaders headers, StringBuilder sb)
    {
        foreach (var h in headers)
            foreach (var v in h.Value)
                sb.AppendLine($"{h.Key}: {v}");
    }
}
