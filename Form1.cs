using System.Diagnostics;
using System.Globalization;

namespace atm_simulation
{
    public partial class FrmUtama : Form
    {
        public FrmUtama()
        {
            InitializeComponent();

        }

        public string Tabungan { get; set; }
        public long MaxHarian { get; set; }
        private void Form1_Load(object sender, EventArgs e)
        {
            show_page_0();
            MaxHarian = 0;
        }
        private void lblTarikTunai_Click(object sender, EventArgs e)
        {
            if (lblTarikTunai.Text.Contains("TARIK TUNAI"))
            {
                show_page_3();
            }
            else if (lblTarikTunai.Text.Contains("PECAHAN 50.000"))
            {
                FrmTarik frmTarik = new FrmTarik();
                frmTarik.Uang = lblTarikTunai.Text;
                frmTarik.Tabungan = ConvertRupiahToLong(lblUang.Text);
                Debug.WriteLine("MaxHarian: " + MaxHarian);
                frmTarik.NilaiPenarikan = MaxHarian;
                frmTarik.ShowDialog();

                MaxHarian = frmTarik.NilaiPenarikan;
                Debug.WriteLine("MaxHarian Latest: " + MaxHarian);
                lblUang.Text = FormatLongToRupiah(frmTarik.SisaTabungan);

            }
            ;
        }
        private void lblSetorTunai_Click(object sender, EventArgs e)
        {
            if (lblSetorTunai.Text.Contains("SETOR TUNAI"))
            {
                FrmInput frmInput = new FrmInput();
                frmInput.ShowDialog();
                if (frmInput.JumlahSetor > 0)
                {
                    long tabunganSekarang = ConvertRupiahToLong(lblUang.Text);
                    long tabunganBaru = tabunganSekarang + frmInput.JumlahSetor;
                    lblUang.Text = FormatLongToRupiah(tabunganBaru);
                }
            }
            else if (lblSetorTunai.Text.Contains("PECAHAN 100.000"))
            {
                long tabunganSebelum = ConvertRupiahToLong(lblUang.Text);
                FrmTarik frmTarik = new FrmTarik();
                frmTarik.Uang = lblSetorTunai.Text; // Pass the selected denomination to FrmTarik
                frmTarik.Tabungan = tabunganSebelum;

                Debug.WriteLine("MaxHarian: " + MaxHarian);
                frmTarik.NilaiPenarikan = MaxHarian;

                frmTarik.ShowDialog();

                MaxHarian = frmTarik.NilaiPenarikan;
                Debug.WriteLine("MaxHarian Latest: " + MaxHarian);
                lblUang.Text = FormatLongToRupiah(frmTarik.SisaTabungan);
                
            };
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void lblBahasa_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            if (lblBahasa.Text.Contains("PILIH JENIS PECAHAN"))
            {
                show_page_2();
            }
            else if (lblBahasa.Text.Contains("PILIHAN LAYANAN"))
            {
                show_page_1();
            }
        }
        private void lblEnglish_Click(object sender, EventArgs e)
        {

        }

