using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskSessionEFC02.Models;

namespace TaskSessionEFC02.Configuration
{
    internal class PatientConfeguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {

       builder.HasKey(P => P.Id);    
            builder.Property(P => P.Id).UseIdentityColumn(1,1);
            builder.Property(P=>P.Name).HasColumnType("varchar");
                
                
                }
    }
}
