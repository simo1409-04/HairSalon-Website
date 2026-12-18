using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HairSalon.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeededHairdresserAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "HairDressers",
                columns: new[] { "Id", "AcademicCertificateUrl", "AdditionalInformation", "Name", "ProfilePictureUrl", "UserId" },
                values: new object[] { new Guid("fb2fa003-2297-42ca-9743-38a73f6ab057"), "https://res.cloudinary.com/dxjzqgq3k/image/upload/v1696460919/AcademicCertificates/AcademicCertificate", "С усет към детайла, прецизност и страст към мъжкия стил, Алекс превръща всяко подстригване в индивидуално изживяване. За него добрата визия е комбинация от техника, отношение и внимание към всеки клиент.", "Алекс Лалов", "https://res.cloudinary.com/dxjzqgq3k/image/upload/v1696460919/ProfilePictures/ProfilePicture", new Guid("d1858d1b-7908-4b6d-6a57-08df5c46b879") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "HairDressers",
                keyColumn: "Id",
                keyValue: new Guid("fb2fa003-2297-42ca-9743-38a73f6ab057"));
        }
    }
}
