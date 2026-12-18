using HairSalon.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static HairSalon.Data.Common.ValidationConstants;

namespace HairSalon.Data.Configurations
{
    public class HairDresserConfiguration: IEntityTypeConfiguration<HairDresser>
    {
    



       
        private HairDresser hairDresserAdmin = new HairDresser()
        {
            Id = Guid.Parse("fb2fa003-2297-42ca-9743-38a73f6ab057"),
            Name = "Алекс Лалов",
            AcademicCertificateUrl = "https://res.cloudinary.com/dxjzqgq3k/image/upload/v1696460919/AcademicCertificates/AcademicCertificate",
            ProfilePictureUrl = "https://res.cloudinary.com/dxjzqgq3k/image/upload/v1696460919/ProfilePictures/ProfilePicture",
            AdditionalInformation = "С усет към детайла, прецизност и страст към мъжкия стил, Алекс превръща всяко подстригване в индивидуално изживяване. За него добрата визия е комбинация от техника, отношение и внимание към всеки клиент.",
            UserId = Guid.Parse("D1858D1B-7908-4B6D-6A57-08DF5C46B879")
        };


        public void Configure(EntityTypeBuilder<HairDresser> builder)
        {

            builder.HasData(hairDresserAdmin);

        }
    }
}
