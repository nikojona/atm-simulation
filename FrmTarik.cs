using System.Diagnostics;
using System.Text.RegularExpressions;

namespace atm_simulation
{
    public partial class FrmTarik : Form
    {

        public FrmTarik()
        {
            InitializeComponent();

        }

        public string Uang { get; set; }
        public long Tabungan { get; set; }
        public long SisaTabungan { get; set; }
        public long NilaiPenarikan { get; set; }
        private void FrmTarik_Load(object sender, EventArgs e)
        {
            SisaTabungan = 0;
            if (Uang.Contains("50"))
            {
                lblUang.Text = "Rp   50.000 X";
            }
            else
            {
                lblUang.Text = "Rp  100.000 X";
            }

            txt50.Focus(); // Set focus to the input field when the form loads
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            SisaTabungan = Tabungan;
            this.Close(); // Close the form when "Batal" is clicked
        }

        private void txt50_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Suppress the key press if it's not a digit or backspace
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string cleanedText = Regex.Replace(lblUang.Text, "[^0-9]", "");

            int result = 0;
            if (int.TryParse(cleanedText, out result))
            {
                if (txt50.Text != "")
                {
                    long nilaiTabungan = result * long.Parse(txt50.Text);
                    Debug.WriteLine("nilaiTabungan: " + nilaiTabungan);
                    if ((NilaiPenarikan + nilaiTabungan) > 1250000)
                    {
                        Debug.WriteLine("NilaiPenarikan: " + NilaiPenarikan);
                        MessageBox.Show("Maaf, anda melewati batas tarikan harian!",
                               "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        Debug.WriteLine("Tabungan: " + Tabungan);
                        SisaTabungan = Tabungan - nilaiTabungan;
                        if (SisaTabungan > 0)
                        {
                            Tabungan = SisaTabungan; // Update the Tabungan property with the remaining balance

                            Debug.WriteLine("nilaiTabungan: " + nilaiTabungan);
                            NilaiPenarikan += nilaiTabungan; // Update the total withdrawal amount
                            Debug.WriteLine("NilaiPenarikan: " + NilaiPenarikan);
                            MessageBox.Show("Anda telah menarik uang sejumlah Rp " + nilaiTabungan.ToString("N0") +
                                "\nSisa uang anda Rp " + SisaTabungan.ToString("N0") +
                                "\nTotal tarik tunai anda Rp " + NilaiPenarikan.ToString("N0"),
                                "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            this.DialogResult = DialogResult.OK; // Set the dialog result to OK
                        }
                        else
                        {
                            SisaTabungan = Tabungan;
                            this.DialogResult = DialogResult.Cancel;
                        }
                    }
                }
            }
        }

        private void FrmTarik_FormClosed(object sender, FormClosedEventArgs e)
        {
            Debug.WriteLine("Tabungan after close: " + Tabungan);
            Debug.WriteLine("SisaTabungan after close: " + SisaTabungan);
            SisaTabungan = Tabungan; // Update the Tabungan property with the remaining balance
        }

        private void FrmTarik_FormClosing(object sender, FormClosingEventArgs e)
        {

        }
    }
}
