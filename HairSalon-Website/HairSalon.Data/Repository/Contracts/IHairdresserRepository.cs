using HairSalon.Data.DTOs.HairDresser;
using HairSalon.Data.Models;

namespace HairSalon.Data.Repository.Contracts;

public interface IHairdresserRepository
{
    Task<List<HairdresserDto>> GetAllAsync();
    Task<HairdresserEdit?> FindEditModelAsync(Guid id);
    Task<HairdresserDto?> FindProfileByUserIdAsync(Guid userId);
    Task<HairDresser?> FindByIdAsync(Guid id);
    Task<HairDresser?> FindWithUserAsync(Guid id);
    Task<List<HairDresserReservationCreateDto>> GetForReservationAsync();
    Task<List<Guid>> GetIdsAsync();
    Task<List<HairdresserViewModel>> GetReservationCountsPerDayAsync();
    Task AddAsync(HairDresser hairdresser);
    Task UpdateAsync(
        HairDresser hairdresser,
        string name,
        string? additionalInformation,
        string profilePictureUrl,
        string academicCertificateUrl);
    Task RemoveAsync(HairDresser hairdresser);

    Task<HairdresserViewModel> GetReservationCountPerDayAsync(Guid id);




}
