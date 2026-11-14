using System;
using System.Collections.Generic;
using System.Linq;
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

        public CurrencyCollectionView(ICurrencyCollection currencyCollection, ComboBox fromBox, ComboBox toBox)
        {
            this.currencyCollection = currencyCollection;
            this.fromBox = fromBox;
            this.toBox = toBox;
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
