using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Model;

namespace WinFormsApp1.View
{
    public class CurrencyCollectionView
    {
        ICurrencyCollection currencyCollection;

        ComboBox fromBox;
        ComboBox toBox;
        TextBox amountBox; 
        Button applyButton;

        public CurrencyCollectionView(ICurrencyCollection currencyCollection, ComboBox fromBox, ComboBox toBox, TextBox amountBox, Button applyButton)
        {
            this.currencyCollection = currencyCollection;
            this.fromBox = fromBox;
            this.toBox = toBox;
            this.amountBox = amountBox;
            this.applyButton = applyButton;
            this.applyButton.Click += ApplyButtonCommand;
        }

        public void ApplyButtonCommand(object sender, EventArgs e)
        {
            string amountText = this.amountBox.Text.Trim();

            // Akceptuj przecinek jako separator dziesiętny, ale nie kropkę.
            if (amountText.Contains('.') ||
                !double.TryParse(
                    amountText,
                    NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.GetCultureInfo("pl-PL"),
                    out double amount) ||
                double.IsNaN(amount) ||
                double.IsInfinity(amount) ||
                amount <= 0)
            {
                MessageBox.Show(
                    "Wpisz poprawną kwotę większą od zera, np. 100 lub 100,1.",
                    "Nieprawidłowa kwota",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                this.amountBox.Focus();
                this.amountBox.SelectAll();
                return;
            }

            ICurrency? currencyFrom = (ICurrency?)fromBox.SelectedItem;
            ICurrency? currencyTo = (ICurrency?)toBox.SelectedItem;

            if (currencyFrom == null || currencyTo == null)
            {
                MessageBox.Show(
                    "Wybierz walutę źródłową i docelową.",
                    "Brak wybranej waluty",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            double result = ICurrency.Exchange(currencyFrom, currencyTo, amount);

            MessageBox.Show(
                $"{amount} {currencyFrom.Code} = {result} {currencyTo.Code}");
        }

        public void ApplyView()
        {
            ICurrency[] arr = this.currencyCollection.GetCurrencies();
            fromBox.Items.Clear();
            toBox.Items.Clear();
            for (int i = 0; i < arr.Length; i++)
            {
                fromBox.Items.Add(arr[i]);
                toBox.Items.Add(arr[i]);
            }
        }
    }
}
