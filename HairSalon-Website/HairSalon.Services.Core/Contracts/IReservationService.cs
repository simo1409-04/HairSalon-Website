using HairSalon.Data.DTOs.HairDresser;
using HairSalon.Data.DTOs.Reservations;
using HairSalon.Data.DTOs.Service;
using HairSalon.Services.Core.Reservations;

namespace HairSalon.Services.Core.Contracts
{
    public interface IReservationService
    {
        Task<Dictionary<DateOnly, TimeOnly[]>> GetHairdresserBusySlots(Guid id);
        Task<List<ServiceInReservationCreateDto>> LoadServicesForReservation();
        Task<List<HairDresserReservationCreateDto>> LoadHairdressersForReservation();
        Task<ReservationResult> CreateReservation(ReservationDtoImport reservationDto, List<Guid> serviceIds);
        public Task<List<HairdresserViewModel>> ReadAllHairDressersWithTheirReservationsCountPerDayOfTheMounth();
        public Task<HairdresserViewModel> ReadOneHairDresserWithTheirReservationsCountPerDayOfTheMounth(Guid id);

        public Task<ReservationDtoImport?> FindReservationWithIdForEdit(Guid id);


        public Task<List<Guid>> GetServicesIdsForReservation(Guid reservationId);
        public Task<ReservationResult> EditReservation(Guid id, ReservationDtoImport reservationDto, List<Guid> serviceIds);

        public Task<List<ReservationViewModel>> GetHairdresserReservations(Guid HairDresserId, DateOnly date);

        public Task RemoveOldReservations();


        public Task<bool> Delete(Guid reservationId);
        public Task<List<EmployeeReservationViewModel>> GetEmployeeReservations(Guid HairDresserId, DateOnly date);
    }
}
