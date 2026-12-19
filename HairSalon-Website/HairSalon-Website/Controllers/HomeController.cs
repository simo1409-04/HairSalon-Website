using HairSalon.Data.Models;
using HairSalon.Services.Core.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HairSalon_Website.Controllers
{
    public class HomeController(IServicesService servicesService, IGalleryService galleryService) : Controller
    {
       

        public async Task<IActionResult> Index()
        {

            ViewBag.Services = await servicesService.GetAllServices();
            ViewBag.HomeGallery = galleryService.GetAllHomeGalleryUrls();

           


            return View("Index");
        }
     

       



        [AllowAnonymous]
        [IgnoreAntiforgeryToken]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var statusCode = Response.StatusCode;
            if (statusCode < 400 || statusCode > 599)
            {
                statusCode = StatusCodes.Status404NotFound;
                Response.StatusCode = statusCode;
            }

            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            if (Request.GetTypedHeaders().Accept?.Any(value =>
                    value.Quality.GetValueOrDefault(1) > 0 &&
                    string.Equals(value.MediaType.Value, "application/json", StringComparison.OrdinalIgnoreCase)) == true)
            {
                return Problem(statusCode: statusCode);
            }

            return View("Error", new ErrorViewModel { StatusCode = statusCode, RequestId = requestId });
        }
    }
}
