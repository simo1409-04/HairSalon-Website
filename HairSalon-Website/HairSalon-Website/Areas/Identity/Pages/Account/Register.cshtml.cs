// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using HairSalon.Data;
using HairSalon.Data.DTOs;
using HairSalon.Data.DTOs.HairDresser;
using HairSalon.Data.Models.Identity;
using HairSalon.Services.Core.Contracts;
using HairSalon.Services.Core.Hairdressers.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HairSalon_Website.Areas.Identity.Pages.Account;

[Authorize(Roles = "Admin")]
public class RegisterModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHairdresserService _hairdresserService;
    private readonly HairSalonDb _db;
    private readonly ILogger<RegisterModel> _logger;

    public RegisterModel(
        UserManager<ApplicationUser> userManager,
        IHairdresserService hairdresserService,
        HairSalonDb db,
        ILogger<RegisterModel> logger)
    {
        _userManager = userManager;
        _hairdresserService = hairdresserService;
        _db = db;
        _logger = logger;
    }

    [BindProperty]
    public ProfileHairdresserDto Input { get; set; } = default!;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var email = Input.Email.Trim();
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email
        };


        var hairdresserDto = new HairDresserInputModel
        {
            Name = Input.Name,
            AcademicCertificate = Input.AcademicCertificate,
            ProfilePicture = Input.ProfilePicture,
            AdditionalInformation = Input.AdditionalInformation
        };

        const string duplicateEmailMessage = "Имейл адресът вече съществува. Въведете друг имейл адрес.";
        const string savingErrorMessage = "Профилът на фризьора не можа да бъде запазен.";

        try
        {
            await using var transaction = await _db.Database.BeginTransactionAsync();

            var result = await _userManager.CreateAsync(user, Input.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    if (error.Code is nameof(IdentityErrorDescriber.DuplicateEmail)
                        or nameof(IdentityErrorDescriber.DuplicateUserName))
                    {
                        TempData["ErrorEmailExists"] = duplicateEmailMessage;
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }

                return Page();
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "Hairdresser");


            if(!roleResult.Succeeded)
            {
                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return Page();
            }


            var status = await _hairdresserService.AddHairDresser(hairdresserDto, user.Id);
            if (status != HairDresserStatus.Success)
            {
                switch (status)
                {
                    case HairDresserStatus.WrongFormatError:
                        TempData["ErrorWrongFormat"] = "Изображенията трябва да са във формат PNG или JPEG.";
                        break;
                    case HairDresserStatus.EmailAlreadyExists:
                        TempData["ErrorEmailExists"] = duplicateEmailMessage;
                        break;
                    case HairDresserStatus.FileNotCompletlyCreated:
                        TempData["FileNotCreated"] = "Профилната снимка или снимката на сертификата не можа да бъде записана.";
                        break;
                    default:
                        TempData["ErrorSavingHairDresser"] = savingErrorMessage;
                        break;
                }

                return Page();
            }

            await transaction.CommitAsync();
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to register a hairdresser.");
            TempData["ErrorSavingHairDresser"] = savingErrorMessage;
            return Page();
        }

        _logger.LogInformation("Admin created a hairdresser account and profile.");
        TempData["AccountCreated"] = $"Фризьорът {user.UserName} е регистриран успешно.";
        return RedirectToAction("All", "Hairdresser");
    }
}