        private void lblIndonesia_Click(object sender, EventArgs e)
        {
            show_page_2();
        }
        private void lblIndonesia_MouseEnter(object sender, EventArgs e)
        {

        }
        private void lblIndonesia_MouseLeave(object sender, EventArgs e)
        {

        }
        private void show_page_1()
        {
            lblBahasa.Text = "PILIHAN BAHASA\n* * * * * * * * * * * * * * * * *\nLANGUAGE PREFRENCE";
            lblCancel.Text = "TEKAN CANCEL UNTUK PEMBATALAN\n* * * * * * * * * * * * * * * * * * * * * * * * * * * *\nPRESS CANCEL TO EXIT";
            lblEnglish.Text = "ENGLISH   ------->";
            lblEnglish.ForeColor = System.Drawing.SystemColors.HotTrack;

            lblCancel.Visible = true;
            lblIndonesia.Visible = true;
            lblEnglish.Visible = true;
            lblBahasa.Visible = true;
            lblUang.Visible = true;

            lblSaldo.Visible = false;
            lblSetorTunai.Visible = false;
            lblTarikTunai.Visible = false;
            lblWelcome.Visible = false;
        }
        private void show_page_2()
        {
            lblBahasa.Text = "PILIHAN LAYANAN\n* * * * * * * * * * * * * * * * *\nSERVICES PREFRENCE";
            lblCancel.Text = "TEKAN CANCEL UNTUK PEMBATALAN\n* * * * * * * * * * * * * * * * * * * * * * * * * * * *\nPRESS CANCEL TO EXIT";
            lblEnglish.Text = "MENU SEBELUMNYA -->";
            lblEnglish.ForeColor = System.Drawing.SystemColors.ControlLightLight;

            lblCancel.Visible = true;
            lblIndonesia.Visible = false;
            lblEnglish.Visible = true;
            lblBahasa.Visible = true;
            lblSaldo.Visible = false;
            lblSetorTunai.Visible = true;
            lblTarikTunai.Visible = true;

            lblSetorTunai.Text = "<----  SETOR TUNAI";
            lblTarikTunai.Text = "<----  TARIK TUNAI";
            lblWelcome.Visible = false;

        }
        private void show_page_3()
        {
            lblBahasa.Text = "PILIH JENIS PECAHAN\n* * * * * * * * * * * * * * * * *\nSELECT DENOMINATIONS";
            lblCancel.Text = "TEKAN CANCEL UNTUK PEMBATALAN\n* * * * * * * * * * * * * * * * * * * * * * * * * * * *\nPRESS CANCEL TO EXIT";

            lblCancel.Visible = true;
            lblIndonesia.Visible = false;
            lblEnglish.Visible = true;
            lblBahasa.Visible = true;
            lblSaldo.Visible = false;
            lblSetorTunai.Visible = true;
            lblTarikTunai.Visible = true;
            lblSetorTunai.Text = "<---  PECAHAN 100.000";
            lblTarikTunai.Text = "<----  PECAHAN 50.000";
            lblEnglish.Text = "MENU SEBELUMNYA -->";
            lblEnglish.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            lblWelcome.Visible = false;

        }
        private void show_page_0()
        {
            lblBahasa.Text = "TEKAN TOMBOL APA SAJA UNTUK MEMULAI\n* * * * * * * * * * * * * * * * *\nPRESS ANY BUTTON TO START";
            lblCancel.Text = "TEKAN CANCEL UNTUK PEMBATALAN\n* * * * * * * * * * * * * * * * * * * * * * * * * * * *\nPRESS CANCEL TO EXIT";
            lblWelcome.Text = "SELAMAT DATANG!\nWELCOME!";
            lblEnglish.ForeColor = System.Drawing.SystemColors.ControlLightLight;

            lblCancel.Visible = false;
            lblIndonesia.Visible = false;
            lblEnglish.Visible = false;
            lblSaldo.Visible = false;
            lblSetorTunai.Visible = false;
            lblTarikTunai.Visible = false;
            lblUang.Visible = false;

            lblWelcome.Visible = true;
            lblBahasa.Visible = true;

        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
            show_page_1();
        }

        public static long ConvertRupiahToLong(string rupiahText)
        {
            // 1. Remove "Rp " prefix
            string cleanedText = rupiahText.Replace("Rp ", "").Trim();

            // 2. Remove all thousands separators (dots)
            cleanedText = cleanedText.Replace(".", "");

            // 3. Parse as a long integer
            if (long.TryParse(cleanedText, out long result))
            {
                return result;
            }
            else
            {
                throw new FormatException($"Input string '{rupiahText}' was not in a correct format.");
            }
        }

        public static string FormatLongToRupiah(long number)
        {
            CultureInfo indonesiaCulture = new CultureInfo("id-ID");
            NumberFormatInfo nfi = (NumberFormatInfo)indonesiaCulture.NumberFormat.Clone();
            nfi.CurrencyPositivePattern = 2;
            string formattedRupiah = number.ToString("C0", nfi);
            return formattedRupiah;
        }

        private void HandleExitConfirmation()
        {
            // Display a confirmation dialog box
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Application", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // Check the user's response
            if (result == DialogResult.Yes)
            {
                // If the user clicks "Yes", close the application
                Application.Exit();
            }
            // If the user clicks "No", do nothing and the application remains open
        }

        private void lblBahasa_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {

        }

        private void FrmUtama_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                // Call a method to handle the exit confirmation
                HandleExitConfirmation();
            }
        }

        private void lblCancel_Click(object sender, EventArgs e)
        {

        }
    }
}
