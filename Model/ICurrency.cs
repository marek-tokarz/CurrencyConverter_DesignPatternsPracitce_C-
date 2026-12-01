using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Model
{
    public interface ICurrency
    {
        public static double Exchange(ICurrency from, ICurrency to, double amount)
        {
            return amount * from.ExchangeRate / to.ExchangeRate; 
        }

        public string Code { get; set; }
        public string Name { get; set; }

        public double ExchangeRate { get; set; }

        public double Factor { get; set; }
    }
}
