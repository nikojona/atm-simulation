using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace atm_simulation
{
    public partial class FrmInput : Form
    {
        public FrmInput()
        {
            InitializeComponent();
        }

        public long JumlahSetor { get; set; }
        private long jumlah100 { get; set; }
        private long jumlah50 { get; set; }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            jumlahSetorAkhir();
        }
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Suppress the key press if it's not a digit or backspace
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.Close(); // Close the form when "Batal" is clicked
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txt100_TextChanged(object sender, EventArgs e)
        {
            jumlahSetorAkhir();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txt100.Text == "" && txt50.Text == "")
            {
                MessageBox.Show("Mohon masukkan jumlah setor tunai.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            };

            long totalLembar = lblTotalLembar.Text == "" ? 0 : long.Parse(lblTotalLembar.Text.Replace(",", ""));
            if (totalLembar > 99)
            {
                MessageBox.Show("Uang lembar anda melebihi kapasitas mesin ATM!\nKurangi lembaran anda.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            };
            this.DialogResult = DialogResult.OK; // Set the dialog result to OK
        }

        private void jumlahSetorAkhir()
        {
            long lembar100 = 0;
            long lembar50 = 0;
            long totalLembar = 0;

            if (txt100.Text != "")
            {
                lembar100 = long.Parse(txt100.Text);
                jumlah100 = lembar100 * 100000;
            }
            else
            {
                lembar100 = 0;
                jumlah100 = 0;
            };

            if (txt50.Text != "")
            {
                lembar50 = long.Parse(txt50.Text);
                jumlah50 = lembar50 * 50000;
            }
            else
            {
                lembar50 = 0;
                jumlah50 = 0;
            };

            JumlahSetor = jumlah100 + jumlah50;
            totalLembar = lembar100 + lembar50;
            lblTotalUang.Text = "Rp " + JumlahSetor.ToString("N0");
            lblTotalLembar.Text = totalLembar.ToString("N0");
        }

        private void FrmInput_Load(object sender, EventArgs e)
        {
            jumlah100 = 0;
            jumlah50 = 0;
            JumlahSetor = 0;

            lblTotalLembar.Text = "0";
            lblTotalUang.Text = "Rp 0";
        }

        private void txt100_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Suppress the key press if it's not a digit or backspace

            }
        }
    }
}
