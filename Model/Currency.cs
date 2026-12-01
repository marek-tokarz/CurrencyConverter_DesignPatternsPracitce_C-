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
        public double Factor { get; set; }

        public Currency(string code, string name, double exchangeRate, double factor)
        {
            this.Code = code;
            this.Name = name;
            this.ExchangeRate = exchangeRate;
            this.Factor = factor;
        }

        public override bool Equals(object? obj)
        {
            return obj is Currency currency &&
                   Code == currency.Code &&
                   Name == currency.Name &&
                   ExchangeRate == currency.ExchangeRate;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Code, Name, ExchangeRate);
        }

        public override string ToString()
        {
            return this.Code + " " + this.Name + " " + this.ExchangeRate;
        }

    }



}
