using HairSalon.Data.DTOs.Service;
using HairSalon.Data.Models;

namespace HairSalon.Data.Repository.Contracts;

public interface IServiceRepository
{
    Task<List<ServiceView>> GetAllAsync();
    Task<ServiceView?> FindViewAsync(Guid id);
    Task<Service?> FindByIdAsync(Guid id);
    Task<List<ServiceInReservationCreateDto>> GetForReservationAsync();
    Task<List<Guid>> GetIdsAsync();
    Task<List<Service>> GetByIdsAsync(List<Guid> ids);
    Task<decimal> GetTotalPriceAsync(List<Guid> ids);
    Task AddAsync(Service service);
    Task UpdateAsync(Service service, ServiceView model);
    Task RemoveAsync(Service service);
}
