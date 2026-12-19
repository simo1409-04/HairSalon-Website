using System.Security.Claims;
using HairSalon.Data.DTOs.HairDresser;
using HairSalon.Services.Core.Contracts;
using HairSalon.Services.Core.Hairdressers.Enums;
using HairSalon_Website.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NUnit.Framework;

namespace HairSalon.Tests;

[TestFixture]
public class HairdresserProfileTests
{
    private static readonly Guid AccountId = Guid.NewGuid();
    private static readonly Guid ProfileId = Guid.NewGuid();

    [Test]
    public async Task ProfileLoadsDetailsForTheSignedInAccount()
    {
        var service = new ProfileService();
        var controller = CreateController(service);

        var result = await controller.GetHairdresserProfile();

        Assert.That(result, Is.TypeOf<ViewResult>());
        var view = (ViewResult)result;
        Assert.Multiple(() =>
        {
            Assert.That(view.ViewName, Is.EqualTo("Profile"));
            Assert.That(service.LookedUpAccountId, Is.EqualTo(AccountId));
            Assert.That(view.Model, Is.SameAs(service.Profile));
            Assert.That(service.Profile.AcademicCertificateUrl, Is.EqualTo("/images/certificate.png"));
            Assert.That(service.Profile.AdditionalInformation, Is.EqualTo("Дамско и мъжко подстригване."));
            Assert.That(controller.ViewData["EditForm"], Is.Null);
        });
    }

    [Test]
    public async Task ProfileWithoutAHairdresserRecordStillOpens()
    {
        var service = new ProfileService();
        var controller = CreateController(service, accountId: Guid.NewGuid());

        var result = (ViewResult)await controller.GetHairdresserProfile();

        Assert.That(result.ViewName, Is.EqualTo("Profile"));
        Assert.That(result.Model, Is.Null);
    }

    [Test]
    public async Task ProfileWithoutAnAccountIdIsForbidden()
    {
        var service = new ProfileService();
        var controller = CreateController(service);
        controller.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity("test"));

        var result = await controller.GetHairdresserProfile();

