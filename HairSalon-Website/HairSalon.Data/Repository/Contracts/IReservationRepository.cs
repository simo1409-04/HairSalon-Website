using HairSalon.Data.DTOs.Reservations;
using HairSalon.Data.Models;

namespace HairSalon.Data.Repository.Contracts;

public interface IReservationRepository
{
    Task<Dictionary<DateOnly, TimeOnly[]>> GetHairdresserBusySlotsAsync(Guid hairdresserId);
    Task<bool> IsSlotTakenAsync(Guid hairdresserId, DateOnly date, TimeOnly time, Guid? excludedReservationId = null);
    Task<bool> ExistsAsync(Guid id);
    Task<Reservation?> FindByIdAsync(Guid id);
    Task<Reservation?> FindWithServicesAsync(Guid id);
    Task<ReservationDtoImport?> FindEditModelAsync(Guid id);
    Task<List<Guid>> GetServiceIdsAsync(Guid reservationId);
    Task<List<ReservationViewModel>> GetHairdresserReservationsAsync(Guid hairdresserId, DateOnly date);
    Task<List<EmployeeReservationViewModel>> GetEmployeeReservationsAsync(Guid hairdresserId, DateOnly date);
    Task DeleteBeforeAsync(DateOnly date);
    Task AddAsync(Reservation reservation);
    Task UpdateAsync(
        Reservation reservation,
        ReservationDtoImport model,
        HairDresser? hairdresser,
        List<Service> services,
        decimal totalPrice);
    Task RemoveAsync(Reservation reservation);
}
