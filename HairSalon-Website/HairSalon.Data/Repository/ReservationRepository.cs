using HairSalon.Data.DTOs.Reservations;
using HairSalon.Data.Models;
using HairSalon.Data.Repository.Contracts;
using Microsoft.EntityFrameworkCore;

namespace HairSalon.Data.Repository;

public class ReservationRepository(HairSalonDb context) : BaseRepository(context), IReservationRepository
{
    public async Task<Dictionary<DateOnly, TimeOnly[]>> GetHairdresserBusySlotsAsync(Guid hairdresserId)
    {
        var slots = await Context.Reservations
            .Where(reservation => reservation.HairDresserId == hairdresserId)
            .Select(reservation => new { reservation.ReservationDate, reservation.ReservationTime })
            .ToListAsync();

        return slots.GroupBy(slot => slot.ReservationDate)
            .ToDictionary(group => group.Key, group => group.Select(slot => slot.ReservationTime).ToArray());
    }

    public Task<bool> IsSlotTakenAsync(Guid hairdresserId, DateOnly date, TimeOnly time, Guid? excludedReservationId = null)
    {
        var query = Context.Reservations.Where(reservation =>
            reservation.HairDresserId == hairdresserId &&
            reservation.ReservationDate == date &&
            reservation.ReservationTime == time);

        if (excludedReservationId is Guid id)
        {
            query = query.Where(reservation => reservation.Id != id);
        }

        return query.AnyAsync();
    }

    public Task<bool> ExistsAsync(Guid id)
        => Context.Reservations.AnyAsync(reservation => reservation.Id == id);

    public Task<Reservation?> FindByIdAsync(Guid id)
        => Context.Reservations.FirstOrDefaultAsync(reservation => reservation.Id == id);

    public Task<Reservation?> FindWithServicesAsync(Guid id)
        => Context.Reservations.Include(reservation => reservation.Services)
            .FirstOrDefaultAsync(reservation => reservation.Id == id);

    public async Task<ReservationDtoImport?> FindEditModelAsync(Guid id)
    {
        var reservation = await FindByIdAsync(id);
        return reservation is null ? null : SalonMapper.ToReservationDtoImport(reservation);
    }

    public async Task<List<Guid>> GetServiceIdsAsync(Guid reservationId)
    {
        var reservation = await FindWithServicesAsync(reservationId);
        return reservation is null ? new List<Guid>() : reservation.Services.Select(service => service.Id).ToList();
    }

    public Task<List<ReservationViewModel>> GetHairdresserReservationsAsync(Guid hairdresserId, DateOnly date)
        => SalonMapper.ProjectReservationViews(ForHairdresserOnDate(hairdresserId, date)).ToListAsync();

    public Task<List<EmployeeReservationViewModel>> GetEmployeeReservationsAsync(Guid hairdresserId, DateOnly date)
        => SalonMapper.ProjectEmployeeReservationViews(ForHairdresserOnDate(hairdresserId, date)).ToListAsync();

    public Task DeleteBeforeAsync(DateOnly date)
        => Context.Reservations.Where(reservation => reservation.ReservationDate < date).ExecuteDeleteAsync();

    public void Add(Reservation reservation) => Context.Reservations.Add(reservation);

    public void Remove(Reservation reservation) => Context.Reservations.Remove(reservation);

    private IQueryable<Reservation> ForHairdresserOnDate(Guid hairdresserId, DateOnly date)
        => Context.Reservations.Where(reservation =>
            reservation.HairDresserId == hairdresserId && reservation.ReservationDate == date);
}
