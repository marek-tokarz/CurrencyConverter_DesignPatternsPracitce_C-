namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support.
        /// Do not modify the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            textBox1 = new TextBox();
            button1 = new Button();

            labelWalutaZrodlowa = new Label();
            labelWalutaDocelowa = new Label();
            labelWynik = new Label();

            SuspendLayout();

            // labelWalutaZrodlowa
            labelWalutaZrodlowa.AutoSize = true;
            labelWalutaZrodlowa.ForeColor = Color.RoyalBlue;
            labelWalutaZrodlowa.Location = new Point(67, 10);
            labelWalutaZrodlowa.Name = "labelWalutaZrodlowa";
            labelWalutaZrodlowa.Text = "Waluta źródłowa";
            labelWalutaZrodlowa.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelWalutaZrodlowa.Location = new Point(30, 25);

            // labelWalutaDocelowa
            labelWalutaDocelowa.AutoSize = true;
            labelWalutaDocelowa.ForeColor = Color.SeaGreen;
            labelWalutaDocelowa.Location = new Point(300, 25);
            labelWalutaDocelowa.Name = "labelWalutaDocelowa";
            labelWalutaDocelowa.Text = "Waluta docelowa";
            labelWalutaDocelowa.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            // labelWynik
            labelWynik.AutoSize = true;
            labelWynik.ForeColor = Color.DarkOrange;
            labelWynik.Location = new Point(570, 25);
            labelWynik.Name = "labelWynik";
            labelWynik.Text = "Ilość waluty źródłowej";
            labelWynik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            // comboBox1
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(30, 75);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(212, 38);
            comboBox1.TabIndex = 0;

            // comboBox2
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(300, 75);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(212, 38);
            comboBox2.TabIndex = 1;

            // textBox1
            textBox1.Location = new Point(570, 65);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(175, 35);
            textBox1.TabIndex = 2;

            // button1
            button1.Location = new Point(930, 60);
            button1.Name = "button1";
            button1.Size = new Size(131, 40);
            button1.TabIndex = 3;
            button1.Text = "Przelicz";
            button1.UseVisualStyleBackColor = true;

            // Form1
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 115);

            Controls.Add(labelWalutaZrodlowa);
            Controls.Add(labelWalutaDocelowa);
            Controls.Add(labelWynik);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);

            Name = "Form1";
            Text = "Kalkulator Walut";

            this.ClientSize = new Size(1050, 140);

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private TextBox textBox1;
        private Button button1;

        private Label labelWalutaZrodlowa;
        private Label labelWalutaDocelowa;
        private Label labelWynik;
    }
}
