using EF_Core_02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_02.Configurations
{
    public class AttendeeConfiguration : IEntityTypeConfiguration<Attendee>
    {
        public void Configure(EntityTypeBuilder<Attendee> builder)
        {
            builder.ToTable("Attendees");

            builder.HasKey(a => a.AttendeeId);

            builder.Property(a => a.FullName).IsRequired().HasMaxLength(150);
            builder.Property(a => a.Email).IsRequired().HasMaxLength(200);
            builder.Property(a => a.Street).IsRequired().HasMaxLength(150);
            builder.Property(a => a.City).IsRequired().HasMaxLength(100);
            builder.Property(a => a.Country).IsRequired().HasMaxLength(100);

            builder.Property(a => a.PostalCode)
                   .IsRequired()
                   .HasMaxLength(20)
                   .HasColumnName("ZipCode");

            builder.Ignore(a => a.FullAddress);
        }
    }
}
