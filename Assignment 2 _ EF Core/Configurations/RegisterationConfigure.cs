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
    public class RegisterationConfigure : IEntityTypeConfiguration<Registeration>
    {
        public void Configure(EntityTypeBuilder<Registeration> builder)
        {
            builder.ToTable("EventRegistrations");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Note)
                  .HasMaxLength(300);

            builder.Property(e => e.RegisterDate);
        }

    }
}
