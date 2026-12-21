using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<GameStoreContext>(options =>
    options.UseSqlite("Data Source=GameStore.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<GameStoreContext>().Database.EnsureCreated();
}

app.MapGet("/genres", async (GameStoreContext db) =>
    await db.Genres.AsNoTracking().Select(g => new GenreDto(g.Id, g.Name)).ToListAsync());

app.MapGet("/games", async (GameStoreContext db) =>
    await db.Games.AsNoTracking()
        .Select(g => new GameSummaryDto(g.Id, g.Name, g.Genre!.Name, g.Price, g.ReleaseDate))
        .ToListAsync());

app.MapGet("/games/{id}", async (int id, GameStoreContext db) =>
{
    Game? game = await db.Games.FindAsync(id);

    return game is null
        ? Results.NotFound()
        : Results.Ok(new GameDetailsDto(game.Id, game.Name, game.GenreId, game.Price, game.ReleaseDate, game.Description));
});

app.MapPost("/games", async (CreateGameDto newGame, GameStoreContext db) =>
{
    Game game = new()
    {
        Name = newGame.Name,
        GenreId = newGame.GenreId,
        Price = newGame.Price,
        ReleaseDate = newGame.ReleaseDate,
        Description = newGame.Description ?? ""
    };

    db.Games.Add(game);
    await db.SaveChangesAsync();

    string genreName = (await db.Genres.FindAsync(game.GenreId))?.Name ?? "";

    return Results.Created($"/games/{game.Id}",
        new GameSummaryDto(game.Id, game.Name, genreName, game.Price, game.ReleaseDate));
});

app.MapPut("/games/{id}", async (int id, UpdateGameDto updated, GameStoreContext db) =>
{
    Game? game = await db.Games.FindAsync(id);

    if (game is null)
    {
        return Results.NotFound();
    }

    game.Name = updated.Name;
    game.GenreId = updated.GenreId;
    game.Price = updated.Price;
    game.ReleaseDate = updated.ReleaseDate;
    game.Description = updated.Description ?? "";

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/games/{id}", async (int id, GameStoreContext db) =>
{
    await db.Games.Where(game => game.Id == id).ExecuteDeleteAsync();

    return Results.NoContent();
});

app.Run();

public class Genre
{
    public int Id { get; set; }
    public required string Name { get; set; }
}

public class Game
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
    public decimal Price { get; set; }
    public DateOnly ReleaseDate { get; set; }
    public string Description { get; set; } = "";
}

public class GameStoreContext(DbContextOptions<GameStoreContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Fighting" },
            new Genre { Id = 2, Name = "Roleplaying" },
            new Genre { Id = 3, Name = "Sports" },
            new Genre { Id = 4, Name = "Roguelike" });

        modelBuilder.Entity<Game>().HasData(
            new Game { Id = 1, Name = "Street Fighter II", GenreId = 1, Price = 19.99M, ReleaseDate = new DateOnly(1992, 7, 15), Description = "Der Klassiker unter den Beat-'em-ups." },
            new Game { Id = 2, Name = "Final Fantasy XIV", GenreId = 2, Price = 59.99M, ReleaseDate = new DateOnly(2010, 9, 30), Description = "Ein riesiges Online-Rollenspiel in der Welt von Eorzea." },
            new Game { Id = 3, Name = "FIFA 23", GenreId = 3, Price = 69.99M, ReleaseDate = new DateOnly(2022, 9, 27), Description = "Die bekannte Fußballsimulation." });
    }
}


public record GenreDto(int Id, string Name);

public record GameSummaryDto(int Id, string Name, string Genre, decimal Price, DateOnly ReleaseDate);

public record GameDetailsDto(int Id, string Name, int GenreId, decimal Price, DateOnly ReleaseDate, string Description);

public record CreateGameDto(string Name, int GenreId, decimal Price, DateOnly ReleaseDate, string? Description);

public record UpdateGameDto(string Name, int GenreId, decimal Price, DateOnly ReleaseDate, string? Description);