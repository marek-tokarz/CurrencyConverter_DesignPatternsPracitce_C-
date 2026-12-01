using WinFormsApp1.DataAccess;
using WinFormsApp1.Model;
using WinFormsApp1.Parsing;
using WinFormsApp1.View;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.collection = new CurrencyCollection();
            this.collectionView = new CurrencyCollectionView(collection, comboBox1, comboBox2, textBox1, button1);

            this.Load += Form1_Load;
        }

        ICurrencyCollection collection;
        CurrencyCollectionView collectionView;

        private async void Form1_Load(object sender, EventArgs e)
        {
            IRemoteRepository repo = new NBPRemoteRepository();

            string content = await repo.GetData();
            
            ICurrencyParser parser = new XMLCurrencyParser();
            parser.ParseCurrencies(content, this.collection);

            this.collectionView.ApplyView();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
