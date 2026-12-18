using HairSalon.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HairSalon.Data.Configurations;

public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.HasData(
            new Service
            {
                Id = new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a001"),
                Name = "Подстригване и оформяне на брада",
                Price = 20.00m,
                Details = "Комбинирана услуга с мъжко подстригване и прецизно оформяне на брада."
            },
            new Service
            {
                Id = new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a002"),
                Name = "Мъжко подстригване",
                Price = 15.00m,
                Details = "Мъжко подстригване, съобразено с формата на лицето и желания стил."
            },
            new Service
            {
                Id = new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a003"),
                Name = "Оформяне на брада",
                Price = 8.00m,
                Details = "Контуриране, скъсяване и оформяне на брада."
            },
            new Service
            {
                Id = new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a004"),
                Name = "Кралско бръснене",
                Price = 10.00m,
                Details = "Класическо бръснене с професионална грижа за кожата."
            },
            new Service
            {
                Id = new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a005"),
                Name = "Детско подстригване до 12 години",
                Price = 10.00m,
                Details = "Подстригване за момчета до 12 години."
            },
            new Service
            {
                Id = new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a006"),
                Name = "Топла кърпа",
                Price = 3.00m,
                Details = "Топла кърпа за освежаване и комфорт."
            },
            new Service
            {
                Id = new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a007"),
                Name = "Кола маска за лице, нос и уши",
                Price = 3.00m,
                Details = "Почистване с кола маска на лице, нос и уши."
            },
            new Service
            {
                Id = new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a008"),
                Name = "Оформяне на вежди",
                Price = 3.00m,
                Details = "Прецизно оформяне и почистване на вежди."
            },
            new Service
            {
                Id = new Guid("6a7f68b2-150a-42e5-9fd8-4e51ff52a009"),
                Name = "Мъжко перманентно къдрене",
                Price = 45.00m,
                Details = "Добави текстура, обем и характер към визията си! Създаваме естествени, добре оформени къдрици с индивидуален подход, съобразен с типа коса и желания резултат."
            });
    }
}
