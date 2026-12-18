using HairSalon.Data.DTOs.HairDresser;
using HairSalon.Services.Core.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HairSalon.Services.Core.Hairdressers.Enums;


namespace HairSalon_Website.Controllers
{
    public class HairdresserController(IHairdresserService hairdresserService) : Controller
    {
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
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Add()
        {


            return View();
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



                return BadRequest("Фризъорът не беше намерен!");
            }


            return View(hairdresser);





        }


        [HttpGet]
        public async Task<IActionResult> EditEmail(string id)
        {
            bool isIdValid = Guid.TryParse(id, out Guid parsedId);

            if (!isIdValid)
            {
                return BadRequest();
            }

            List<HairdresserDto> hairdressers = await hairdresserService.ReadAll();

            return View(hairdressers);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EditConfirm([FromRoute]string id, [FromForm]HairdresserEdit model)
        {

            if (!ModelState.IsValid)
            {
                return View("Edit", model);


            }
            bool isIdValid = Guid.TryParse(id, out Guid parsedId);

            if (!isIdValid)
            {
                return BadRequest();
            }

            EditStatus status= await hairdresserService.EditHairdresserById(parsedId, model);

            if(status==EditStatus.IdNotFound)
            {
                TempData["IdNotFoundEdit"] = "Фризъорът не беше  намерен!";

                return RedirectToAction("AllAdmin");

            }



            else if(status==EditStatus.WrongFormatError)
            {

                TempData["ErrorWrongFormat"] = "Фризъорът не беше  запаметен, качен е грешен формат на едно от изображенията!";

                return View("Edit", model);
            }

            else if(status==EditStatus.DatabaseError)
            {

                TempData["ErrorSavingHairDresser"] = "Фризъорът не можа да бъде запаметен!";
                return RedirectToAction("AllAdmin");

            }

            else if(status ==EditStatus.FileNotCompletlyCreated)
            {
                TempData["FileNotCreated"] = "Профилна снимка или снимката за сертификата не можа да бъде записана!";
                return RedirectToAction("AllAdmin");

            }
            else if(status==EditStatus.Success)
            {

                TempData["SucsessEditedHairDresser"] = "Фризъорът бъше редактиран успешно!";
                return RedirectToAction("AllAdmin");
            }
            return RedirectToAction("AllAdmin");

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
