using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_s30518_kolokwium.Entities;

[Table("Track")]
public class Track
{
    [Key]
    public int TrackId { get; set; }
    
    [MaxLength(100)]
    public string Name { get; set; }
    
    [Precision(5,2)]
    public decimal LengthInkm { get; set; }
    
    public ICollection<TrackRace> TrackRaces { get; set; } = null!;
}