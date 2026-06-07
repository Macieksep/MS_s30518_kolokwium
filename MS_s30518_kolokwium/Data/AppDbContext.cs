using MS_s30518_kolokwium.Entities;

namespace MS_s30518_kolokwium.Data;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Racer> Racers { set; get; }
    public DbSet<RaceParticipation> RaceParticipations { set; get; }
    public DbSet<Track> Tracks { set; get; }
    public DbSet<TrackRace> TrackRaces { set; get; }
    public DbSet<Race> Races { set; get; }
    
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Racer>().HasData(new List<Racer>()
        {
            new Racer() { RacerId = 1, FirstName = "John", LastName = "Doe" },
        });
        modelBuilder.Entity<Race>().HasData(new List<Race>()
        {
            new Race() { RaceId = 1, Name = "XYZ", Location = "AAA", Date = new DateTime(1,1,1)}
        });
        modelBuilder.Entity<Track>().HasData(new List<Track>()
        {
            new Track() {TrackId = 1, Name = "Nurburg", LengthInkm = 123}
        });
        modelBuilder.Entity<TrackRace>().HasData(new List<TrackRace>()
        {
            new TrackRace() {TrackRaceId = 1, TrackId = 1, RaceId = 1, Laps = 99, BestTimeInSeconds = 123}
        });
        modelBuilder.Entity<RaceParticipation>().HasData(new List<RaceParticipation>()
        {
            new RaceParticipation() {TrackRaceId = 1, RacerId = 1, FinishTimeInSeconds = 123, Position = 1}
        });
    }
}