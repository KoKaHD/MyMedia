using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity
{
    public class JwtConfig
    {
        public string Secret { get; set; } = "super-secret-key-at-least-32-characters-long";
        public string Issuer { get; set; } = "MyMEDIA";
        public string Audience { get; set; } = "MyMEDIA-Users";
        public int ExpirationInMinutes { get; set; } = 60;
    }
}
