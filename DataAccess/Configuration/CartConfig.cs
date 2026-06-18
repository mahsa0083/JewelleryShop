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
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {

            builder.HasKey(c => c.Id);


            builder.Property(c => c.Quantity)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(c => c.CreatedAt)
                .IsRequired();

            builder.Property(c => c.cartSatus)
                .IsRequired();


            builder.HasOne(c => c.Customer)
                .WithOne(a=>a.cart)
                
                .OnDelete(DeleteBehavior.Cascade);


            
        }
    }
}
