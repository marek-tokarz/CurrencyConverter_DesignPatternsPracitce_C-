using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Windows.Forms;
using WinFormsApp1.Model;

namespace WinFormsApp1.Parsing
{
    public class XMLCurrencyParser : ICurrencyParser
    {
        public void ParseCurrencies(string dataString, ICurrencyCollection destinationCollection)
        {
            try
            {
                XDocument doc = XDocument.Parse(dataString);
                var pozycje = doc.Descendants("pozycja");
                
                foreach(var pozycja in pozycje)
                {
                    string name = pozycja.Elements("nazwa_waluty").First().Value;
                    string code = pozycja.Elements("kod_waluty").First().Value;
                    string connversionFactor_str = pozycja.Elements("przelicznik").First().Value;
                    double connversionFactor = Double.Parse(connversionFactor_str);
                    string exchangeRate_str = pozycja.Elements("kurs_sredni").First().Value;
                    double exchangeRate = Double.Parse(exchangeRate_str);
                    destinationCollection.AddCurrency(new Currency(code, name, exchangeRate, connversionFactor));
                }

            }
            catch (Exception ex)
            {
                // Exception handling
            }
        }
    }
}
