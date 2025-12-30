using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Manufacturing.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Manufacturing.Data.Data
{
    public class ManufacturingContext : DbContext
    {
        public ManufacturingContext(DbContextOptions<ManufacturingContext> options)
            : base(options) { }

        public DbSet<Machine> Machines => Set<Machine>();
        public DbSet<MachineManufacturer> MachineManufacturers => Set<MachineManufacturer>();
        public DbSet<Location> Locations => Set<Location>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Component> Components => Set<Component>();
        public DbSet<ComponentOperation> ComponentOperations => Set<ComponentOperation>();

        public DbSet<User> Users => Set<User>();
       // public DbSet<RegisterModel> RegisterModels => Set<RegisterModel>();

      //  public DbSet<LoginModel> Loginmodels => Set<LoginModel>();


    }
}
