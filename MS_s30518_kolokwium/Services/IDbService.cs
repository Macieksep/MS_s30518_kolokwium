using MS_s30518_kolokwium.DTO;

namespace MS_s30518_kolokwium.Services;

public interface IDbService
{
    Task<RacerDto?> GetRacerParticipations(int id);
}