using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Model
{
    public class CurrencyCollection : ICurrencyCollection   
    {
        Dictionary<string, ICurrency> dict;

        public CurrencyCollection()
        {
            this.dict = new Dictionary<string, ICurrency>();
            this.dict.Add("PLN", new Currency("PLN", "złoty polski", 1,1));
        }

        public void AddCurrency(ICurrency currency)
        {
            if (!dict.TryAdd(currency.Code, currency)) dict[currency.Code] = currency;
        }

        public ICurrency[] GetCurrencies()
        {
            return dict.Values.ToArray();
        }

        public ICurrency GetCurrencyByCode(ICurrency argument)
        {
            return dict[argument.Code];
        }
    }
}
