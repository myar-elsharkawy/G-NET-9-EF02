using Assignment_2___EF_Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2___EF_Core.Configurations
{
    public class AttendeeConfigure : IEntityTypeConfiguration<Attendes>
    {
        public void Configure(EntityTypeBuilder<Attendes> builder)
        {
            builder.ToTable("Attendes");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(e => e.Email)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(e => e.Street)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(e => e.City)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(e => e.Country)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(e => e.PostalCode)
                  .IsRequired();
        }
    }
}
