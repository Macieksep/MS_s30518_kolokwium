namespace MS_s30518_kolokwium.DTO;

public class RacerDto
{
    /*
     * {
  "racerId": 1,
  "firstName": "Lewis",
  "lastName": "Hamilton",
  "participations": [
    {
      "race": {
        "name": "British Grand Prix",
        "location": "Silverstone, UK",
        "date": "2025-07-14"
      },
      "track": {
        "name": "Silverstone Circuit",
        "lengthInKm": 5.89
      },
      "laps": 52,
      "finishTimeInSeconds": 5460,
      "position": 1
    },
    {
      "race": {
        "name": "Monaco Grand Prix",
        "location": "Monte Carlo, Monaco",
        "date": "2025-05-25"
      },
      "track": {
        "name": "Monaco Circuit",
        "lengthInKm": 3.34
      },
      "laps": 78,
      "finishTimeInSeconds": 6300,
      "position": 2
    }
  ]
}

     */
    public int RacerId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;
    
    public List<RaceParticipationDto> Participations { get; set; }
    
}