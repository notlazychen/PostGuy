using PostGuy.Web.Models;
using PostGuy.Web.Services;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Environment.WebRootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
var app = builder.Build();

var dataDir = Path.Combine(app.Environment.ContentRootPath, "data");
Directory.CreateDirectory(dataDir);

var jsonOpts = new JsonSerializerOptions { WriteIndented = true };

// ── Serve static files from wwwroot ──
app.UseDefaultFiles();
app.UseStaticFiles();

// ══════════════════════════════════════
// API: Send HTTP request
// ══════════════════════════════════════
app.MapPost("/api/send", async (SendRequest req, CancellationToken ct) =>
{
    try
    {
        var result = await HttpProxyService.SendAsync(req, ct);
        return Results.Ok(result);
    }
    catch (OperationCanceledException)
    {
        return Results.Json(new { error = "请求超时" }, statusCode: 408);
    }
    catch (Exception ex)
    {
        return Results.Json(new { error = ex.Message }, statusCode: 500);
    }
});

// ══════════════════════════════════════
// API: Parse curl command
// ══════════════════════════════════════
app.MapPost("/api/curl", (CurlParseRequest req) =>
{
    try
    {
        var result = CurlParser.Parse(req.Curl);
        return Results.Ok(result);
    }
    catch (Exception ex)
    {
        return Results.Json(new { error = ex.Message }, statusCode: 400);
    }
});

// ══════════════════════════════════════
// API: Collections - List
// ══════════════════════════════════════
app.MapGet("/api/collections", () =>
{
    var collections = new List<CollectionItem>();

    foreach (var dir in Directory.GetDirectories(dataDir).OrderBy(d => d))
    {
        var collName = Path.GetFileName(dir);
        foreach (var file in Directory.GetFiles(dir, "*.json").OrderBy(f => f))
        {
            collections.Add(new CollectionItem
            {
                Collection = collName,
                Name = Path.GetFileNameWithoutExtension(file),
                FilePath = Path.Combine(collName, Path.GetFileName(file))
            });
        }
    }

    return Results.Ok(collections);
});

// ══════════════════════════════════════
// API: Collections - Load
// ══════════════════════════════════════
app.MapGet("/api/collections/{collection}/{name}", (string collection, string name) =>
{
    var filePath = Path.Combine(dataDir, collection, name + ".json");
    if (!File.Exists(filePath))
        return Results.NotFound(new { error = "文件不存在" });

    var json = File.ReadAllText(filePath);
    var data = JsonSerializer.Deserialize<RequestData>(json);
    return Results.Ok(data);
});

// ══════════════════════════════════════
// API: Collections - Save
// ══════════════════════════════════════
app.MapPost("/api/collections/save", (SaveRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Collection) || string.IsNullOrWhiteSpace(req.Name))
        return Results.Json(new { error = "集合和名称不能为空" }, statusCode: 400);

    var dir = Path.Combine(dataDir, req.Collection);
    Directory.CreateDirectory(dir);

    req.Data.Name = req.Name;
    var filePath = Path.Combine(dir, req.Name + ".json");
    var json = JsonSerializer.Serialize(req.Data, jsonOpts);
    File.WriteAllText(filePath, json);

    return Results.Ok(new { message = "保存成功", path = $"{req.Collection}/{req.Name}" });
});

// ══════════════════════════════════════
// API: Collections - Delete
// ══════════════════════════════════════
app.MapDelete("/api/collections/{collection}/{name}", (string collection, string name) =>
{
    var filePath = Path.Combine(dataDir, collection, name + ".json");
    if (!File.Exists(filePath))
        return Results.NotFound(new { error = "文件不存在" });
    File.Delete(filePath);
    return Results.Ok(new { message = "已删除" });
});

// ══════════════════════════════════════
// API: Collections - Create folder
// ══════════════════════════════════════
app.MapPost("/api/collections/folder", (SaveRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Name))
        return Results.Json(new { error = "名称不能为空" }, statusCode: 400);
    var dir = Path.Combine(dataDir, req.Name);
    Directory.CreateDirectory(dir);
    return Results.Ok(new { message = "已创建文件夹" });
});

// ══════════════════════════════════════
// API: Collections - Rename
// ══════════════════════════════════════
app.MapPut("/api/collections/rename", (string collection, string oldName, string newName) =>
{
    var oldPath = Path.Combine(dataDir, collection, oldName + ".json");
    var newPath = Path.Combine(dataDir, collection, newName + ".json");
    if (!File.Exists(oldPath))
        return Results.NotFound(new { error = "文件不存在" });
    File.Move(oldPath, newPath, overwrite: false);

    // Update the Name field inside the JSON
    var json = File.ReadAllText(newPath);
    var data = JsonSerializer.Deserialize<RequestData>(json);
    if (data != null)
    {
        data.Name = newName;
        File.WriteAllText(newPath, JsonSerializer.Serialize(data, jsonOpts));
    }

    return Results.Ok(new { message = "已重命名" });
});

// ══════════════════════════════════════
// API: Collections - Delete folder
// ══════════════════════════════════════
app.MapDelete("/api/collections/folder/{collection}", (string collection) =>
{
    var dir = Path.Combine(dataDir, collection);
    if (Directory.Exists(dir))
        Directory.Delete(dir, true);
    return Results.Ok(new { message = "已删除文件夹" });
});

app.Run();
