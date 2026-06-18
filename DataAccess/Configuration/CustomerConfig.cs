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
    public class CustomerConfig : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.FName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Lname)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.Phone)
                .IsRequired()
                .HasMaxLength(11); 

            builder.Property(c => c.PostalCode)
                .HasMaxLength(10) 
                .IsRequired(false); 

            builder.Property(c => c.Password)
                .IsRequired()
                .HasMaxLength(500); 

            
            builder.HasMany(c => c.addresses)
                .WithOne(a => a.customer) 
                .HasForeignKey(a => a.CustomerId) 
                .OnDelete(DeleteBehavior.Cascade); 

          
            builder.HasMany(c => c.orders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
