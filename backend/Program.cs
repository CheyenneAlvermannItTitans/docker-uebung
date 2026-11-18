using Katzenparadies.Api.Data;
using Katzenparadies.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Datenbank: Der ConnectionString kommt aus der Konfiguration (appsettings*.json, Umgebungsvariablen, ...)
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Kein ConnectionString 'Default' konfiguriert. 🙀");
builder.Services.AddDbContext<KatzenDbContext>(options => options.UseNpgsql(connectionString));

// CORS: Welche Webseiten (Origins) dürfen per Browser auf diese API zugreifen?
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.Logger.LogInformation("😺 Umgebung: {Environment}", app.Environment.EnvironmentName);
app.Logger.LogInformation("😺 Erlaubte CORS-Origins: {Origins}",
    allowedOrigins.Length == 0 ? "(keine)" : string.Join(", ", allowedOrigins));

await DatenbankVorbereitenAsync(app);

app.UseCors();

var katzen = app.MapGroup("/api/katzen");

katzen.MapGet("/", async (KatzenDbContext db) =>
    await db.Katzen.OrderBy(k => k.Id).ToListAsync());

katzen.MapGet("/{id:int}", async (int id, KatzenDbContext db) =>
    await db.Katzen.FindAsync(id) is { } katze ? Results.Ok(katze) : Results.NotFound());

katzen.MapPost("/", async (KatzeEingabe eingabe, KatzenDbContext db) =>
{
    if (Validiere(eingabe) is { } fehler) return fehler;
    var katze = new Katze { Name = eingabe.Name };
    Uebernehme(eingabe, katze);
    db.Katzen.Add(katze);
    await db.SaveChangesAsync();
    return Results.Created($"/api/katzen/{katze.Id}", katze);
});

katzen.MapPut("/{id:int}", async (int id, KatzeEingabe eingabe, KatzenDbContext db) =>
{
    if (Validiere(eingabe) is { } fehler) return fehler;
    if (await db.Katzen.FindAsync(id) is not { } katze) return Results.NotFound();
    Uebernehme(eingabe, katze);
    await db.SaveChangesAsync();
    return Results.Ok(katze);
});

katzen.MapDelete("/{id:int}", async (int id, KatzenDbContext db) =>
{
    if (await db.Katzen.FindAsync(id) is not { } katze) return Results.NotFound();
    db.Katzen.Remove(katze);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

katzen.MapPost("/{id:int}/streicheln", async (int id, KatzenDbContext db) =>
{
    if (await db.Katzen.FindAsync(id) is not { } katze) return Results.NotFound();
    katze.Streicheleinheiten++;
    await db.SaveChangesAsync();
    return Results.Ok(katze);
});

app.MapGet("/api/info", (IWebHostEnvironment env) => new
{
    Umgebung = env.EnvironmentName,
    Rechner = Environment.MachineName,
    Version = typeof(Program).Assembly.GetName().Version?.ToString()
});

app.Run();

static IResult? Validiere(KatzeEingabe eingabe)
{
    if (string.IsNullOrWhiteSpace(eingabe.Name))
        return Results.BadRequest("Eine Katze ohne Namen? Niemals! 😾");
    if (eingabe.Kuschelfaktor is < 1 or > 10)
        return Results.BadRequest("Der Kuschelfaktor muss zwischen 1 und 10 liegen.");
    return null;
}

static void Uebernehme(KatzeEingabe eingabe, Katze katze)
{
    katze.Name = eingabe.Name.Trim();
    katze.Rasse = string.IsNullOrWhiteSpace(eingabe.Rasse) ? "Europäisch Kurzhaar" : eingabe.Rasse.Trim();
    katze.Fellfarbe = string.IsNullOrWhiteSpace(eingabe.Fellfarbe) ? "getigert" : eingabe.Fellfarbe.Trim();
    katze.Geburtsdatum = eingabe.Geburtsdatum;
    katze.Lieblingsleckerli = string.IsNullOrWhiteSpace(eingabe.Lieblingsleckerli) ? "Thunfisch" : eingabe.Lieblingsleckerli.Trim();
    katze.Kuschelfaktor = eingabe.Kuschelfaktor;
}

// Legt beim Start die Datenbank-Tabellen an. Wartet geduldig, falls die Datenbank noch hochfährt.
static async Task DatenbankVorbereitenAsync(WebApplication app)
{
    const int maxVersuche = 15;
    for (var versuch = 1; ; versuch++)
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KatzenDbContext>();
            await db.Database.EnsureCreatedAsync();
            app.Logger.LogInformation("😸 Datenbank ist bereit.");
            return;
        }
        catch (Exception ex) when (versuch < maxVersuche)
        {
            app.Logger.LogWarning("😿 Datenbank nicht erreichbar (Versuch {Versuch}/{Max}): {Fehler}",
                versuch, maxVersuche, ex.Message);
            await Task.Delay(TimeSpan.FromSeconds(2));
        }
    }
}
