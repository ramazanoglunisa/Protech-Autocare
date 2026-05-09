using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace project
{
    public partial class Form1: Form
    {
        List<Kayıt> müşteriListesi = new List<Kayıt>();
        // SQL bağlantı cümlesi
        string connectionString = "Data Source=LAPTOP-HOJ4MBLR\\SQLEXPRESS;Initial Catalog=DenemeDb;Integrated Security=True";
        public  Form1()
        {
            InitializeComponent();
            hizmetComboBox.Items.Add("Lastik Değişimi");
            hizmetComboBox.Items.Add("Fren Balata Değişimi");
            hizmetComboBox.Items.Add("Yağ Değişimi");
            hizmetComboBox.Items.Add("Şanzıman Bakımı");
            hizmetComboBox.Items.Add("Cam Otomatiği Tamiri");
            hizmetComboBox.Items.Add("Klima Temizliği");
            hizmetComboBox.Items.Add("Boya Koruma");
            hizmetComboBox.Items.Add("Cam Film Uygulaması");
        }

      

        public void button1_Click(object sender, EventArgs e)
        {
            Kayıt yeniKayıt = new Kayıt();

            yeniKayıt.isim = adBox.Text;
            yeniKayıt.soyad = soyadBox.Text;
            yeniKayıt.telno = telnoBox.Text;
            yeniKayıt.marka = markaBox.Text;
            //Yıl değişkenini int olarak aldığımız için çevrim işlemi yapılmalı
            if (int.TryParse(yılBox.Text, out int yil))
            {
                yeniKayıt.yıl = yil;
            }
            else
            {
                MessageBox.Show("Yıl alanına geçerli bir sayı giriniz.");
                return;
            }
            yeniKayıt.hizmet = hizmetComboBox.SelectedItem?.ToString();
            müşteriListesi.Add(yeniKayıt);

            string secilenHizmet = hizmetComboBox.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(secilenHizmet))
            {
                Form2 form2 = new Form2(secilenHizmet, adBox.Text, soyadBox.Text); // hizmeti gönderiyoruz
                form2.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Lütfen bir hizmet seçin.");
            }

        }
    }
}
