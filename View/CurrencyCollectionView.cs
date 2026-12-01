using System;
using System.Collections.Generic;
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
            string ammount = this.amountBox.Text;
            double ammountD = Convert.ToDouble(ammount);
            ICurrency? currencyFrom = (ICurrency?)fromBox.SelectedItem;
            ICurrency? currencyTo = (ICurrency?)toBox.SelectedItem;

            if (currencyFrom == null || currencyTo == null) 
            {
                return;
            }

            MessageBox.Show(ammount + " " + currencyFrom.Code + " = " + ICurrency.Exchange(currencyFrom, currencyTo, ammountD) + " " + currencyTo.Code);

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
