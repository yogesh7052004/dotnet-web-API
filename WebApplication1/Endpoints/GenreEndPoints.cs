using System;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Mapping;

namespace WebApplication1.Endpoints;

public static class GenreEndPoints
{
   public static RouteGroupBuilder MapGenreEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("genres");

        group.MapGet("/", async (GameStoreContext dbContext) =>
            await dbContext.Genres
                      .Select(genre => genre.ToDto())
                      .AsNoTracking()
                      .ToListAsync()
        
        );

        return group;
    }
}
