using HairSalon.Data.DTOs.Service;
using HairSalon.Data.Models;
using HairSalon.Data.Repository.Contracts;
using Microsoft.EntityFrameworkCore;

namespace HairSalon.Data.Repository;

public class ServiceRepository(HairSalonDb context) : BaseRepository(context), IServiceRepository
{
    public Task<List<ServiceView>> GetAllAsync()
        => SalonMapper.ProjectServiceViews(Context.Services).ToListAsync();

    public Task<ServiceView?> FindViewAsync(Guid id)
        => SalonMapper.ProjectServiceViews(Context.Services.Where(service => service.Id == id))
            .FirstOrDefaultAsync();

    public Task<Service?> FindByIdAsync(Guid id)
        => Context.Services.FirstOrDefaultAsync(service => service.Id == id);

    public Task<List<ServiceInReservationCreateDto>> GetForReservationAsync()
        => SalonMapper.ProjectReservationServices(Context.Services).ToListAsync();

    public Task<List<Guid>> GetIdsAsync()
        => Context.Services.Select(service => service.Id).ToListAsync();

    public Task<List<Service>> GetByIdsAsync(List<Guid> ids)
        => Context.Services.Where(service => ids.Contains(service.Id)).ToListAsync();

    public Task<decimal> GetTotalPriceAsync(List<Guid> ids)
        => Context.Services.Where(service => ids.Contains(service.Id)).Select(service => service.Price).SumAsync();

    public void Add(Service service) => Context.Services.Add(service);

    public void Remove(Service service) => Context.Services.Remove(service);
}
