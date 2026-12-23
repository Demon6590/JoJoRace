using JoJoRace.Application.Services;
using JoJoRace.Infrastructure.Mongo;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("MongoSettings"));
builder.Services.AddSingleton<MongoContext>();

builder.Services.AddScoped<CharacterFactory>();
builder.Services.AddScoped<GameEngine>();
builder.Services.AddScoped<FinalBattleService>();
builder.Services.AddScoped<WishService>();
builder.Services.AddScoped<EpilogueService>();

builder.Services.AddControllers();

builder.Services.AddCors(opt => opt.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();