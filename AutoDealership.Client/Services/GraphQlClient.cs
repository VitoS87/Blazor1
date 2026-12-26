using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AutoDealership.Client.Services;

public class GraphQlClient
{
    private readonly HttpClient _http;

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public GraphQlClient(HttpClient http) => _http = http;

    public async Task<TData> QueryAsync<TData>(string query, object? variables = null)
    {
        var payload = new { query, variables };

        using var response = await _http.PostAsJsonAsync("/graphql", payload);
        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<GraphQlResponse<TData>>(Json);

        if (result?.Errors?.Count > 0)
            throw new InvalidOperationException(result.Errors[0].Message ?? "GraphQL error");

        return result!.Data!;
    }
}

public class GraphQlResponse<TData>
{
    [JsonPropertyName("data")]
    public TData? Data { get; set; }

    [JsonPropertyName("errors")]
    public List<GraphQlError>? Errors { get; set; }
}

public class GraphQlError
{
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}