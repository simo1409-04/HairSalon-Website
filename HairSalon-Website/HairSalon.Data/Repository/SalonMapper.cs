using HairSalon.Data.DTOs.HairDresser;
using HairSalon.Data.DTOs.Reservations;
using HairSalon.Data.DTOs.Service;
using HairSalon.Data.Models;
using Riok.Mapperly.Abstractions;

namespace HairSalon.Data.Repository
{
    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
    public static partial class SalonMapper
    {
        public static partial IQueryable<ServiceView> ProjectServiceViews(IQueryable<Service> services);
        public static partial ServiceView ToServiceView(Service service);

        [MapperIgnoreTarget(nameof(Service.Id))]
        [MapperIgnoreTarget(nameof(Service.Reservations))]
        public static partial Service ToNewService(ServiceView service);

        [MapperIgnoreTarget(nameof(Service.Id))]
        [MapperIgnoreTarget(nameof(Service.Reservations))]
        public static partial void UpdateService(ServiceView source, Service target);

        public static partial IQueryable<HairdresserDto> ProjectHairdresserDtos(IQueryable<HairDresser> hairdressers);
        public static partial IQueryable<HairdresserEdit> ProjectHairdresserEdits(IQueryable<HairDresser> hairdressers);

        [MapperIgnoreTarget(nameof(HairdresserEdit.AcademicCertificate))]
        [MapperIgnoreTarget(nameof(HairdresserEdit.ProfilePicture))]
        private static partial HairdresserEdit ToHairdresserEdit(HairDresser hairdresser);

        public static partial IQueryable<ServiceInReservationCreateDto> ProjectReservationServices(IQueryable<Service> services);
        public static partial IQueryable<HairDresserReservationCreateDto> ProjectReservationHairdressers(IQueryable<HairDresser> hairdressers);

        [MapProperty(nameof(HairDresser.Id), nameof(HairDresserReservationCreateDto.Value))]
        private static partial HairDresserReservationCreateDto ToReservationHairdresser(HairDresser hairdresser);

        public static partial ReservationDtoImport ToReservationDtoImport(Reservation reservation);
        public static partial IQueryable<ReservationViewModel> ProjectReservationViews(IQueryable<Reservation> reservations);

        [MapperIgnoreTarget(nameof(ReservationViewModel.HairDresserId))]
        private static partial ReservationViewModel ToReservationView(Reservation reservation);

        public static partial IQueryable<EmployeeReservationViewModel> ProjectEmployeeReservationViews(IQueryable<Reservation> reservations);

        [MapperIgnoreTarget(nameof(EmployeeReservationViewModel.HairDresserId))]
        private static partial EmployeeReservationViewModel ToEmployeeReservationView(Reservation reservation);

        private static partial ServiceViewModelForReservationView ToReservationServiceView(Service service);
    }
}
