using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using WinFormsApp1.Model;

namespace WinFormsApp1.Parsing
{
    public class XMLCurrencyParser : ICurrencyParser
    {
        public void ParseCurrencies(string dataString, ICurrencyCollection destinationCollection)
        {
            XDocument doc = XDocument.Parse(dataString);

            foreach (var pozycja in doc.Descendants("pozycja"))
            {
                string name = (string)pozycja.Element("nazwa_waluty") ?? "";
                string code = (string)pozycja.Element("kod_waluty") ?? "";

                double factor = double.Parse(
                    (string)pozycja.Element("przelicznik") ?? "1",
                    CultureInfo.InvariantCulture);

                string rateText = ((string)pozycja.Element("kurs_sredni") ?? "")
                    .Replace(',', '.');

                double exchangeRate = double.Parse(
                    rateText,
                    CultureInfo.InvariantCulture);

                destinationCollection.AddCurrency(
                    new Currency(code, name, exchangeRate, factor));
            }
        }
    }
}
