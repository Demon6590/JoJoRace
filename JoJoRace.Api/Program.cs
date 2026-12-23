using JoJoRace.Application.Services;
using JoJoRace.Infrastructure.Migrations;
using JoJoRace.Infrastructure.Mongo;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("MongoSettings"));
builder.Services.AddSingleton<MongoContext>();

// Миграции
builder.Services.AddSingleton<IMigration, M001_SeedStands>();
builder.Services.AddSingleton<IMigration, M002_SeedPools>();
builder.Services.AddSingleton<IMigration, M003_SeedEvents>();
builder.Services.AddSingleton<IMigration, M004_SeedWishes>();
builder.Services.AddSingleton<MigrationRunner>();

// Сервисы
builder.Services.AddScoped<CharacterFactory>();
builder.Services.AddScoped<GameEngine>();
builder.Services.AddScoped<FinalBattleService>();
builder.Services.AddScoped<WishService>();
builder.Services.AddScoped<EpilogueService>();

builder.Services.AddControllers();

// CORS для разработки
builder.Services.AddCors(opt => opt.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// Запуск миграций при старте
using (var scope = app.Services.CreateScope())
{
    var runner = scope.ServiceProvider.GetRequiredService<MigrationRunner>();
    await runner.RunAsync();
}

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();