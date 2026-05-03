using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FestmenyBerles
{
    internal class Festmeny
    {
        

        public int Uid { get; set; }
        public int Paintingid { get; set; }
        public DateTime Startdate { get; set; }
        public DateTime Enddate { get; set; }
        public int Daily_price { get; set; }
        public string Artist { get; set; }
        public string Title { get; set; }
        public int Total_price => Daily_price * (Enddate - Startdate).Days;

        public Festmeny()
        {
        }

        public Festmeny(int uid, int paintingid, DateTime startdate, DateTime enddate, int daily_price, string artist, string title)
        {
            Uid = uid;
            Paintingid = paintingid;
            Startdate = startdate;
            Enddate = enddate;
            Daily_price = daily_price;
            Artist = artist;
            Title = title;
        }

        public Festmeny(string sor)
        {
           var adatok = sor.Split(',');
            Uid = int.Parse(adatok[0]);
            Paintingid = int.Parse(adatok[1]);
            Startdate = DateTime.Parse(adatok[2]);
            Enddate = DateTime.Parse(adatok[3]);
            Daily_price = int.Parse(adatok[4]);
            Artist = adatok[5];
            Title = adatok[6];
        }
    }
}
