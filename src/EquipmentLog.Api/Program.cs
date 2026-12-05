using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();

var app = builder.Build();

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
    lock (equipmentsLock)
    {
        item = new EquipmentItem(nextId++, request.Name.Trim(), false);
        equipments.Add(item);
    }

    await hubContext.Clients.All.SendAsync("EquipmentCreated", item);
    return Results.Created($"/api/equipments/{item.Id}", item);
});

app.MapHub<EquipmentHub>("/hubs/equipments");

app.Run();

sealed class EquipmentHub : Hub
{
}

record CreateEquipmentRequest(string? Name);
record EquipmentItem(int Id, string Name, bool IsCheckedOut);
record ApiError(string Message);
