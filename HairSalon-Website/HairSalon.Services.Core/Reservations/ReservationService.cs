using HairSalon.Data.Repository.Contracts;
using HairSalon.Data.DTOs.HairDresser;
using HairSalon.Data.DTOs.Reservations;
using HairSalon.Data.DTOs.Service;
using HairSalon.Data.Models;
using HairSalon.Services.Core.Contracts;
using HairSalon.Services.Core.Reservations.Enums;
using HairSalon.Services.Core.Messeges;



namespace HairSalon.Services.Core.Reservations
{
    public class ReservationService(
        IReservationRepository reservationRepository,
        IServiceRepository serviceRepository,
        IHairdresserRepository hairdresserRepository,
        ReservationResult result,
        IEmailService emailService) : IReservationService
    {
        private static readonly TimeZoneInfo SalonTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Sofia");
        private static DateTime SalonNow => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, SalonTimeZone);

        private List<TimeOnly> validSlots = new List<TimeOnly>
{
    new TimeOnly(10, 0),
    new TimeOnly(10, 50),
    new TimeOnly(11, 40),
    new TimeOnly(12, 30),

    new TimeOnly(14, 0),
    new TimeOnly(14, 50),
    new TimeOnly(15, 40),
    new TimeOnly(16, 30),
    new TimeOnly(17, 20),
    new TimeOnly(18, 10),
    new TimeOnly(19, 0),
};

        private List<DayOfWeek> nonWorkingDays = new List<DayOfWeek>{


            DayOfWeek.Monday,
            DayOfWeek.Tuesday


};

        public async Task<Dictionary<DateOnly, TimeOnly[]>> GetHairdresserBusySlots(Guid id)
            => await reservationRepository.GetHairdresserBusySlotsAsync(id);

        public async Task<List<ServiceInReservationCreateDto>> LoadServicesForReservation()
            => await serviceRepository.GetForReservationAsync();

        public async Task<List<HairDresserReservationCreateDto>> LoadHairdressersForReservation()
            => await hairdresserRepository.GetForReservationAsync();

