using HairSalon.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HairSalon.Data.Configurations
{
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
   

        public void Configure(EntityTypeBuilder<Service> builder)
        {
            builder.HasData();
        }
    }
}