        Assert.That(result, Is.TypeOf<ForbidResult>());
        Assert.That(service.LookedUpAccountId, Is.Null);
    }

    [Test]
    public async Task OwnProfileEditUsesTheRouteIdAndKeepsBothUploads()
    {
        var service = new ProfileService();
        var controller = CreateController(service);
        using var portrait = new MemoryStream(new byte[] { 1 });
        using var certificate = new MemoryStream(new byte[] { 2 });
        var edit = new HairdresserEdit
        {
            Id = Guid.NewGuid(),
            Name = "Иван Иванов",
            AdditionalInformation = "Ново описание",
            ProfilePicture = new FormFile(portrait, 0, portrait.Length, "ProfilePicture", "portrait.png"),
            AcademicCertificate = new FormFile(certificate, 0, certificate.Length, "AcademicCertificate", "certificate.png")
        };

        var result = (RedirectToActionResult)await controller.EditConfirm(ProfileId, edit, fromProfile: true);

        Assert.Multiple(() =>
        {
            Assert.That(result.ActionName, Is.EqualTo(nameof(HairdresserController.GetHairdresserProfile)));
            Assert.That(service.SavedProfileId, Is.EqualTo(ProfileId));
            Assert.That(service.SavedEdit, Is.SameAs(edit));
            Assert.That(service.SavedEdit!.Id, Is.EqualTo(ProfileId));
            Assert.That(service.SavedEdit.ProfilePicture?.FileName, Is.EqualTo("portrait.png"));
            Assert.That(service.SavedEdit.AcademicCertificate?.FileName, Is.EqualTo("certificate.png"));
        });
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task HairdresserCannotEditAnotherProfile(bool fromProfile)
    {
        var service = new ProfileService();
        var controller = CreateController(service);

        var result = await controller.EditConfirm(Guid.NewGuid(), new HairdresserEdit(), fromProfile);

        Assert.That(result, Is.TypeOf<NotFoundResult>());
        Assert.That(service.SavedEdit, Is.Null);
    }

    [Test]
    public async Task InvalidEditReturnsTheProfileWithSubmittedFields()
    {
        var service = new ProfileService();
        var controller = CreateController(service);
        var edit = new HairdresserEdit { Name = string.Empty };
        controller.ModelState.AddModelError(nameof(HairdresserEdit.Name), "Въведете име.");

        var result = (ViewResult)await controller.EditConfirm(ProfileId, edit, fromProfile: true);

        Assert.Multiple(() =>
        {
            Assert.That(result.ViewName, Is.EqualTo("Profile"));
            Assert.That(result.Model, Is.SameAs(service.Profile));
            Assert.That(result.ViewData["EditForm"], Is.SameAs(edit));
            Assert.That(service.SavedEdit, Is.Null);
        });
    }

    [Test]
    public async Task InvalidImageFormatReturnsTheOpenEditForm()
    {
        var service = new ProfileService { SaveStatus = EditStatus.WrongFormatError };
        var controller = CreateController(service);
        var edit = new HairdresserEdit { Name = "Иван Иванов" };

        var result = (ViewResult)await controller.EditConfirm(ProfileId, edit, fromProfile: true);

        Assert.That(result.ViewName, Is.EqualTo("Profile"));
        Assert.That(result.ViewData["EditForm"], Is.SameAs(edit));
        Assert.That(controller.TempData["ErrorWrongFormat"], Is.Not.Null);
    }

    [Test]
    public async Task AdminEditFromTheTeamPageReturnsToTheTeam()
    {
        var service = new ProfileService();
        var controller = CreateController(service, role: "Admin");

        var result = (RedirectToActionResult)await controller.EditConfirm(
            ProfileId, new HairdresserEdit { Name = "Иван Иванов" }, fromProfile: false);

        Assert.That(result.ActionName, Is.EqualTo(nameof(HairdresserController.AllAdmin)));
        Assert.That(service.SavedProfileId, Is.EqualTo(ProfileId));
    }

    private static HairdresserController CreateController(
        ProfileService service, Guid? accountId = null, string role = "Hairdresser")
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, (accountId ?? AccountId).ToString()),
            new Claim(ClaimTypes.Role, role)
        };
        var context = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
        return new HairdresserController(service)
        {
            ControllerContext = new ControllerContext { HttpContext = context },
            TempData = new TempDataDictionary(context, new TestTempDataProvider())
        };
    }

    private sealed class ProfileService : IHairdresserService
    {
        public HairdresserDto Profile { get; } = new()
        {
            Id = ProfileId,
            Name = "Иван Иванов",
            ProfilePictureUrl = "/images/portrait.png",
            AcademicCertificateUrl = "/images/certificate.png",
            AdditionalInformation = "Дамско и мъжко подстригване."
        };

        public Guid? LookedUpAccountId { get; private set; }
        public Guid? SavedProfileId { get; private set; }
        public HairdresserEdit? SavedEdit { get; private set; }
        public EditStatus SaveStatus { get; init; } = EditStatus.Success;

        public Task<HairdresserDto?> FindProfileByUserIdAsync(Guid userId)
        {
            LookedUpAccountId = userId;
            return Task.FromResult(userId == AccountId ? Profile : null);
        }

        public Task<EditStatus> EditHairdresserById(Guid id, HairdresserEdit model)
        {
            SavedProfileId = id;
            SavedEdit = model;
            return Task.FromResult(SaveStatus);
        }

        public Task<List<HairdresserDto>> ReadAll() => throw new NotSupportedException();
        public Task<HairDresserStatus> AddHairDresser(HairDresserInputModel model, Guid userId = default) =>
            throw new NotSupportedException();
        public Task<HairdresserEdit?> FindHairdresserById(Guid id) => throw new NotSupportedException();
        public Task<DeleteStatus> Delete(Guid id) => throw new NotSupportedException();
    }

    private sealed class TestTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
