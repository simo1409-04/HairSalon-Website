using HairSalon.Data;
using HairSalon.Data.DTOs.HairDresser;
using HairSalon.Data.Models;
using HairSalon.Services.Core.Hairdressers.Enums;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace HairSalon.Services.Core.Contracts
{
    public interface IHairdresserService
    {

        public Task<List<HairdresserDto>> ReadAll();
        public Task<HairDresserStatus> AddHairDresser(HairDresserInputModel model, Guid userId = default);

        public Task<HairdresserEdit?> FindHairdresserById(Guid id);
        public Task<HairdresserDto?> FindProfileByUserIdAsync(Guid userId);

        public Task<EditStatus> EditHairdresserById(Guid id, HairdresserEdit model);

        public  Task<DeleteStatus> Delete(Guid id);




    }
}
