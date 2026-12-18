using System;
using System.Collections.Generic;
using System.Text;

namespace HairSalon.Data.Repository
{
    public abstract class BaseRepository
    {

        protected HairSalonDb Context { get; }

        public BaseRepository(HairSalonDb context)
        {
            this.Context = context;
        }


        protected async Task SaveChangesAsync()
        {
             await this.Context.SaveChangesAsync();
        }

    }
}
