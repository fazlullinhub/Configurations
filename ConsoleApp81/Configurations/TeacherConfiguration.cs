using ConsoleApp81.OnlineCourses;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp81.Configurations
{
    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Teacher> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.FullName).IsRequired().HasMaxLength(100);

            builder.Property(t => t.PhoneNumber).IsRequired();

            builder.Property(t => t.Email).IsRequired();

            builder.HasKey(t => t.CourseId);
        }
    }
}