        public async Task<ReservationResult> CreateReservation(ReservationDtoImport reservationDto, List<Guid> serviceIds)
        {


            List<Guid> serviceIdsInDb = await serviceRepository.GetIdsAsync();
            List<Guid> HairDresserIdsInDb = await hairdresserRepository.GetIdsAsync();
            string messegeForClient = "";
            string messegeForHairdresser = "";
            Reservation reservationForDb = null;



            var now = SalonNow;
            var today = DateOnly.FromDateTime(now);
            var currentTime = TimeOnly.FromDateTime(now);

            bool areServiceIdsValid =
                serviceIds.Any() &&
                serviceIds.All(id => serviceIdsInDb.Contains(id));
            bool isHairDresserIdIsValid = HairDresserIdsInDb.Contains(reservationDto.HairDresserId);
            bool isSlotAvailable = !await reservationRepository.IsSlotTakenAsync(
                reservationDto.HairDresserId, reservationDto.ReservationDate, reservationDto.ReservationTime);
            bool isDayOfWeekForReservationValid = !nonWorkingDays.Contains(reservationDto.ReservationDate.DayOfWeek);
           

            if (areServiceIdsValid  && isHairDresserIdIsValid && isSlotAvailable && isDayOfWeekForReservationValid)
            {

                if (reservationDto.ReservationDate > today ||
              (reservationDto.ReservationDate == today &&
               reservationDto.ReservationTime > currentTime))
                {

                    bool isSlotValid = validSlots.Contains(reservationDto.ReservationTime);

                    decimal CorrectTotalPricePrice =  await serviceRepository.GetTotalPriceAsync(serviceIds);


                    if (isSlotValid)
                    {

                        List<Service> servicesForReservationDb = await serviceRepository.GetByIdsAsync(serviceIds);
                        HairDresser? hairDresser = await hairdresserRepository.FindWithUserAsync(reservationDto.HairDresserId);

                         reservationForDb = new Reservation
                        {
                            ClientName = reservationDto.ClientName,
                            ClientPhone = reservationDto.ClientPhone,
                            ClientEmail = reservationDto.ClientEmail,
                            ReservationDate = reservationDto.ReservationDate,
                            ReservationTime = reservationDto.ReservationTime,
                            HairDresser = hairDresser,
                            TotalPrice = CorrectTotalPricePrice,
                            Services = servicesForReservationDb
                        };

                        reservationRepository.Add(reservationForDb);

                        try
                        {
                            await reservationRepository.SaveChangesAsync();


                            result.Status = ReservationStatus.Success;
                            result.Reservation = reservationForDb;

                          


                        }

                        catch (Exception)
                        {

                            result.Status = ReservationStatus.DatabaseError;


                            return (result);
                        }






                    }
                    else
                    {

                        result.Status = ReservationStatus.WrongInputDataError;
                        return result;
                    }

                }
                else
                {

                    result.Status = ReservationStatus.WrongInputDataError;
                    return result;
                }

            }
            else
            {
                result.Status = ReservationStatus.WrongInputDataError;


                return result;
            }


            try
            {
                if (reservationForDb.ClientEmail != null)
                {
                    messegeForClient = ReservationEmailMessages.GetClientMessage(reservationForDb);
                    await emailService.SendEmail(reservationForDb.ClientEmail, "Hair Salon Reservation Confirmation", messegeForClient);
                }


                messegeForHairdresser = ReservationEmailMessages.GetHairdresserMessage(reservationForDb);

                await emailService.SendEmail(reservationForDb.HairDresser.User.Email, "Graphite Barber Studio - New Reservation", messegeForHairdresser);


                return result;
            }
            catch(Exception)
            {
                result.Status = ReservationStatus.EmailSendingError;
                return result;
            }



        }


        public async Task<List<HairdresserViewModel>> ReadAllHairDressersWithTheirReservationsCountPerDayOfTheMounth()
        {
            await RemoveOldReservations();
            return await hairdresserRepository.GetReservationCountsPerDayAsync();
        }

        public async Task RemoveOldReservations()
        {
            DateOnly todayDate = DateOnly.FromDateTime(SalonNow);
            DateOnly theDate30DaysBeforeToday = todayDate.AddDays(-30);
            await reservationRepository.DeleteBeforeAsync(theDate30DaysBeforeToday);
        }

        public async Task<ReservationDtoImport?> FindReservationWithIdForEdit(Guid id)
            => await reservationRepository.FindEditModelAsync(id);

        public async Task<List<Guid>> GetServicesIdsForReservation(Guid reservationId)
            => await reservationRepository.GetServiceIdsAsync(reservationId);

        public async Task<ReservationResult> EditReservation(Guid id, ReservationDtoImport reservationDto, List<Guid> serviceIds)


