using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HairSalon.Data.Migrations
{
    /// <inheritdoc />
    public partial class seededServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Details", "Name", "Price" },
                values: new object[,]
                {
                    { new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a001"), "Комбинирана услуга с мъжко подстригване и прецизно оформяне на брада.", "Подстригване и оформяне на брада", 20.00m },
                    { new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a002"), "Мъжко подстригване, съобразено с формата на лицето и желания стил.", "Мъжко подстригване", 15.00m },
                    { new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a003"), "Контуриране, скъсяване и оформяне на брада.", "Оформяне на брада", 8.00m },
                    { new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a004"), "Класическо бръснене с професионална грижа за кожата.", "Кралско бръснене", 10.00m },
                    { new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a005"), "Подстригване за момчета до 12 години.", "Детско подстригване до 12 години", 10.00m },
                    { new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a006"), "Топла кърпа за освежаване и комфорт.", "Топла кърпа", 3.00m },
                    { new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a007"), "Почистване с кола маска на лице, нос и уши.", "Кола маска за лице, нос и уши", 3.00m },
                    { new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a008"), "Прецизно оформяне и почистване на вежди.", "Оформяне на вежди", 3.00m },
                    { new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a009"), "Добави текстура, обем и характер към визията си! Създаваме естествени, добре оформени къдрици с индивидуален подход, съобразен с типа коса и желания резултат.", "Мъжко перманентно къдрене", 45.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a001"));

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a002"));

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a003"));

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a004"));

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a005"));

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a006"));

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a007"));

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a008"));

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a009"));
        }
    }
}
