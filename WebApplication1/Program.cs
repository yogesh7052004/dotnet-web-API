using WebApplication1.Data;
using WebApplication1.Dtos;
using WebApplication1.Endpoints;

var builder = WebApplication.CreateBuilder(args);

var connString = builder.Configuration.GetConnectionString("GameStore"); //for this its but for real one we should define the db path here
builder.Services.AddSqlite<GameStoreContext>(connString);


var app = builder.Build(); //THIS Build function is used to build the instance of the appilication
app.MapGamesEndpoints();
app.MapGenreEndpoints();


await app.MigrateDbAsync();
app.Run();
