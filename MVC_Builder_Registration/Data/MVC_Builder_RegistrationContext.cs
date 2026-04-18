using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MVC_Builder_Registration.Models;

namespace MVC_Builder_Registration.Data
{
    public class MVC_Builder_RegistrationContext : DbContext
    {
        public MVC_Builder_RegistrationContext (DbContextOptions<MVC_Builder_RegistrationContext> options)
            : base(options)
        {
        }

        public DbSet<MVC_Builder_Registration.Models.Registration> Registration { get; set; } = default!;
    }
}
