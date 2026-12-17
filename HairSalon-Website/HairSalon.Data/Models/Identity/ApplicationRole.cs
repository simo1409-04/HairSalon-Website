using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace HairSalon.Data.Models.Identity
{
    public class ApplicationRole : IdentityRole<Guid>
    {

        public ApplicationRole()
        {
        }

        public ApplicationRole(string name) : base(name)
        {
        }
    }
}
