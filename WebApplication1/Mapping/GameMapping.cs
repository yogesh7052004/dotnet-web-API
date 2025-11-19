using System;
using WebApplication1.Dtos;
using WebApplication1.Entities;

namespace WebApplication1.Mapping;

public static class GameMapping
{
    public static Game ToEntity(this CreateGameDto game)
    {
        return new Game()
        {
            Name = game.Name,
            // genre = dbContext.Genres.Find(game.GenreId), we cannot do this here as it does not have access to dbContext
            GenreId = game.GenreId,
            Price = game.Price,
            ReleaseDate = game.ReleaseDate
        };
    }
    public static Game ToEntity(this UpdateGameDto game,int id)
    {
        return new Game()
        {
            Id = id,
            Name = game.Name,
            // genre = dbContext.Genres.Find(game.GenreId), we cannot do this here as it does not have access to dbContext
            GenreId = game.GenreId,
            Price = game.Price,
            ReleaseDate = game.ReleaseDate
        };
    }

    public static GameSummaryDto ToGameSummaryDto(this Game game)
    {
        return new(
          game.Id, game.Name, game.genre!.Name, game.Price, game.ReleaseDate
    );

    }

    public static GameDetailsDto ToGameDetailsDto(this Game game)
    {
        return new(
          game.Id, game.Name, game.GenreId, game.Price, game.ReleaseDate
    );

    }
}
