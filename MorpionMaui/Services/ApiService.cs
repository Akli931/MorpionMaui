using System.Net.Http.Json;

namespace MorpionMaui.Services;

public class ApiService
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("http://localhost:5046/")
    };

    // POST /api/games → créer une partie
    public async Task<Guid?> CreateGameAsync()
    {
        var response = await _http.PostAsync("api/games", null);
        if (!response.IsSuccessStatusCode) return null;

        var result = await response.Content.ReadFromJsonAsync<CreateGameResult>();
        return result?.GameId;
    }

    // POST /api/games/{id}/move → jouer un coup (position 0-8)
    public async Task<GameStateResult?> PlayMoveAsync(Guid gameId, int position)
    {
        var response = await _http.PostAsJsonAsync($"api/games/{gameId}/move", new { position });
        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadFromJsonAsync<GameStateResult>();
    }
}

// DTOs pour désérialiser les réponses de l'API
public record CreateGameResult(Guid GameId, string Message);

public record GameStateResult(
    Guid GameId,
    string?[] Board,
    string CurrentPlayer,
    string Status,
    string? Winner
);