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
            if (from == null || to == null)
                throw new ArgumentNullException();

            if (from.Factor <= 0 || to.Factor <= 0)
                throw new InvalidOperationException("Przelicznik musi być większy od zera.");

            double amountInPLN = amount * from.ExchangeRate / from.Factor;
            double result = amountInPLN / (to.ExchangeRate / to.Factor);

            return Math.Round(result, 2);
        }

        public string Code { get; set; }
        public string Name { get; set; }

        public double ExchangeRate { get; set; }

        public double Factor { get; set; }
    }
}
