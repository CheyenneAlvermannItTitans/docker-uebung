using Katzenparadies.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Katzenparadies.Api.Data;

public class KatzenDbContext(DbContextOptions<KatzenDbContext> options) : DbContext(options)
{
    public DbSet<Katze> Katzen => Set<Katze>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Katze>(katze =>
        {
            katze.ToTable("katzen");
            katze.Property(k => k.Name).HasMaxLength(100);
            katze.HasData(
                new Katze { Id = 1, Name = "Prinzessin Fluffington III.", Rasse = "Perser", Fellfarbe = "zuckerwatte-weiß", Geburtsdatum = new DateOnly(2019, 2, 14), Lieblingsleckerli = "Lachs-Mousse an Sahnehäubchen", Kuschelfaktor = 10, Streicheleinheiten = 9001 },
                new Katze { Id = 2, Name = "Sir Miau-a-lot", Rasse = "Maine Coon", Fellfarbe = "rot getigert", Geburtsdatum = new DateOnly(2020, 6, 1), Lieblingsleckerli = "Hühnchen-Sticks", Kuschelfaktor = 8, Streicheleinheiten = 420 },
                new Katze { Id = 3, Name = "Captain Schnurrbart", Rasse = "Britisch Kurzhaar", Fellfarbe = "blau-grau", Geburtsdatum = new DateOnly(2018, 11, 11), Lieblingsleckerli = "Katzengras (aus Prinzip)", Kuschelfaktor = 3, Streicheleinheiten = 7 },
                new Katze { Id = 4, Name = "Glitzerpfötchen", Rasse = "Ragdoll", Fellfarbe = "creme mit Glitzer (behauptet sie)", Geburtsdatum = new DateOnly(2022, 4, 1), Lieblingsleckerli = "Thunfisch", Kuschelfaktor = 9, Streicheleinheiten = 1337 },
                new Katze { Id = 5, Name = "Dr. Krallowitz", Rasse = "Sphynx", Fellfarbe = "nackig", Geburtsdatum = new DateOnly(2021, 10, 31), Lieblingsleckerli = "deine Zehen um 4 Uhr nachts", Kuschelfaktor = 1, Streicheleinheiten = 0 });
        });
    }
}
