using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UdilovIA_01_01
{
    public class Food
    {
        public string Name { get; set; }
        public double Count_Belka { get; set; }
        public double Count_Uglevodov { get; set; }

        public Food(string name, double count_belka, double count_uglevodov)
        {
            Name = name;
            Count_Belka = count_belka;
            Count_Uglevodov = count_uglevodov;
        }

        public Food(string name, object value)
        {
            Name = name;
        }

        public double Q()
        {
            return (Count_Uglevodov * 8) + (Count_Belka * 5);
        }

        public  string GetInfo()
        {
            return
             $"Продукт - {Name} \n" +
             $"Кол-во белка - {Count_Belka} \n" +
             $"Кол-во углеводов - {Count_Uglevodov} \n" +
             $"Расчёт - {Q()} \n";
        }
    }
}
