using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_Webshop_VDomi.Model
{
    class Ugyfel
    {
        public Ugyfel()
        {
        }

        public Ugyfel(int id, string keresztNev, string vezetekNev, string email, string telefonszam)
        {
            Id = id;
            this.keresztNev = keresztNev;
            this.vezetekNev = vezetekNev;
            this.email = email;
            this.telefonszam = telefonszam;
        }

        public int Id { get; set; }
        public string keresztNev { get; set; }
        public string vezetekNev { get; set; }
        public string email { get; set; }
        public string telefonszam { get; set; }

        public override string ToString()
        {
            return Id + " " + keresztNev + " " + vezetekNev + " " + email + " " + telefonszam;
        }



    }
}
