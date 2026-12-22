using HairSalon.Data;
using HairSalon.Data.Repository;
using HairSalon.Data.Repository.Contracts;
using HairSalon.Data.Models.Identity;
using HairSalon.Services.Core.Contracts;
using HairSalon.Services.Core.Gallery;
using HairSalon.Services.Core.Hairdressers;
using HairSalon.Services.Core.NewFolder;
using HairSalon.Services.Core.Reservations;
using HairSalon.Services.Core.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));


builder.Services.AddRazorPages();
string connectionString = builder.Configuration.GetConnectionString("DefaultConnectionString") ?? throw new InvalidOperationException("Wrong or missing connection string!");

builder.Services.AddDbContext<HairSalonDb>(options =>
    options.UseSqlServer(connectionString));

builder.Services
    .AddIdentity<ApplicationUser, ApplicationRole>(options =>
    {
        options.Stores.MaxLengthForKeys = 128;
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireUppercase = true; 

        options.Password.RequireLowercase = false;

        options.Password.RequireDigit = true; 

        options.Password.RequireNonAlphanumeric = true; 

        options.Password.RequiredLength = 6; 

        options.Password.RequiredUniqueChars = 1;
    })
    .AddEntityFrameworkStores<HairSalonDb>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});


// Check the account on every authenticated request so deleted employee sessions expire immediately.
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.Zero);

builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddScoped<IServiceRepository, ServiceRepository>();
builder.Services.AddScoped<IHairdresserRepository, HairdresserRepository>();
builder.Services.AddScoped<IServicesService, ServicesService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<ReservationResult>();
builder.Services.AddScoped<IHairdresserService, HairdresserService>();
builder.Services.AddScoped<IGalleryService, GalleryService>();
builder.Services.AddScoped<IEmailService, EmailService>();

var app = builder.Build();
 await InitializeDatabaseAndAdminAsync(app);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/Error");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();


app.MapStaticAssets();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();

static async Task InitializeDatabaseAndAdminAsync(WebApplication app)
{
    const string adminEmail = "lalovaleks1@gmail.com";

    await using var scope = app.Services.CreateAsyncScope();
    var services = scope.ServiceProvider;


    var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        var roleResult = await roleManager.CreateAsync(new ApplicationRole("Admin"));
        if (!roleResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Could not create the Admin role: " +
                string.Join("; ", roleResult.Errors.Select(error => error.Description)));
        }
    }
    if (!await roleManager.RoleExistsAsync("Hairdresser"))
    {
        var roleResult = await roleManager.CreateAsync(new ApplicationRole("Hairdresser"));
        if (!roleResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Could not create the Hairdresser role: " +
                string.Join("; ", roleResult.Errors.Select(error => error.Description)));
        }
    }

    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    if ((await userManager.GetUsersInRoleAsync("Admin")).Count > 0)
    {
        return;
    }

    var db = services.GetRequiredService<HairSalonDb>();
    await using var transaction = await db.Database.BeginTransactionAsync();
    var admin = await userManager.FindByEmailAsync(adminEmail);
    if (admin is null)
    {
        var initialAdminPassword = app.Configuration["InitialAdmin:Password"];
        if (string.IsNullOrWhiteSpace(initialAdminPassword))
        {
            throw new InvalidOperationException(
                "Set the InitialAdmin__Password environment variable to create the initial administrator.");
        }

        admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var userResult = await userManager.CreateAsync(admin, initialAdminPassword);
        if (!userResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Could not create the initial administrator: " +
                string.Join("; ", userResult.Errors.Select(error => error.Description)));
        }
    }
    else if (!string.Equals(admin.UserName, adminEmail, StringComparison.Ordinal))
    {
        var usernameResult = await userManager.SetUserNameAsync(admin, adminEmail);
        if (!usernameResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Could not set the initial administrator username: " +
                string.Join("; ", usernameResult.Errors.Select(error => error.Description)));
        }
    }

    if (!await userManager.IsInRoleAsync(admin, "Admin"))
    {
        var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
        if (!roleResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Could not assign the Admin role: " +
                string.Join("; ", roleResult.Errors.Select(error => error.Description)));
        }
    }

    if (!await db.HairDressers.AnyAsync())
    {
        db.HairDressers.Add(new HairSalon.Data.Models.HairDresser
        {
            Id = Guid.NewGuid(),
            UserId = admin.Id,
            Name = "Алекс Лалов",
            ProfilePictureUrl = "/images/branding/graphite-logo-512.png",
            AcademicCertificateUrl = "/images/branding/graphite-logo-512.png",
            AdditionalInformation = "С усет към детайла, прецизност и страст към мъжкия стил, Алекс превръща всяко подстригване в индивидуално изживяване. За него добрата визия е комбинация от техника, отношение и внимание към всеки клиент."
        });
        await db.SaveChangesAsync();
    }

    await transaction.CommitAsync();
}
