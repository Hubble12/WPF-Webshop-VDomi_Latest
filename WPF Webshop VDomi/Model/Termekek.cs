using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_Webshop_VDomi.Model
{
    class Termekek
    {
        public int Id { get; set; }
        public string nev { get; set; }
        public int ar { get; set; }
        public int mennyiseg { get; set; }

        public Termekek()
        {
        }

        public Termekek(int id, string nev, int ar, int mennyiseg)
        {
            Id = id;
            this.nev = nev;
            this.ar = ar;
            this.mennyiseg = mennyiseg;
        }

        public override string ToString()
        {
            return Id + " " + nev + " " + ar + "Ft " + mennyiseg + "db";
        }
    }
}
