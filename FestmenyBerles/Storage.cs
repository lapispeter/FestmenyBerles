using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FestmenyBerles
{
    internal class Storage
    {
        public static List<Festmeny> Beolvasas()
        {
            var festmenyek = new List<Festmeny>();

            var sorok = File.ReadAllLines("festmeny_berlesek_2024.csv").Skip(1);

            foreach (var sor in sorok)
            {
                festmenyek.Add(new Festmeny(sor));

            }

            return festmenyek;
        }
    }
}