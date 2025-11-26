using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace UdilovIA_01_01
{
    internal class Products : Food
    {
        public double Dop_P { get; set; }

        public Products(string name, double count_belka, double count_uglevodov, double dop_P) : base(name, count_belka, count_uglevodov)
        {
            Dop_P = dop_P;
        }

        public double Qp()
        {
            double baseQ = base.Q();

            if (Dop_P >= 0 && Dop_P <=20)
            {
                return baseQ * 1.2 + Dop_P * 9;

            } else if (Dop_P > 20)
            {
                return baseQ * 1.5 + Dop_P * 10;

            } else
            {
                return 1;
            }
        }
        public string GetInfo()
        {
            return
            $"Продукт - {Name} \n" +
            $"Кол-во белка - {Count_Belka} г \n" +
            $"Кол-во углеводов - {Count_Uglevodov} г \n" +
            $"Расчёт(Qp) - {Qp()}\n";
        }
    }
}