        {


            List<Guid> serviceIdsInDb = await serviceRepository.GetIdsAsync();
            List<Guid> HairDresserIdsInDb = await hairdresserRepository.GetIdsAsync();

            var now = SalonNow;
            var today = DateOnly.FromDateTime(now);
            var currentTime = TimeOnly.FromDateTime(now);
            Reservation reservationForDb = null;
            string messegeForClient = "";
            string messegeForHairdresser = "";


            bool areServiceIdsValid =
                serviceIds.Any() &&
                serviceIds.All(id => serviceIdsInDb.Contains(id));
            bool isHairDresserIdIsValid = HairDresserIdsInDb.Contains(reservationDto.HairDresserId);
            bool isSlotAvailable = !await reservationRepository.IsSlotTakenAsync(
                reservationDto.HairDresserId, reservationDto.ReservationDate, reservationDto.ReservationTime, id);
            bool isDayOfWeekForReservationValid = !nonWorkingDays.Contains(reservationDto.ReservationDate.DayOfWeek);
            bool DoesReservationIdForEditValid = await reservationRepository.ExistsAsync(id);

            if (areServiceIdsValid && isHairDresserIdIsValid && isSlotAvailable && isDayOfWeekForReservationValid&& DoesReservationIdForEditValid)
            {

                if (reservationDto.ReservationDate > today ||
              (reservationDto.ReservationDate == today &&
               reservationDto.ReservationTime > currentTime))
                {

                    bool isSlotValid = validSlots.Contains(reservationDto.ReservationTime);

                    decimal CorrectTotalPricePrice = await serviceRepository.GetTotalPriceAsync(serviceIds);


                    if (isSlotValid)
                    {

                        List<Service> servicesForReservationDb = await serviceRepository.GetByIdsAsync(serviceIds);
                        HairDresser? hairDresser = await hairdresserRepository.FindWithUserAsync(reservationDto.HairDresserId);

                         reservationForDb = await reservationRepository.FindWithServicesAsync(id);

                        if (reservationForDb is null)
                        {
                            result.Status = ReservationStatus.WrongInputDataError;
                            return result;
                        }


                        reservationForDb.ClientName = reservationDto.ClientName;
                        reservationForDb.ClientPhone = reservationDto.ClientPhone;
                        reservationForDb.ReservationDate = reservationDto.ReservationDate;
                        reservationForDb.ReservationTime = reservationDto.ReservationTime;
                        reservationForDb.HairDresser = hairDresser;
                        reservationForDb.TotalPrice = CorrectTotalPricePrice;
                        reservationForDb.Services = servicesForReservationDb;

                        
                        
                            reservationForDb.ClientEmail = reservationDto.ClientEmail;






                        try
                        {
                            await reservationRepository.SaveChangesAsync();


                            result.Status = ReservationStatus.Success;
                            result.Reservation = reservationForDb;




                        }

                        catch (Exception)
                        {

                            result.Status = ReservationStatus.DatabaseError;


                            return (result);
                        }






                    }
                    else
                    {

                        result.Status = ReservationStatus.WrongInputDataError;
                        return result;
                    }

                }
                else
                {

                    result.Status = ReservationStatus.WrongInputDataError;
                    return result;
                }

            }
            else
            {
                result.Status = ReservationStatus.WrongInputDataError;


                return result;
            }


            try
            {
                if (reservationForDb.ClientEmail != null)
                {
                    messegeForClient = ReservationEmailMessages.GetClientMessage(reservationForDb);
                    await emailService.SendEmail(reservationForDb.ClientEmail, "Hair Salon Reservation Confirmation", messegeForClient);
                }


                messegeForHairdresser = ReservationEmailMessages.GetHairdresserMessage(reservationForDb);

                await emailService.SendEmail(reservationForDb.HairDresser.User.Email, "Graphite Barber Studio - New Reservation", messegeForHairdresser);


                return result;
            }
            catch (Exception)
            {
                result.Status = ReservationStatus.EmailSendingError;
                return result;
            }




        }

        public async Task<List<ReservationViewModel>> GetHairdresserReservations(Guid hairdresserId, DateOnly date)
            => await reservationRepository.GetHairdresserReservationsAsync(hairdresserId, date);

        public async Task<List<EmployeeReservationViewModel>> GetEmployeeReservations(Guid hairdresserId, DateOnly date)
            => await reservationRepository.GetEmployeeReservationsAsync(hairdresserId, date);

        public async Task<bool> Delete(Guid reservationId)
        {


            Reservation? reservation = await reservationRepository.FindByIdAsync(reservationId);


            if(reservation==null)
            {
                return false;
            }

            reservationRepository.Remove(reservation);

            try
            {
                await reservationRepository.SaveChangesAsync();
                return true;

            }

            catch(Exception ex)
            {
                return false;

            }


        }




    }
}
