namespace Katzenparadies.Api.Models;

/// <summary>
/// Eine Katze im Katzenparadies. 🐱
/// </summary>
public class Katze
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string Rasse { get; set; } = "Europäisch Kurzhaar";
    public string Fellfarbe { get; set; } = "getigert";
    public DateOnly? Geburtsdatum { get; set; }
    public string Lieblingsleckerli { get; set; } = "Thunfisch";

    /// <summary>1 = kratzt sofort, 10 = Schmusemonster</summary>
    public int Kuschelfaktor { get; set; } = 5;

    public int Streicheleinheiten { get; set; }
}

/// <summary>Daten zum Anlegen oder Bearbeiten einer Katze.</summary>
public record KatzeEingabe(
    string Name,
    string? Rasse,
    string? Fellfarbe,
    DateOnly? Geburtsdatum,
    string? Lieblingsleckerli,
    int Kuschelfaktor);
