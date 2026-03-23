using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NeoWatcher.Domain.Entity.NearEarthObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeoWatcher.Infrastructure.EFCore
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<NearEarthObject> NearEarthObjects { get; set; } = null!;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}