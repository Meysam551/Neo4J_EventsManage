
using System.Net.Http.Json;
using System.Text.Json;

namespace AMP.Intrustructure;

public class OllamaClient
{
    private readonly HttpClient _httpClient;

    public OllamaClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("http://localhost:11434");
    }

    public async Task<string> GenerateAsync(string model, string prompt)
    {
        var requestBody = new
        {
            model,
            prompt,
            stream = false
        };

        using var response = await _httpClient.PostAsJsonAsync("/api/generate", requestBody);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        if (doc.RootElement.TryGetProperty("response", out var resp))
            return resp.GetString() ?? string.Empty;

        return json;
    }
}

