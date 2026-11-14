using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Model
{
    public class Currency : ICurrency
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public double ExchangeRate { get; set; }

        public Currency(string code, string name, double exchangeRate)
        {
            this.Code = code;
            this.Name = name;
            this.ExchangeRate = exchangeRate;
        }
    }
}
