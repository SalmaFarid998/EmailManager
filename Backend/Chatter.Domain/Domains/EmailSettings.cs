using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chatter.Domain.Domains
{
    public class EmailSettings
    {
        public string SmtpServer { get; set; }
        public int SmtpPort { get; set; }
        public string ImapServer { get; set; }
        public int ImapPort { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
