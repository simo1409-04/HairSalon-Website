using HairSalon.Data.DTOs.Service;
using HairSalon.Data.Models;
using HairSalon.Data.Repository.Contracts;
using Microsoft.EntityFrameworkCore;

namespace HairSalon.Data.Repository;

public class ServiceRepository(HairSalonDb context) : BaseRepository(context), IServiceRepository
{
    public async Task<List<ServiceView>> GetAllAsync()
        => await SalonMapper.ProjectServiceViews(Context.Services).ToListAsync();

    public async Task<ServiceView?> FindViewAsync(Guid id)
        => await SalonMapper.ProjectServiceViews(Context.Services.Where(service => service.Id == id))
            .FirstOrDefaultAsync();

    public async Task<Service?> FindByIdAsync(Guid id)
        => await Context.Services.FirstOrDefaultAsync(service => service.Id == id);

    public async Task<List<ServiceInReservationCreateDto>> GetForReservationAsync()
        => await SalonMapper.ProjectReservationServices(Context.Services).ToListAsync();

    public async Task<List<Guid>> GetIdsAsync()
        => await Context.Services.Select(service => service.Id).ToListAsync();

    public async Task<List<Service>> GetByIdsAsync(List<Guid> ids)
        => await Context.Services.Where(service => ids.Contains(service.Id)).ToListAsync();

    public async Task<decimal> GetTotalPriceAsync(List<Guid> ids)
        => await Context.Services.Where(service => ids.Contains(service.Id)).Select(service => service.Price).SumAsync();

    public async Task AddAsync(Service service)
    {
        Context.Services.Add(service);
        await SaveChangesAsync();
    }

    public async Task UpdateAsync(Service service, ServiceView model)
    {
        SalonMapper.UpdateService(model, service);
        await SaveChangesAsync();
    }

    public async Task RemoveAsync(Service service)
    {
        Context.Services.Remove(service);
        await SaveChangesAsync();
    }
}
