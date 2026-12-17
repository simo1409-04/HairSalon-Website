using HairSalon.Data.Models;
using HairSalon.Data.Models.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HairSalon.Data
{
    public class HairSalonDb(DbContextOptions<HairSalonDb> options) : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options)
    {
       

        public DbSet<HairDresser> HairDressers { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Reservation> Reservations { get; set; }


  



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.ApplyConfigurationsFromAssembly(typeof(HairSalonDb).Assembly);



        }

    }
}
