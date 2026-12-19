using HairSalon.Data.DTOs.HairDresser;
using HairSalon.Services.Core.Contracts;
using HairSalon.Services.Core.Hairdressers.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace HairSalon_Website.Controllers
{
    public class HairdresserController(IHairdresserService hairdresserService) : Controller
    {

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetHairdresserProfile()
        {
            if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            {
                return Forbid();
            }

            var hairdresser = await hairdresserService.FindProfileByUserIdAsync(userId);
            return View("Profile", hairdresser);
        }

        [HttpGet]
        public async Task<IActionResult> All()
        {

            List<HairdresserDto> hairdressers = await hairdresserService.ReadAll();

            return View(hairdressers);
        }
      


        [HttpGet]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> AllAdmin()
        {

            List<HairdresserDto> hairdressers = await hairdresserService.ReadAll();

            return View("All", hairdressers);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(string id)
        {
            bool isIdValid = Guid.TryParse(id, out Guid parsedId);

            if (!isIdValid)
            {
                return BadRequest();
            }

            var hairdresser = await hairdresserService.FindHairdresserById(parsedId);

            if(hairdresser==null)
            {



                return NotFound();
            }


            return View(hairdresser);





        }


        [HttpPost]
        [Authorize]
        public async Task<IActionResult> EditConfirm(
            [FromRoute] Guid id, [FromForm] HairdresserEdit model, [FromQuery] bool fromProfile)
        {
            bool editingOwnProfile = fromProfile || !User.IsInRole("Admin");
            HairdresserDto? profile = null;

            if (editingOwnProfile)
            {
                if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                {
                    return Forbid();
                }

                profile = await hairdresserService.FindProfileByUserIdAsync(userId);

                if (profile?.Id != id)
                {
                    return NotFound();
                }
            }

            if (id == Guid.Empty)
            {
                return BadRequest();
            }

            model.Id = id;

            if (profile is not null)
            {
                ViewData["EditForm"] = model;
            }

            if (!ModelState.IsValid)
            {
                return profile is null ? View("Edit", model) : View("Profile", profile);
            }

            EditStatus status = await hairdresserService.EditHairdresserById(id, model);
            var returnAction = editingOwnProfile ? nameof(GetHairdresserProfile) : nameof(AllAdmin);

            if (status == EditStatus.IdNotFound)
            {
                TempData["IdNotFoundEdit"] = "Фризъорът не беше  намерен!";
                return RedirectToAction(returnAction);
            }
            else if (status == EditStatus.WrongFormatError)
            {
                TempData["ErrorWrongFormat"] = "Фризъорът не беше  запаметен, качен е грешен формат на едно от изображенията!";
                return profile is null ? View("Edit", model) : View("Profile", profile);
            }
            else if (status == EditStatus.DatabaseError)
            {
                TempData["ErrorSavingHairDresser"] = "Фризъорът не можа да бъде запаметен!";
                return RedirectToAction(returnAction);
            }
            else if (status == EditStatus.FileNotCompletlyCreated)
            {
                TempData["FileNotCreated"] = "Профилна снимка или снимката за сертификата не можа да бъде записана!";
                return RedirectToAction(returnAction);
            }
            else if (status == EditStatus.Success)
            {
                TempData["SucsessEditedHairDresser"] = "Фризъорът бъше редактиран успешно!";
                return RedirectToAction(returnAction);
            }

            return RedirectToAction(returnAction);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] string id)
        {

            bool isIdValid = Guid.TryParse(id, out Guid parsedId);

            if (!isIdValid)
            {
                return BadRequest();
            }
            DeleteStatus status = await hairdresserService.Delete(parsedId);

            if(status==DeleteStatus.IdNotFound)
            {
                TempData["IdNotFoundEdit"] = "Фризъорът не беше  намерен!";

                return RedirectToAction("AllAdmin");

            }


            else if (status == DeleteStatus.DataBaseError)
            {
                TempData["DatabaseErrorDelete"] = "Фризъорът не можа да бъде изтрит!";

                return RedirectToAction("AllAdmin");

            }

            else if (status == DeleteStatus.Sucsess)
            {
                TempData["SucsessDelete"] = "Фризъорът беше изтрит успешно!";

                return RedirectToAction("AllAdmin");

            }


            return RedirectToAction("AllAdmin");

        }
    }
}
