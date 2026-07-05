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
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.HasMany(e => e.Sessions)
                   .WithOne(e => e.ParentEvent)
                   .HasForeignKey(e => e.ParentEventId);
            builder.Property<DateTime>("CreatedDate");
            builder.Property<DateTime>("LastModified");
        }
    }
}
