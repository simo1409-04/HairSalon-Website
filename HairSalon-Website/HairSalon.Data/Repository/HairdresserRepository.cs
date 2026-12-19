using HairSalon.Data.DTOs.HairDresser;
using HairSalon.Data.Models;
using HairSalon.Data.Repository.Contracts;
using Microsoft.EntityFrameworkCore;

namespace HairSalon.Data.Repository;

public class HairdresserRepository(HairSalonDb context) : BaseRepository(context), IHairdresserRepository
{
    public async Task<List<HairdresserDto>> GetAllAsync()
        => await SalonMapper.ProjectHairdresserDtos(Context.HairDressers).ToListAsync();

    public async Task<HairdresserEdit?> FindEditModelAsync(Guid id)
        => await SalonMapper.ProjectHairdresserEdits(Context.HairDressers.Where(hairdresser => hairdresser.Id == id))
            .FirstOrDefaultAsync();

    public async Task<HairdresserDto?> FindProfileByUserIdAsync(Guid userId)
        => await SalonMapper.ProjectHairdresserDtos(
                Context.HairDressers.Where(hairdresser => hairdresser.UserId == userId))
            .FirstOrDefaultAsync();

    public async Task<HairDresser?> FindByIdAsync(Guid id)
        => await Context.HairDressers.FirstOrDefaultAsync(hairdresser => hairdresser.Id == id);

    public async Task<HairDresser?> FindWithUserAsync(Guid id)
        => await Context.HairDressers.Include(hairdresser => hairdresser.User)
            .FirstOrDefaultAsync(hairdresser => hairdresser.Id == id);

    public async Task<List<HairDresserReservationCreateDto>> GetForReservationAsync()
        => await SalonMapper.ProjectReservationHairdressers(Context.HairDressers).ToListAsync();

    public async Task<List<Guid>> GetIdsAsync()
        => await Context.HairDressers.Select(hairdresser => hairdresser.Id).ToListAsync();

    public async Task<List<HairdresserViewModel>> GetReservationCountsPerDayAsync()
    {
        var hairdressers = await Context.HairDressers
            .Select(hairdresser => new
            {
                hairdresser.Id,
                hairdresser.Name,
                ReservationDates = hairdresser.Reservations
                    .GroupBy(reservation => reservation.ReservationDate)
                    .Select(group => new { Date = group.Key, Count = group.Count() })
                    .ToList()
            })
            .ToListAsync();

        return hairdressers.Select(hairdresser => new HairdresserViewModel
        {
            Id = hairdresser.Id,
            Name = hairdresser.Name,
            ReservationsCountPerDay = hairdresser.ReservationDates.ToDictionary(day => day.Date, day => day.Count)
        }).ToList();
    }
    public async Task<HairdresserViewModel> GetReservationCountPerDayAsync(Guid id)
    {
        var hairdresser = await Context.HairDressers
            .Where(x => x.UserId == id)
            .Select(hairdresser => new
            {
                hairdresser.Id,
                hairdresser.Name,
                ReservationDates = hairdresser.Reservations
                    .GroupBy(reservation => reservation.ReservationDate)
                    .Select(group => new { Date = group.Key, Count = group.Count() })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (hairdresser != null)
        {
            return new HairdresserViewModel
            {
                Id = hairdresser.Id,
                Name = hairdresser.Name,
                ReservationsCountPerDay = hairdresser.ReservationDates.ToDictionary(day => day.Date, day => day.Count)
            };
        }

        return null;
    }


    public async Task AddAsync(HairDresser hairdresser)
    {
        Context.HairDressers.Add(hairdresser);
        await SaveChangesAsync();
    }

    public async Task UpdateAsync(
        HairDresser hairdresser,
        string name,
        string? additionalInformation,
        string profilePictureUrl,
        string academicCertificateUrl)
    {
        hairdresser.Name = name;
        hairdresser.AdditionalInformation = additionalInformation ?? string.Empty;
        hairdresser.ProfilePictureUrl = profilePictureUrl;
        hairdresser.AcademicCertificateUrl = academicCertificateUrl;
        await SaveChangesAsync();
    }

    public async Task RemoveAsync(HairDresser hairdresser)
    {
        Context.HairDressers.Remove(hairdresser);
        await SaveChangesAsync();
    }




}
