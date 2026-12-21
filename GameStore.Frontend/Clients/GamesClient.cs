using GameStore.Frontend.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace GameStore.Frontend.Clients;

public class GamesClient(HttpClient httpClient)
{
    public async Task<GameSummary[]> GetGamesAsync()
        => await httpClient.GetFromJsonAsync<GameSummary[]>("games") ?? [];

    public async Task<int> AddGameAsync(GameDetails game)
    {
        var response = await httpClient.PostAsJsonAsync("games", game);
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<GameSummary>();
        return created!.Id;
    }

    public async Task UploadImageAsync(int gameId, IBrowserFile file)
    {
        using var content = new MultipartFormDataContent();
        var fileContent = new StreamContent(file.OpenReadStream(5_000_000));
        content.Add(fileContent, "file", file.Name);
        await httpClient.PostAsync($"games/{gameId}/image", content);
    }

    public async Task<GameDetails> GetGameAsync(int id)
        => await httpClient.GetFromJsonAsync<GameDetails>($"games/{id}")
            ?? throw new Exception("Could not find game!");

    public async Task UpdateGameAsync(GameDetails updatedGame)
        => await httpClient.PutAsJsonAsync($"games/{updatedGame.Id}", updatedGame);

    public async Task DeleteGameAsync(int id)
        => await httpClient.DeleteAsync($"games/{id}");
}