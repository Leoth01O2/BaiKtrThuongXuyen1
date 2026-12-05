using System.Text;
using Microsoft.AspNetCore.SignalR.Client;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

var apiBaseUrl = args.Length > 0 ? args[0].TrimEnd('/') : "http://localhost:5000";

await using var connection = new HubConnectionBuilder()
    .WithUrl($"{apiBaseUrl}/hubs/equipments")
    .WithAutomaticReconnect()
    .Build();

connection.On<EquipmentItem>("EquipmentCreated", item =>
{
    Console.WriteLine($"[NEW] {item.Id} - {item.Name}");
});

await connection.StartAsync();
Console.WriteLine("Da ket noi SignalR. Nhan Enter de thoat...");
Console.ReadLine();

record EquipmentItem(int Id, string Name, bool IsCheckedOut);
