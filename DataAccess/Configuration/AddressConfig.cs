using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Configuration
{
    public class AddressConfig:IEntityTypeConfiguration<Address>
    {
       

        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.AddressCaption)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(a => a.AddressSub)
                .HasMaxLength(100)
                .IsRequired(false); 

          
            builder.HasOne(a => a.customer)
                .WithMany(c => c.addresses) 
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Cascade); 

           
            builder.HasOne(a => a.country)
                .WithMany(a=>a.addresses)
                .HasForeignKey(a => a.CountryId)
                .OnDelete(DeleteBehavior.Restrict); 

        
        }
    }
}
