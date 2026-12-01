using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Model;

namespace WinFormsApp1.Parsing
{
    internal interface ICurrencyParser
    {
        public void ParseCurrencies(string dataString, ICurrencyCollection destinationCollection);
    }
}
