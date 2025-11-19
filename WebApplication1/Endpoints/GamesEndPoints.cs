using System;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos;
using WebApplication1.Entities;
using WebApplication1.Mapping;

namespace WebApplication1.Endpoints;

public static class GamesEndPoints
{
    const string GetGameEndPointName = "GetGame";

//     private static readonly List<GameSummaryDto> games = [
//   new (
//          1,
//          "Street Fighter II",
//          "Fighting",
//          19.99M,
//          new DateOnly(1992, 7, 15)
//     ),
//     new (
//         2,
//          "Final Fantasy XIV",
//          "Roleplaying",
//          59.99M,
//          new DateOnly(2010, 9, 30)
//     ),
//     new (
//         3,
//          "Fifa 23",
//          "Sports",
//          69.99M,
//          new DateOnly(2022, 9, 27)
//     )
// ];
    public static RouteGroupBuilder MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("games").WithParameterValidation();
        group.MapGet("/",async (GameStoreContext dbContext) => 
              await dbContext.Games
              .Include(game => game.genre)
              .Select(game => game.ToGameSummaryDto())
              .AsNoTracking()
              .ToListAsync());

        // GET/games/1
        group.MapGet("/{id}", async (int id,GameStoreContext dbContext) =>
        {
            // GameDto? game = games.Find(game => game.Id == id);
            Game? game = await dbContext.Games.FindAsync(id);
            return game is null ? Results.NotFound() : Results.Ok(game.ToGameDetailsDto());
        }

        ).WithName(GetGameEndPointName);

        // POST/games
        group.MapPost("/", async (CreateGameDto newGame,GameStoreContext dbContext) =>
        {
            // GameDto game = new(
            //   games.Count + 1,
            //   newGame.Name,
            //   newGame.Genre,
            //   newGame.Price,
            //   newGame.ReleaseDate
            // );

            // Game game = new()
            // {
            // Name = newGame.Name,
            // genre = dbContext.Genres.Find(newGame.GenreId),
            // GenreId = newGame.GenreId,
            // Price = newGame.Price,
            // ReleaseDate = newGame.ReleaseDate
            // };
            Game game = newGame.ToEntity();
            // game.genre = dbContext.Genres.Find(newGame.GenreId);
            // games.Add(game);
            dbContext.Games.Add(game);
            await dbContext.SaveChangesAsync(); //because this is going out to save data in the database

            // GameDto gameDto = new(
                // game.Id, game.Name, game.genre!.Name, game.Price, game.ReleaseDate
            // );

            return Results.CreatedAtRoute(GetGameEndPointName, new { id = game.Id }, game.ToGameDetailsDto());
        });

        group.MapPut("/{id}", async(int id, UpdateGameDto updatedGame,GameStoreContext dbContext) =>
        {
            // int index = games.FindIndex(game => game.Id == id);
            var existingGame = await dbContext.Games.FindAsync(id);
            //if(index==-1){return Results.NotFound();}
            if (existingGame is null)
            {
                return Results.NotFound();
            }
            // games[index] = new GameSummaryDto(
            //   id,
            //   updatedGame.Name,
            //   updatedGame.Genre,
            //   updatedGame.Price,
            //   updatedGame.ReleaseDate
            // );

            dbContext.Entry(existingGame)
                    .CurrentValues
                    .SetValues(updatedGame.ToEntity(id));
            await dbContext.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id}", async(int id,GameStoreContext dbContext) =>
        {
            // games.RemoveAll(game => game.Id == id);
            await dbContext.Games
                  .Where(game => game.Id == id)
                  .ExecuteDeleteAsync();
            return Results.NoContent();
        });
        return group;

    }
}
