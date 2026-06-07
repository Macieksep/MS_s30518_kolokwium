using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MS_s30518_kolokwium.DTO;

namespace MS_s30518_kolokwium.Entities;

[Table("Racer")]
public class Racer
{
    [Key]
    public int RacerId { get; set; }

    [MaxLength(50)] 
    public string FirstName { get; set; } = null!;

    [MaxLength(100)] 
    public string LastName { get; set; } = null!;
    
    public ICollection<RaceParticipation> RaceParticipations { get; set; }
}