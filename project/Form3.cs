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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace project
{
    public partial class Form3 : Form
    {
        private string gelenIsim, gelenSoyad, gelenHizmet;

        private void onaylaButton_Click(object sender, EventArgs e)
        {

            if (gunComboBox.SelectedItem == null || ayComboBox.SelectedItem == null || saatComboBox.SelectedItem == null)
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }

            int secilenGun = int.Parse(gunComboBox.SelectedItem.ToString());
            string secilenAy = ayComboBox.SelectedItem.ToString();
            string[] saatParcalari = saatComboBox.SelectedItem.ToString().Split(':');
            int saat = int.Parse(saatParcalari[0]);
            int dakika = int.Parse(saatParcalari[1]);

            int ayNumarasi = 0;

            switch (secilenAy)
            {
                case "Ocak": ayNumarasi = 1; break;
                case "Şubat": ayNumarasi = 2; break;
                case "Mart": ayNumarasi = 3; break;
                case "Nisan": ayNumarasi = 4; break;
                case "Mayıs": ayNumarasi = 5; break;
                case "Haziran": ayNumarasi = 6; break;
                case "Temmuz": ayNumarasi = 7; break;
                case "Ağustos": ayNumarasi = 8; break;
                case "Eylül": ayNumarasi = 9; break;
                case "Ekim": ayNumarasi = 10; break;
                case "Kasım": ayNumarasi = 11; break;
                case "Aralık": ayNumarasi = 12; break;
                default:
                    return;
            }

            DateTime secilenTarih;
            try
            {
                secilenTarih = new DateTime(2025, ayNumarasi, secilenGun, saat, dakika, 00);
            }
            catch
            {
                MessageBox.Show("Geçersiz tarih veya saat.");
                return;
            }

            string connectionString = @"Data Source=LAPTOP-HOJ4MBLR\SQLEXPRESS;Initial Catalog=DenemeDb;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sorgu = "SELECT COUNT(*) FROM Randevu WHERE RandevuTime = @RandevuTime";
                SqlCommand cmd = new SqlCommand(sorgu, conn);
                cmd.Parameters.Add("@RandevuTime", SqlDbType.DateTime).Value = secilenTarih;

                int sayi = (int)cmd.ExecuteScalar();
                if (sayi > 0)
                {
                    MessageBox.Show("Bu tarih ve saatte zaten bir randevu mevcut. Lütfen başka bir zaman seçin.");
                    return;
                }

                string insertSorgu = "INSERT INTO Randevu (RandevuTime) VALUES (@RandevuTime)";
                SqlCommand insertCmd = new SqlCommand(insertSorgu, conn);
                insertCmd.Parameters.Add("@RandevuTime", SqlDbType.DateTime).Value = secilenTarih;
                insertCmd.ExecuteNonQuery();

                MessageBox.Show("Randevunuz başarıyla oluşturuldu.");
                this.Close();
            }

        }

        public Form3(string isim, string soyad, string hizmet)
        {
            InitializeComponent();
            gelenIsim = isim;
            gelenSoyad = soyad;
            gelenHizmet = hizmet;


        }

        private void Form3_Load(object sender, EventArgs e)
        {
            kisiLabel.Text = "Sayın " + gelenIsim + " " + gelenSoyad + ", " + gelenHizmet + " için randevu tarih ve saatinizi seçiniz.";

            for (int i = 1; i <= 31; i++)
            {
                gunComboBox.Items.Add(i.ToString());
            }
            ayComboBox.Items.Add("Ocak");
            ayComboBox.Items.Add("Şubat");
            ayComboBox.Items.Add("Mart");
            ayComboBox.Items.Add("Nisan");
            ayComboBox.Items.Add("Mayıs");
            ayComboBox.Items.Add("Haziran");
            ayComboBox.Items.Add("Temmuz");
            ayComboBox.Items.Add("Ağustos");
            ayComboBox.Items.Add("Eylül");
            ayComboBox.Items.Add("Ekim");
            ayComboBox.Items.Add("Kasım");
            ayComboBox.Items.Add("Aralık");
            saatComboBox.Items.Add("9:30");
            saatComboBox.Items.Add("10:30");
            saatComboBox.Items.Add("11:30");
            saatComboBox.Items.Add("12:30");
            saatComboBox.Items.Add("13:30");
            saatComboBox.Items.Add("14:30");
            saatComboBox.Items.Add("15:30");
            saatComboBox.Items.Add("16:30");
            saatComboBox.Items.Add("17:30");




        }
        
        
    }
    } 






