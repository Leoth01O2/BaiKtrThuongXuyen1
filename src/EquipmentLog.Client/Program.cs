using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.SignalR.Client;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

var apiBaseUrl = args.Length > 0 ? args[0].TrimEnd('/') : "http://localhost:5000";

using var http = new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
};

await using var connection = new HubConnectionBuilder()
    .WithUrl($"{apiBaseUrl}/hubs/equipments")
    .WithAutomaticReconnect()
    .Build();

// Dang ky nhan su kien truoc khi mo ket noi
connection.On<EquipmentItem>("EquipmentCreated", item =>
{
    Console.WriteLine($"[NEW] {item.Id} - {item.Name}");
});

connection.On<EquipmentDeletedMessage>("EquipmentDeleted", message =>
{
    Console.WriteLine($"[DELETED] {message.Id}");
});

await connection.StartAsync();
Console.WriteLine("Da ket noi SignalR. Nhap ten thiet bi (go 'exit' de thoat):");

// Giu chuong trinh chay va cho nhap ten tu ban phim
while (true)
{
    var name = Console.ReadLine();
    if (name is null || name.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    var response = await http.PostAsJsonAsync("/api/equipments", new CreateEquipmentRequest(name));
    if (response.IsSuccessStatusCode)
    {
        var created = await response.Content.ReadFromJsonAsync<EquipmentItem>();
        Console.WriteLine($"Tao thanh cong ({(int)response.StatusCode}): {created?.Id} - {created?.Name}");
    }
    else
    {
        var error = await response.Content.ReadFromJsonAsync<ApiError>();
        Console.WriteLine($"Loi ({(int)response.StatusCode}): {error?.Message}");
    }
}

record CreateEquipmentRequest(string? Name);
record EquipmentItem(int Id, string Name, bool IsCheckedOut);
record EquipmentDeletedMessage(int Id);
record ApiError(string? Message);
