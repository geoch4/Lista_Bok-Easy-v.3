using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_Bok_Easy_v._3
{




    public class Bok(string titel, string författare, int yearPublished)//primary constructor...varför?
    {
        public string Titel { get; set; } = titel;
        public string Författare { get; set; } = författare;
        public int YearPublished { get; set; } = yearPublished;

        public override string ToString() => $"{Titel} – {Författare} ({YearPublished})";
    }
}

