using System.Net.Http.Headers;
using System.Net.Http.Json;

Console.WriteLine("Remote Admin Agent — тестовый режим (без удалённого управления)");
Console.WriteLine($"Computer: {Environment.MachineName}");
Console.WriteLine($"OS: {System.Runtime.InteropServices.RuntimeInformation.OSDescription}");
Console.WriteLine($"UTC: {DateTimeOffset.UtcNow:O}");

var endpoint = Environment.GetEnvironmentVariable("REMOTE_ADMIN_HEARTBEAT_URL");
var token = Environment.GetEnvironmentVariable("REMOTE_ADMIN_AGENT_TOKEN");

if (string.IsNullOrWhiteSpace(endpoint))
{
    Console.WriteLine("Сервер ещё не настроен. Локальная проверка агента завершена.");
    return;
}
if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
{
    Console.Error.WriteLine("REMOTE_ADMIN_HEARTBEAT_URL должен быть HTTPS URL.");
    return;
}
if (string.IsNullOrWhiteSpace(token))
{
    Console.Error.WriteLine("Для отправки требуется REMOTE_ADMIN_AGENT_TOKEN.");
    return;
}

using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
using var cancel = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cancel.Cancel(); };
Console.WriteLine("Отправка heartbeat раз в 30 секунд. Ctrl+C — остановить.");
while (!cancel.IsCancellationRequested)
{
    try
    {
        using var response = await client.PostAsJsonAsync(uri, new {
            deviceName = Environment.MachineName,
            timestampUtc = DateTimeOffset.UtcNow
        }, cancel.Token);
        Console.WriteLine($"{DateTimeOffset.Now:T} HTTP {(int)response.StatusCode}");
    }
    catch (OperationCanceledException) when (cancel.IsCancellationRequested) { break; }
    catch (Exception ex) { Console.Error.WriteLine($"Heartbeat error: {ex.Message}"); }
    try { await Task.Delay(TimeSpan.FromSeconds(30), cancel.Token); }
    catch (OperationCanceledException) { break; }
}
