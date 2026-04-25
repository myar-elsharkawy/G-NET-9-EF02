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
    internal class EventConfigure : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.ToTable("Events");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Title)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(e => e.Desrcipition)
                  .IsRequired()
                  .HasMaxLength(200);

            builder.Property(e => e.StartDate)
                  .IsRequired();

            builder.Property(e => e.MaxNoAttendes)
                  .IsRequired();

        }
    }
}
