using HairSalon.Data.Repository;
using HairSalon.Data.Repository.Contracts;
using HairSalon.Data.DTOs.Service;
using HairSalon.Data.Models;
using HairSalon.Services.Core.Contracts;

namespace HairSalon.Services.Core.Services
{
    public class ServicesService(IServiceRepository serviceRepository) : IServicesService
    {
        public async Task<List<ServiceView>> GetAllServices()
            => await serviceRepository.GetAllAsync();

        public async Task CreateService(ServiceView service)
        {
            Service serviceForDb = SalonMapper.ToNewService(service);

            serviceRepository.Add(serviceForDb);

            await serviceRepository.SaveChangesAsync();

        }

        public async Task<ServiceView?> EditService(Guid id)
            => await serviceRepository.FindViewAsync(id);

        public async Task<Service> EditAndSaveService(Guid id, ServiceView model)
        {
            Service ServiceForEditInDb = await serviceRepository.FindByIdAsync(id);

            if(ServiceForEditInDb==null)
            {

                return null;

            }
            SalonMapper.UpdateService(model, ServiceForEditInDb);



            await serviceRepository.SaveChangesAsync();

            return ServiceForEditInDb;


        }

        public async Task<bool> DeleteService(Guid id)
        {
            Service? ServiceForEditInDb = await serviceRepository.FindByIdAsync(id);

            bool isDeleted = false;

            if(ServiceForEditInDb==null)
            {

                return isDeleted;

            }

            try
            {
                serviceRepository.Remove(ServiceForEditInDb);

                await serviceRepository.SaveChangesAsync();
                isDeleted = true;
                return isDeleted;

            }




            catch (Exception ex)
            {
                return isDeleted;

            }



        }
    }
}
