using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Model
{
    public interface ICurrencyCollection
    {
        public ICurrency GetCurrencyByCode(ICurrency argument);

        public void AddCurrency(ICurrency currency);

        public ICurrency[] GetCurrencies();
    }
}
