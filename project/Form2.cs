using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace project
{
    public partial class Form2 : Form
    {
        private string gelenHizmet;
        private string gelenIsim;
        private string gelenSoyad;
        private string connectionString = "Data Source=LAPTOP-HOJ4MBLR\\SQLEXPRESS;Initial Catalog=DenemeDb;Integrated Security=True";

        public Form2(string hizmet, string isim, string soyad)
        {
            InitializeComponent();
            gelenHizmet = hizmet;
            gelenIsim = isim;
            gelenSoyad = soyad; 

            // ComboBox seçimi değiştiğinde kontrol etmek için event'i burada tanımlıyoruz
            ürünComboBox.SelectedIndexChanged += ürünComboBox_SelectedIndexChanged;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            hizmetLabel.Text = "Seçilen Hizmet: " + gelenHizmet;

            int serviceId = HizmetAdindanServiceIdBul(gelenHizmet);

            ÜrünleriYükle(serviceId);
        }

        private int HizmetAdindanServiceIdBul(string hizmetAdi)
        {
            switch (hizmetAdi)
            {
                case "Lastik Değişimi": return 1;
                case "Fren Balata Değişimi": return 2;
                case "Yağ Değişimi": return 3;
                case "Şanzıman Bakımı": return 4;
                case "Cam Otomatiği Tamiri": return 5;
                case "Klima Temizliği": return 6;
                case "Boya Koruma": return 7;
                case "Cam Film Uygulaması": return 8;
                default: return -1;
            }
        }

        private void ÜrünleriYükle(int serviceId)
        {
            if (serviceId == -1)
            {
                MessageBox.Show("Geçersiz hizmet seçildi.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sorgu = "SELECT ProductName, ProductPrice, ProductStatus FROM Products WHERE ServiceId = @serviceId";

                    SqlCommand cmd = new SqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@serviceId", serviceId);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string urunAdi = reader["ProductName"].ToString();
                        decimal fiyat = Convert.ToDecimal(reader["ProductPrice"]);
                        bool stokDurumu = Convert.ToBoolean(reader["ProductStatus"]);

                        string gosterilecek = $"{urunAdi} - {fiyat} TL";

                        if (!stokDurumu)
                        {
                            gosterilecek += " (Stokta Yok)";
                        }

                        ürünComboBox.Items.Add(gosterilecek);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası:\n" + ex.Message);
            }
        }

        private void ürünComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ürünComboBox.SelectedItem == null)
                return;

            string secilen = ürünComboBox.SelectedItem.ToString();

            // Seçilen ürün ' (Stokta Yok)' ile bitiyorsa uyarı göster ve seçimi iptal et
            if (secilen.EndsWith(" (Stokta Yok)"))
            {
                MessageBox.Show("Seçtiğiniz ürün stokta yoktur. Lütfen başka bir ürün seçin.");
                ürünComboBox.SelectedIndex = -1; // Seçimi temizle
            }
        }

        private void btnRandevu_Click(object sender, EventArgs e)
        {
            Form3 randevuFormu = new Form3(gelenIsim, gelenSoyad, gelenHizmet); // Randevu ekranı formu
            randevuFormu.Show();              // Yeni formu göster
            this.Hide();                      // Form2'yi gizle 
        }
    }
}


