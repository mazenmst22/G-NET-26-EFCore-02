using G_NET_26_EFCore_02.Model_Classes__EFCore_;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_EFCore_02.Configurations
{
    public class RegistrationConfiguration : IEntityTypeConfiguration<Register>
    {
        public void Configure(EntityTypeBuilder<Register> builder)
        {
            builder.HasKey(a => a.RegisterId);
            builder.Property(a => a.AttendeeId).IsRequired();
            builder.Property(a => a.Note).HasMaxLength(200);
        }
    }
}
