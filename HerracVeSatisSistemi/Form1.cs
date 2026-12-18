using System;
using System.Drawing;
using System.Windows.Forms;

namespace HerracVeSatisSistemi
{
    public partial class Form1 : Form
    {
        int enYuksekMebleg = 5000;
        string liderIstifadeci = "Yoxdur";
        int qalanSaniye = 60;
        bool herracAktivdir = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Random r = new Random();
            int kod = r.Next(100, 999);
            txtAuctionCode.Text = "AUC-" + kod.ToString();

            cmbProducts.SelectedIndex = 0;
            txtStartPrice.Text = "5000";
            txtCurrentBid.Text = "5000 AZN";

            // ToolTip tənzimləmələri
            toolTip1.Active = true;
            toolTip1.ToolTipTitle = "Məlumat";
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            toolTip1.IsBalloon = true;
            toolTip1.SetToolTip(txtBidderName, "İştirakçı kodunu daxil edin (Məs: EMP-245)");
            toolTip1.SetToolTip(txtNewBidAmount, "Hazırkı qiymətdən yüksək məbləğ yazın");

            // Cədvəldə yazıların kəsilməməsi (...) üçün sütun genişlikləri
            dataGridView1.Columns[0].FillWeight = 85;  // Hərrac Kodu
            dataGridView1.Columns[1].FillWeight = 85;  // Məhsul Adı
            dataGridView1.Columns[2].FillWeight = 80;  // İştirakçı
            dataGridView1.Columns[3].FillWeight = 110; // Təklif Qiyməti
            dataGridView1.Columns[4].FillWeight = 140; // Status
        }

        private void cmbProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedIndex == 0)
            {
                enYuksekMebleg = 5000;
            }
            else if (cmbProducts.SelectedIndex == 1)
            {
                enYuksekMebleg = 35000;
            }
            else if (cmbProducts.SelectedIndex == 2)
            {
                enYuksekMebleg = 6000;
            }

            liderIstifadeci = "Yoxdur";
            txtStartPrice.Text = enYuksekMebleg.ToString();
            txtCurrentBid.Text = enYuksekMebleg.ToString() + " AZN";
        }

        private void btnStartAuction_Click(object sender, EventArgs e)
        {
            // Hər yeni hərrac başlayanda unikal yeni kod generasiya olunur
            Random r = new Random();
            txtAuctionCode.Text = "AUC-" + r.Next(100, 999).ToString();

            qalanSaniye = 60;
            herracAktivdir = true;
            lblTimerDisplay.Text = "⏱ Qalan Vaxt: 01:00";
            timer1.Start();
            MessageBox.Show("Canlı hərrac başladı! Vaxt: 60 saniyə.", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (qalanSaniye > 0)
            {
                qalanSaniye--;
                int deq = qalanSaniye / 60;
                int san = qalanSaniye % 60;
                lblTimerDisplay.Text = $"⏱ Qalan Vaxt: {deq:D2}:{san:D2}";
            }
            else
            {
                timer1.Stop();
                herracAktivdir = false;
                lblTimerDisplay.Text = "⏱ VAXT BİTDİ!";
                HerraciYekunlasdir();
            }
        }

        private void btnAddBid_Click(object sender, EventArgs e)
        {
            if (herracAktivdir == false)
            {
                MessageBox.Show("Əvvəlcə 'BAŞLAT' düyməsinə basıb hərracı başladın!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtBidderName.Text))
            {
                errorProvider1.SetError(txtBidderName, "İştirakçı kodunu daxil edin!");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            if (string.IsNullOrEmpty(txtNewBidAmount.Text))
            {
                errorProvider1.SetError(txtNewBidAmount, "Məbləğ daxil edin!");
                return;
            }
            else
            {
                errorProvider1.Clear();
            }

            int yeniTeklif;
            if (int.TryParse(txtNewBidAmount.Text, out yeniTeklif))
            {
                if (yeniTeklif > enYuksekMebleg)
                {
                    enYuksekMebleg = yeniTeklif;
                    liderIstifadeci = txtBidderName.Text;
                    txtCurrentBid.Text = enYuksekMebleg.ToString() + " AZN";

                    string mehsulKodu = cmbProducts.Text.Substring(0, 7);

                    // Köhnə lider sətrin statusunu adi edirik
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        if (dataGridView1.Rows[i].Cells[4].Value.ToString() == "👑 LİDER TƏKLİF")
                        {
                            dataGridView1.Rows[i].Cells[4].Value = "Aktiv Təklif";
                            dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.White;
                            dataGridView1.Rows[i].DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
                        }
                    }

                    // Ən yüksək məbləğ verəni cədvəlin ən yuxarı sətrinə (0-cı indeksə) əlavə edirik
                    dataGridView1.Rows.Insert(0,
                        txtAuctionCode.Text,
                        mehsulKodu,
                        liderIstifadeci,
                        enYuksekMebleg.ToString() + " AZN",
                        "👑 LİDER TƏKLİF"
                    );

                    dataGridView1.Rows[0].DefaultCellStyle.BackColor = Color.FromArgb(209, 250, 229);
                    dataGridView1.Rows[0].DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    dataGridView1.ClearSelection();
                    dataGridView1.Rows[0].Selected = true;

                    // Hər yeni lider təklifdə taymerə +10 saniyə əlavə olunur
                    qalanSaniye += 10;
                    txtNewBidAmount.Clear();
                }
                else
                {
                    MessageBox.Show("Verilən məbləğ hazırkı ən yüksək təklifdən (" + enYuksekMebleg + " AZN) böyük olmalıdır!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Məbləğ yalnız rəqəmlə daxil edilməlidir!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEndAuction_Click(object sender, EventArgs e)
        {
            if (herracAktivdir == true)
            {
                timer1.Stop();
                herracAktivdir = false;
                HerraciYekunlasdir();
            }
        }

        private void HerraciYekunlasdir()
        {
            if (liderIstifadeci != "Yoxdur" && dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Rows[0].Cells[4].Value = "✅ SATILDI (QALİB)";
                dataGridView1.Rows[0].DefaultCellStyle.BackColor = Color.FromArgb(187, 247, 208);

                MessageBox.Show("Hərrac bitdi!\nQalib iştirakçı: " + liderIstifadeci + "\nSatış qiyməti: " + enYuksekMebleg + " AZN",
                    "Satış Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Hərrac bitdi, heç bir təklif verilmədi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            herracAktivdir = false;
            qalanSaniye = 60;
            lblTimerDisplay.Text = "⏱ Qalan Vaxt: 01:00";

            txtBidderName.Clear();
            txtNewBidAmount.Clear();
            errorProvider1.Clear();
            dataGridView1.Rows.Clear();

            // Seçili məhsulun başlanğıc qiymətini bərpa edir
            cmbProducts_SelectedIndexChanged(sender, e);
        }

        private void btnNavProducts_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Kataloqda 3 aktiv məhsul var:\n1. MHS-001 (iPhone 16 Pro Max 256GB)\n2. MHS-002 (BMW F30 M-Sport 2018)\n3. MHS-003 (MacBook Pro M3 Max)", "Məhsul Kataloqu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNavSales_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hazırkı sessiya üzrə lider təklif: " + enYuksekMebleg + " AZN\nLider alıcı: " + liderIstifadeci, "Satış Hesabatı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show("Proqramdan çıxış edilsinmi?", "Sual", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}