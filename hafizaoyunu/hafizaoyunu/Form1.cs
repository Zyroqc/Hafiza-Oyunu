using hafizaoyunu.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hafizaoyunu
{
    public partial class Form1 : Form
    {
        Button[] btn= new Button[40];
        public int sure = 5;
        Oyun oyn = new Oyun();
        Oyuncu oync1;
        Oyuncu oync2;
        public int resimGostermeSuresi = 2;
        public int bitimsayaci = 0;
        

        List<Button> silinecekbtn;
        List<int> esler;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            esler= new List<int>();
            timer1.Start();

            int sayac = 0;
            oync1=new Oyuncu();
            oync2 =new Oyuncu();
            silinecekbtn = new List<Button>();
            


            oyn.resimSirasi();
            label1.Text = $"Süre:{sure}";

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    btn[sayac] = new Button();

                    btn[sayac].Location = new Point(24 + (j * 130), 30 + (i * 130));
                    btn[sayac].Size = new Size(120, 120);
                    btn[sayac].TabIndex = sayac;

                    btn[sayac].Text = "";
                    btn[sayac].UseVisualStyleBackColor = true;
                    btn[sayac].Name = $"button{sayac + 1}";
                    btn[sayac].Click += new EventHandler(button_Click);
                    this.Controls.Add(btn[sayac]);
                    sayac++;
                }

            }
            butonllaraResimata();


        }
        private void butonllaraResimata()
        {
            for (int i = 0; i < 40; i++)
            {

                try
                {
                    btn[i].Image = Image.FromFile($"C:\\Users\\Administrator\\Desktop\\c#\\hafizaoyunu\\hafizaoyunu\\resimler\\{oyn.resimnum[i]}.PNG");
                    btn[i].Tag = oyn.resimnum[i];
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Resim yüklenemedi: " + ex.Message);
                }
            }

        }
        public void butonlariSiyahYap()
        {
            for (int i = 0; i < 40; i++)
            {

                try
                {
                    btn[i].Image = Image.FromFile($"C:\\Users\\Administrator\\Desktop\\c#\\hafizaoyunu\\hafizaoyunu\\resimler\\siyah.jpg");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Resim yüklenemedi: " + ex.Message);
                }
            }
        }

        private void button_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int es = (int)btn.Tag;

            if (silinecekbtn.Contains(btn))
            {
                return;
            }
                
            timer1.Start();


            btn.Image = Image.FromFile($"C:\\Users\\Administrator\\Desktop\\c#\\hafizaoyunu\\hafizaoyunu\\resimler\\{es}.PNG");

            silinecekbtn.Add(btn);
            esler.Add(es);

            if (esler.Count == 2)
            {
                timer1.Stop();
                sure = 5;
                timer2.Start();
            }
        }


        private void timer1_Tick_1(object sender, EventArgs e)
        {
            sure--;
            label1.Visible=true;

            label1.Text = $"Süre:{sure}";
            if (sure == 0)
            {
                timer1.Stop();
                butonlariSiyahYap();
                esler.Clear();
                silinecekbtn.Clear();

                sure = 5;
                label1.Visible = false;
                if (oyuncu1lbl.BackColor == Color.Yellow)
                {
                    oyuncu1lbl.BackColor = Color.White;
                    oyuncu2lbl.BackColor = Color.Yellow;
                }
                else if (oyuncu2lbl.BackColor == Color.Yellow)
                {
                    oyuncu2lbl.BackColor = Color.White;
                    oyuncu1lbl.BackColor = Color.Yellow;
                }
                else 
                {
                    oyuncu1lbl.BackColor = Color.Yellow;
                }

            }
        }
        public void oyunusonlandirma()
        {
            Form2 frm = new Form2(oync1.sayac,oync2.sayac);
            this.Hide();
            frm.ShowDialog();
            


        }


        private void timer2_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < 40; i++)
            {
                btn[i].Enabled = false;

            }

            resimGostermeSuresi--;

            if (resimGostermeSuresi == 0)
            {
                timer2.Stop();
                resimGostermeSuresi = 2;
                butonlariSiyahYap();
                for (int i = 0; i < 40; i++)
                {
                    btn[i].Enabled = true;

                }

                if (esler.Count == 2 && silinecekbtn.Count == 2)
                {
                    if (esler[0] == esler[1])
                    {
                        foreach (var item in silinecekbtn)
                        {
                            item.Visible = false;
                        }

                        if (oyuncu1lbl.BackColor == Color.Yellow)
                        {
                            oync1.sayac++;
                            oyuncu1lbl.Text = $"1.Oyuncu:{oync1.sayac}";
                        }
                        else
                        {
                            oync2.sayac++;
                            oyuncu2lbl.Text = $"2.Oyuncu:{oync2.sayac}";
                        }
                        bitimsayaci++;
                        if (oync1.sayac==11 || oync2.sayac==11 ||bitimsayaci ==20 )
                        {
                            oyunusonlandirma();
                        }


                    }
                    else
                    {

                        if (oyuncu1lbl.BackColor == Color.Yellow)
                        {
                            oyuncu1lbl.BackColor = Color.White;
                            oyuncu2lbl.BackColor = Color.Yellow;
                        }
                        else
                        {
                            oyuncu2lbl.BackColor = Color.White;
                            oyuncu1lbl.BackColor = Color.Yellow;
                        }
                    }

                    esler.Clear();
                    silinecekbtn.Clear();

                    sure = 5;
                    label1.Visible = false;

                }
            }
        }

    }
}
