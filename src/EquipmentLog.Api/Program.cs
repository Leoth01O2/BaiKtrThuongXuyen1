using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();

var app = builder.Build();

// Khoa danh sach trong RAM khi nhieu luong truy cap
var equipments = new List<EquipmentItem>();
var equipmentsLock = new object();
var nextId = 1;

app.MapGet("/api/equipments", () =>
{
    lock (equipmentsLock)
    {
        return Results.Ok(equipments.ToList());
    }
});

app.MapGet("/api/equipments/{id:int}", (int id) =>
{
    lock (equipmentsLock)
    {
        var item = equipments.FirstOrDefault(x => x.Id == id);
        return item is null
            ? Results.NotFound(new ApiError("Khong tim thay thiet bi."))
            : Results.Ok(item);
    }
});

app.MapPost("/api/equipments", async (CreateEquipmentRequest? request, IHubContext<EquipmentHub> hubContext) =>
{
    if (request is null || string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest(new ApiError("Ten thiet bi khong duoc de trong."));
    }

    EquipmentItem item;
    // Dong bo khi tang id va them vao danh sach
    lock (equipmentsLock)
    {
        item = new EquipmentItem(nextId++, request.Name.Trim(), false);
        equipments.Add(item);
    }

    // Gui thong bao ngoai lock de tranh giu khoa khi cho mang
    await hubContext.Clients.All.SendAsync("EquipmentCreated", item);
    return Results.Created($"/api/equipments/{item.Id}", item);
});

app.MapDelete("/api/equipments/{id:int}", async (int id, IHubContext<EquipmentHub> hubContext) =>
{
    bool deleted;
    lock (equipmentsLock)
    {
        var index = equipments.FindIndex(x => x.Id == id);
        if (index >= 0)
        {
            equipments.RemoveAt(index);
            deleted = true;
        }
        else
        {
            deleted = false;
        }
    }

    if (!deleted)
    {
        return Results.NotFound(new ApiError("Khong tim thay thiet bi."));
    }

    await hubContext.Clients.All.SendAsync("EquipmentDeleted", new EquipmentDeletedMessage(id));
    return Results.NoContent();
});

// Anh xa hub cho client ket noi
app.MapHub<EquipmentHub>("/hubs/equipments");

app.Run();

sealed class EquipmentHub : Hub
{
}

record CreateEquipmentRequest(string? Name);
record EquipmentItem(int Id, string Name, bool IsCheckedOut);
record EquipmentDeletedMessage(int Id);
record ApiError(string Message);
