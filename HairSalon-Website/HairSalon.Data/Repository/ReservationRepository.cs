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

    public async Task<bool> IsSlotTakenAsync(Guid hairdresserId, DateOnly date, TimeOnly time, Guid? excludedReservationId = null)
    {
        var query = Context.Reservations.Where(reservation =>
            reservation.HairDresserId == hairdresserId &&
            reservation.ReservationDate == date &&
            reservation.ReservationTime == time);

        if (excludedReservationId is Guid id)
        {
            query = query.Where(reservation => reservation.Id != id);
        }

        return await query.AnyAsync();
    }

    public async Task<bool> ExistsAsync(Guid id)
        => await Context.Reservations.AnyAsync(reservation => reservation.Id == id);

    public async Task<Reservation?> FindByIdAsync(Guid id)
        => await Context.Reservations.FirstOrDefaultAsync(reservation => reservation.Id == id);

    public async Task<Reservation?> FindWithServicesAsync(Guid id)
        => await Context.Reservations.Include(reservation => reservation.Services)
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

    public async Task<List<ReservationViewModel>> GetHairdresserReservationsAsync(Guid hairdresserId, DateOnly date)
        => await SalonMapper.ProjectReservationViews(ForHairdresserOnDate(hairdresserId, date)).ToListAsync();

    public async Task<List<EmployeeReservationViewModel>> GetEmployeeReservationsAsync(Guid hairdresserId, DateOnly date)
        => await SalonMapper.ProjectEmployeeReservationViews(ForHairdresserOnDate(hairdresserId, date)).ToListAsync();

    public async Task DeleteBeforeAsync(DateOnly date)
    {
        await Context.Reservations.Where(reservation => reservation.ReservationDate < date).ExecuteDeleteAsync();
    }

    public async Task AddAsync(Reservation reservation)
    {
        Context.Reservations.Add(reservation);
        await SaveChangesAsync();
    }

    public async Task UpdateAsync(
        Reservation reservation,
        ReservationDtoImport model,
        HairDresser? hairdresser,
        List<Service> services,
        decimal totalPrice)
    {
        reservation.ClientName = model.ClientName;
        reservation.ClientPhone = model.ClientPhone;
        reservation.ClientEmail = model.ClientEmail;
        reservation.ReservationDate = model.ReservationDate;
        reservation.ReservationTime = model.ReservationTime;
        reservation.HairDresser = hairdresser;
        reservation.TotalPrice = totalPrice;
        reservation.Services = services;
        await SaveChangesAsync();
    }

    public async Task RemoveAsync(Reservation reservation)
    {
        Context.Reservations.Remove(reservation);
        await SaveChangesAsync();
    }

    private IQueryable<Reservation> ForHairdresserOnDate(Guid hairdresserId, DateOnly date)
        => Context.Reservations.Where(reservation =>
            reservation.HairDresserId == hairdresserId && reservation.ReservationDate == date);
}
