using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_s30518_kolokwium.Entities;

[Table("Race_Participation")]
[PrimaryKey(nameof(TrackRaceId), nameof(RacerId))]
public class RaceParticipation
{
    [ForeignKey(nameof(TrackRaceId))]
    public int TrackRaceId { get; set; }
    
    [ForeignKey(nameof(Racer))]
    public int RacerId { get; set; }
    
    [Required]
    public int FinishTimeInSeconds { get; set; }
    
    [Required]
    public int Position { get; set; }
    
    public Racer Racer { get; set; } = null!;
    public TrackRace TrackRace { get; set; } = null!;
}