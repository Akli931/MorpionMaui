using System.Net.Http.Json;

namespace MorpionMaui.Services;

public class ApiService
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("http://localhost:5046/")
    };

    private string? _token = null;

    // POST /register
    public async Task<bool> RegisterAsync(string email, string password)
    {
        var response = await _http.PostAsJsonAsync("register", new { email, password });
        return response.IsSuccessStatusCode;
    }

    // POST /login
    public async Task<bool> LoginAsync(string email, string password)
    {
        var response = await _http.PostAsJsonAsync("login", new { email, password });
        if (!response.IsSuccessStatusCode) return false;

        var result = await response.Content.ReadFromJsonAsync<LoginResult>();
        _token = result?.AccessToken;
        return _token != null;
    }

    // POST /api/games
    public async Task<Guid?> CreateGameAsync()
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "api/games");
        request.Headers.Authorization = new("Bearer", _token);

        var response = await _http.SendAsync(request);
        if (!response.IsSuccessStatusCode) return null;

        var result = await response.Content.ReadFromJsonAsync<CreateGameResult>();
        return result?.GameId;
    }

    // POST /api/games/{id}/move
    public async Task<GameStateResult?> PlayMoveAsync(Guid gameId, int position)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"api/games/{gameId}/move");
        request.Headers.Authorization = new("Bearer", _token);
        request.Content = JsonContent.Create(new { position });

        var response = await _http.SendAsync(request);
        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadFromJsonAsync<GameStateResult>();
    }
}

public record LoginResult(string AccessToken, string RefreshToken);
public record CreateGameResult(Guid GameId, string Message);
public record GameStateResult(
    Guid GameId,
    string?[] Board,
    string CurrentPlayer,
    string Status,
    string? Winner
);