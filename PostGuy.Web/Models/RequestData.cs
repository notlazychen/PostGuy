namespace PostGuy.Web.Models;

public class RequestData
{
    public string Name { get; set; } = "";
    public string Method { get; set; } = "GET";
    public string Url { get; set; } = "";
    public List<HeaderEntry> Headers { get; set; } = [];
    public string Body { get; set; } = "";
    public string BodyContentType { get; set; } = "none";
    public List<FormDataEntry> FormData { get; set; } = [];
}

public class HeaderEntry
{
    public string Key { get; set; } = "";
    public string Value { get; set; } = "";
    public bool Enabled { get; set; } = true;
}

public class FormDataEntry
{
    public string Key { get; set; } = "";
    public string Value { get; set; } = "";
    public string Type { get; set; } = "text";
    public bool Enabled { get; set; } = true;
}

public class SendRequest
{
    public string Method { get; set; } = "GET";
    public string Url { get; set; } = "";
    public List<HeaderEntry> Headers { get; set; } = [];
    public string Body { get; set; } = "";
    public string BodyContentType { get; set; } = "none";
    public List<FormDataEntry> FormData { get; set; } = [];
}

public class SendResponse
{
    public int StatusCode { get; set; }
    public string Headers { get; set; } = "";
    public string Body { get; set; } = "";
    public long ElapsedMs { get; set; }
}

public class CollectionItem
{
    public string Name { get; set; } = "";
    public string Collection { get; set; } = "";
    public string? FilePath { get; set; }
}

public class SaveRequest
{
    public string Collection { get; set; } = "";
    public string Name { get; set; } = "";
    public RequestData Data { get; set; } = new();
}

public class CurlParseRequest
{
    public string Curl { get; set; } = "";
}
