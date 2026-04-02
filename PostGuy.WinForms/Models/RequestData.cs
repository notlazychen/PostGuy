namespace PostGuy.WinForms.Models;

public class RequestData
{
    public string Name { get; set; } = "";
    public string Method { get; set; } = "GET";
    public string Url { get; set; } = "";
    public List<HeaderEntry> Headers { get; set; } = new();
    public string Body { get; set; } = "";
    public string BodyContentType { get; set; } = "none";
    public List<FormDataEntry> FormData { get; set; } = new();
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
    public string FilePath { get; set; } = "";
    public bool Enabled { get; set; } = true;
}
