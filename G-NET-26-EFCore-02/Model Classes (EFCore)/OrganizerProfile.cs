using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_EFCore_02.Model_Classes__EFCore_
{
    public class OrganizerProfile
    {
        [Key]
        public int Id { get; set; }
        public string Biography { get; set; }
        public string WebsiteUrl { get; set; }
        public byte[] Logo { get; set; }

        public int OrganizerId { get; set; }
    }
}
