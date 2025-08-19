using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TaskSessionEFC02.Models;

namespace TaskSessionEFC02.DBContexts
{
    internal class HospitalDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=Hospital01;Trusted_Connection= true;trustservercertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Patient> patients { get; set; }
        public DbSet<Consultant> Consultants { get; set; }
        public DbSet<Drug> Drugs { get; set; }
        public DbSet<Ward> Wards { get; set; }

        public DbSet<Nurse> Nurses { get; set; }

        public DbSet<DrugsBrand> DrugsBrands { get; set; }


    }


}
