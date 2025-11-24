using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ApplicationDemo.Model;

namespace ApplicationDemo.Data
{
    public class ApplicationDemoContext : DbContext
    {
        public ApplicationDemoContext (DbContextOptions<ApplicationDemoContext> options)
            : base(options)
        {
        }

        public DbSet<ApplicationDemo.Model.User> User { get; set; } = default!;
    }
}
