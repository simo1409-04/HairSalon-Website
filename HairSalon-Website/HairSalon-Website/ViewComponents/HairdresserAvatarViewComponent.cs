using System.Security.Claims;
using HairSalon.Services.Core.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace HairSalon_Website.ViewComponents;

public class HairdresserAvatarViewComponent(IHairdresserService hairdresserService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (!Guid.TryParse(UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Content(string.Empty);
        }

        var profile = await hairdresserService.FindProfileByUserIdAsync(userId);
        return View(profile);
    }
}
