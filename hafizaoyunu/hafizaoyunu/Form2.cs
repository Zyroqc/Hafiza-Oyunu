using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hafizaoyunu
{
    public partial class Form2 : Form
    {
        int sayi1;
        int sayi2;
        public Form2(int sayi1,int sayi2)
        {
            InitializeComponent();
            this.sayi1 = sayi1;
            this.sayi2 = sayi2;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (sayi1 > sayi2)
            {
                label1.Text = $"Tebrikler 1.Oyuncu kazandı";
            }
            else if (sayi1 < sayi2)
            {
                label1.Text = $"Tebrikler 2.Oyuncu kazandı";
            }
            else 
            {
                label1.Text = $"Oyun berabere";
            }

            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1= new Form1();
            this.Hide();
            form1.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
