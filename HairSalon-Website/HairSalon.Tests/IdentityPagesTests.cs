using HairSalon_Website.Areas.Identity.Pages.Account;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace HairSalon.Tests;

[TestFixture]
public class IdentityPagesTests
{
    [Test]
    public async Task OnlyTheLocalAccountPagesAreRegistered()
    {
        var webAssembly = typeof(LoginModel).Assembly;
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = webAssembly.GetName().Name
        });
        builder.Services.AddRazorPages();
        await using var app = builder.Build();
        app.MapRazorPages();

        var identityPages = ((IEndpointRouteBuilder)app).DataSources
            .SelectMany(source => source.Endpoints)
            .Select(endpoint => endpoint.Metadata.GetMetadata<PageActionDescriptor>())
            .Where(page => page?.AreaName == "Identity")
            .Select(page => page!.ViewEnginePath)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.That(identityPages, Is.EquivalentTo(new[]
        {
            "/Account/AccessDenied",
            "/Account/DeleteHairdresserAccount",
            "/Account/Login",
            "/Account/Logout",
            "/Account/Register"
        }));
    }
}
