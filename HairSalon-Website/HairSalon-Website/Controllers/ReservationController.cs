using HairSalon.Data;
using HairSalon.Data.DTOs.HairDresser;
using HairSalon.Data.DTOs.Service;
using HairSalon.Data.Models;
using HairSalon.Services.Core.Contracts;
using HairSalon.Services.Core.Reservations;
using HairSalon.Services.Core.Reservations.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HairSalon.Data.DTOs.Reservations;


namespace HairSalon_Website.Controllers
{
    public class ReservationController(IReservationService reservationService) : Controller
    {



        [HttpGet]
        public async Task<IActionResult> GetHairdresserBusySlots(Guid id)
        {

            Dictionary<DateOnly, TimeOnly[]> hairdresserBusySlots = await reservationService.GetHairdresserBusySlots(id);
            return Json(hairdresserBusySlots);
        }



        [HttpGet]
        public async Task<IActionResult> Create()
        {

            ViewBag.Services = await reservationService.LoadServicesForReservation();


            ViewBag.HairDressers = await reservationService.LoadHairdressersForReservation();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ReservationDtoImport reservationDto, List<Guid> serviceIds)
        {
            ViewBag.Services = await reservationService.LoadServicesForReservation();
            ViewBag.SelectedServiceIds = serviceIds;

            ViewBag.HairDressers = await reservationService.LoadHairdressersForReservation();

            if (!ModelState.IsValid)
            {


                return View(reservationDto);

            }

           ReservationResult result = await reservationService.CreateReservation(reservationDto, serviceIds);



            if(result.Status== ReservationStatus.WrongInputDataError)
            {
                ModelState.AddModelError(string.Empty, "Провери избраните услуги, фризьор, дата и час. Възможно е часът вече да е зает.");
                return View(reservationDto);

            }
            if(result.Status == ReservationStatus.EmailSendingError)
            {
                @TempData["ErrorSaving"] = "Резервацията беше запазена, но не успяхме да изпратим имейл за потвърждение. Моля, свържи се с нас за потвърждение";
                return View("Result", result.Reservation);
            }

            if (result.Status == ReservationStatus.Success)
            {

                return View("Result", result.Reservation);

            }


            else
            {
                @TempData["ErrorSaving"] = "Резервацията не можа да бъде запазена. Опитай отново.";
                return RedirectToAction("Index", "Home");
            }

        }


        [HttpGet]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> AllHairdresser()
        {

            List<HairdresserViewModel> hairdressers = await reservationService.ReadAllHairDressersWithTheirReservationsCountPerDayOfTheMounth();

            return View("All", hairdressers);
        }


        [HttpGet]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> All()
        {

            List<HairdresserViewModel> hairdressers = await reservationService.ReadAllHairDressersWithTheirReservationsCountPerDayOfTheMounth();

            return View(hairdressers);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> GetHairdresserReservations(Guid id,  DateOnly date)
        {

            List<ReservationViewModel> ReservationsForHairDresser = await reservationService.GetHairdresserReservations(id, date);

            if(ReservationsForHairDresser == null)
            {

                TempData["ErrorMessage"] = "Не успяхме да намерим резервациите. Опитай отново.";
                return RedirectToAction("All");
            }

            return Json(ReservationsForHairDresser);
        }


        [HttpGet]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Edit(Guid Id)
        {


            ReservationDtoImport? reservation = await reservationService.FindReservationWithIdForEdit(Id);
            if (reservation is null)
            {
                TempData["ErrorMessage"] = "Резервацията не беше намерена.";
                return RedirectToAction("All");
            }

            ViewBag.Services = await reservationService.LoadServicesForReservation();
            ViewBag.SelectedServiceIds = await reservationService.GetServicesIdsForReservation(Id);
            ViewBag.HairDressers = await reservationService.LoadHairdressersForReservation();
            return View(reservation);
        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EditConfirm(Guid id, ReservationDtoImport reservationDto, List<Guid> serviceIds)
        {

            reservationDto.Id = id;

            ViewBag.Services = await reservationService.LoadServicesForReservation();
            ViewBag.SelectedServiceIds = serviceIds;

            ViewBag.HairDressers = await reservationService.LoadHairdressersForReservation();

            if (!ModelState.IsValid)
            {


                return View("Edit", reservationDto);

            }



            ReservationResult result = await reservationService.EditReservation(id,reservationDto, serviceIds);



            if (result.Status == ReservationStatus.WrongInputDataError)
            {
                ModelState.AddModelError(string.Empty, "Провери избраните услуги, фризьор, дата и час. Часът трябва да е свободен и в бъдеще.");
                return View("Edit", reservationDto);

            }

            if (result.Status == ReservationStatus.Success)
            {
                TempData["SucsessEdit"] = "Резервацията беше редактирана успешно.";

                return RedirectToAction("All");

            }


            else
            {
                ModelState.AddModelError(string.Empty, "Резервацията не беше записана. Опитай отново.");
                return View("Edit", reservationDto);
            }


        }



        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> AdminCreateReservation()
        {
            ViewBag.Services = await reservationService.LoadServicesForReservation();


            ViewBag.HairDressers = await reservationService.LoadHairdressersForReservation();



            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> AdminCreateReservationConfirm(ReservationDtoImport reservationDto, List<Guid> serviceIds)
        {

            ViewBag.Services = await reservationService.LoadServicesForReservation();
            ViewBag.SelectedServiceIds = serviceIds;

            ViewBag.HairDressers = await reservationService.LoadHairdressersForReservation();

            if (!ModelState.IsValid)
            {


                return View("AdminCreateReservation",reservationDto);

            }

            ReservationResult result = await reservationService.CreateReservation(reservationDto, serviceIds);



            if (result.Status == ReservationStatus.WrongInputDataError)
            {
                ModelState.AddModelError(string.Empty, "Провери избраните услуги, фризьор, дата и час. Възможно е часът вече да е зает.");
                return View("AdminCreateReservation", reservationDto);

            }

            if (result.Status == ReservationStatus.Success)
            {

                return View(result.Reservation);

            }


            else
            {
                @TempData["ErrorSaving"] = "Резервацията не можа да бъде запазена. Опитай отново.";
                return RedirectToAction("All");
            }

        }



        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Delete(Guid id)
        {


            bool isDeletedReservation = await reservationService.Delete(id);

            if(isDeletedReservation)
            {

                TempData["SucsessMessage"] = "Резервацията беше изтрита успешно.";
                return RedirectToAction("All");

            }
            else
            {
                TempData["ErrorMessage"] = "Резервацията не беше изтрита. Опитай отново.";
                return RedirectToAction("All");
            }

        }


        [HttpGet]
        [Authorize]

        public async Task<IActionResult> GetHairdresserEmployeeReservations(Guid id, DateOnly date)
        {

            List<EmployeeReservationViewModel> ReservationsForHairDresser = await reservationService.GetEmployeeReservations(id, date);



            return Json(ReservationsForHairDresser);
        }


        [HttpGet]
        [Authorize]
        public async Task<IActionResult> AllEmployeesReservations()
        {

            List<HairdresserViewModel> hairdressers = await reservationService.ReadAllHairDressersWithTheirReservationsCountPerDayOfTheMounth();

            return View(hairdressers);
        }



    }
}
