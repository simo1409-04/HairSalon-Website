using HairSalon.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HairSalon.Data.Configurations
{
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {

        

    
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.HasData();
            builder.HasIndex(x => new
            {
                x.HairDresserId,
                x.ReservationDate,
                x.ReservationTime
            })
.IsUnique();

        }

    }
}
