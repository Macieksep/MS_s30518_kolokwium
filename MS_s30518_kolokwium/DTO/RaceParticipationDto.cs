using MS_s30518_kolokwium.Entities;

namespace MS_s30518_kolokwium.DTO;

public class RaceParticipationDto
{
    public RaceDto Race { get; set; }
    
    public TrackDto Track { get; set; } = null!;

    public int Laps { get; set; }
    
    public int FinishTimeInSeconds { get; set; }
    
    public int Position { get; set; }
}