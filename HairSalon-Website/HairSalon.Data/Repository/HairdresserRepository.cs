using HairSalon.Data.DTOs.HairDresser;
using HairSalon.Data.Models;
using HairSalon.Data.Repository.Contracts;
using Microsoft.EntityFrameworkCore;

namespace HairSalon.Data.Repository;

public class HairdresserRepository(HairSalonDb context) : BaseRepository(context), IHairdresserRepository
{
    public Task<List<HairdresserDto>> GetAllAsync()
        => SalonMapper.ProjectHairdresserDtos(Context.HairDressers).ToListAsync();

    public Task<HairdresserEdit?> FindEditModelAsync(Guid id)
        => SalonMapper.ProjectHairdresserEdits(Context.HairDressers.Where(hairdresser => hairdresser.Id == id))
            .FirstOrDefaultAsync();

    public Task<HairDresser?> FindByIdAsync(Guid id)
        => Context.HairDressers.FirstOrDefaultAsync(hairdresser => hairdresser.Id == id);

    public Task<HairDresser?> FindWithUserAsync(Guid id)
        => Context.HairDressers.Include(hairdresser => hairdresser.User)
            .FirstOrDefaultAsync(hairdresser => hairdresser.Id == id);

    public Task<List<HairDresserReservationCreateDto>> GetForReservationAsync()
        => SalonMapper.ProjectReservationHairdressers(Context.HairDressers).ToListAsync();

    public Task<List<Guid>> GetIdsAsync()
        => Context.HairDressers.Select(hairdresser => hairdresser.Id).ToListAsync();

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

    public void Add(HairDresser hairdresser) => Context.HairDressers.Add(hairdresser);

    public void Remove(HairDresser hairdresser) => Context.HairDressers.Remove(hairdresser);
}
