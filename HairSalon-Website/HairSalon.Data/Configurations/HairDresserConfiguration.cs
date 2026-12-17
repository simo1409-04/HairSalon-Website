using HairSalon.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HairSalon.Data.Configurations
{
    public class HairDresserConfiguration: IEntityTypeConfiguration<HairDresser>
    {




        public void Configure(EntityTypeBuilder<HairDresser> builder)
        {

            builder.HasData();

        }
    }
}
