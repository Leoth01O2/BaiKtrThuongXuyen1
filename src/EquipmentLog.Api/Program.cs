var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var equipments = new List<EquipmentItem>();
var equipmentsLock = new object();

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

app.Run();

record EquipmentItem(int Id, string Name, bool IsCheckedOut);
record ApiError(string Message);
