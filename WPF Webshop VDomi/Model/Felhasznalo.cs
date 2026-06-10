using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Linq;

namespace WPF_Webshop_VDomi.Model
{
    class Felhasznalo
    {
        public Felhasznalo(int id, string keresztNev, string vezetekNev, string email)
        {
            Id = id;
            this.keresztNev = keresztNev;
            this.vezetekNev = vezetekNev;
            this.email = email;
        }

        public Felhasznalo()
        {
        }

        public int Id { get; set; }
        public string keresztNev { get; set; }
        public string vezetekNev { get; set; }
        public string email { get; set; }


        public override string ToString()
        {
            return Id + " "+ keresztNev + " "+ vezetekNev + " " + email;
        }

    }
}
