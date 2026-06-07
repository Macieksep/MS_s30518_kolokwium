using Microsoft.EntityFrameworkCore;
using MS_s30518_kolokwium.Data;
using MS_s30518_kolokwium.DTO;
using MS_s30518_kolokwium.Exceptions;

namespace MS_s30518_kolokwium.Services;

public class DbService : IDbService
{
    
    private readonly AppDbContext _context;

    public DbService(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<RacerDto?> GetRacerParticipations(int id)
    {
        var participations = await _context.Racers
            .Select(r => new RacerDto
            {
                RacerId = r.RacerId,
                FirstName = r.FirstName,
                LastName = r.LastName,
                Participations = r.RaceParticipations.Select(rp => new RaceParticipationDto
                {
                    Race = new RaceDto()
                    {
                        Name = rp.TrackRace.Race.Name,
                        Location = rp.TrackRace.Race.Location,
                        Date = rp.TrackRace.Race.Date,
                    },
                    Track = new TrackDto()
                    {
                        Name = rp.TrackRace.Track.Name,
                        LengthInkm = rp.TrackRace.Track.LengthInkm,
                    },
                    Laps = rp.TrackRace.Laps,
                    FinishTimeInSeconds = rp.FinishTimeInSeconds,
                    Position = rp.Position
                }).ToList()
                
            }).FirstOrDefaultAsync(e => e.RacerId == id);

        if (participations is null)
            throw new NotFoundException();
        
        return participations;
    }
}