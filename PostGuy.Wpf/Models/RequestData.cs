namespace PostGuy.Wpf.Models;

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
