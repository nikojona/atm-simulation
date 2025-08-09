
namespace atm_simulation
{
    partial class FrmUtama
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTarikTunai = new Label();
            lblSaldo = new Label();
            lblBahasa = new Label();
            lblIndonesia = new Label();
            lblEnglish = new Label();
            lblCancel = new Label();
            lblSetorTunai = new Label();
            lblUang = new Label();
            lblWelcome = new Label();
            SuspendLayout();
            // 
            // lblTarikTunai
            // 
            lblTarikTunai.Font = new Font("Segoe UI", 18F);
            lblTarikTunai.ForeColor = SystemColors.ControlLightLight;
            lblTarikTunai.Location = new Point(11, 247);
            lblTarikTunai.Margin = new Padding(2, 0, 2, 0);
            lblTarikTunai.Name = "lblTarikTunai";
            lblTarikTunai.Size = new Size(431, 41);
            lblTarikTunai.TabIndex = 0;
            lblTarikTunai.Text = "<----  TARIK TUNAI";
            lblTarikTunai.Click += lblTarikTunai_Click;
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Font = new Font("Segoe UI", 24F);
            lblSaldo.ForeColor = SystemColors.ControlLightLight;
            lblSaldo.Location = new Point(284, 402);
            lblSaldo.Margin = new Padding(2, 0, 2, 0);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(261, 54);
            lblSaldo.TabIndex = 1;
            lblSaldo.Text = "**************";
            lblSaldo.Click += label1_Click;
            // 
            // lblBahasa
            // 
            lblBahasa.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBahasa.ForeColor = SystemColors.ControlLightLight;
            lblBahasa.Location = new Point(91, 7);
            lblBahasa.Margin = new Padding(2, 0, 2, 0);
            lblBahasa.Name = "lblBahasa";
            lblBahasa.Size = new Size(652, 138);
            lblBahasa.TabIndex = 2;
            lblBahasa.Text = "LANGUAGE PREFERENCE";
            lblBahasa.TextAlign = ContentAlignment.MiddleCenter;
            lblBahasa.Click += lblBahasa_Click;
            lblBahasa.PreviewKeyDown += lblBahasa_PreviewKeyDown;
            // 
            // lblIndonesia
            // 
            lblIndonesia.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIndonesia.ForeColor = SystemColors.ControlLightLight;
            lblIndonesia.Location = new Point(433, 247);
            lblIndonesia.Margin = new Padding(2, 0, 2, 0);
            lblIndonesia.Name = "lblIndonesia";
            lblIndonesia.Size = new Size(407, 41);
            lblIndonesia.TabIndex = 3;
            lblIndonesia.Text = "INDONESIA   ---->";
            lblIndonesia.TextAlign = ContentAlignment.TopRight;
            lblIndonesia.Click += lblIndonesia_Click;
            // 
            // lblEnglish
            // 
            lblEnglish.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEnglish.ForeColor = SystemColors.HotTrack;
            lblEnglish.Location = new Point(344, 330);
            lblEnglish.Margin = new Padding(2, 0, 2, 0);
            lblEnglish.Name = "lblEnglish";
            lblEnglish.RightToLeft = RightToLeft.No;
            lblEnglish.Size = new Size(496, 41);
            lblEnglish.TabIndex = 4;
            lblEnglish.Text = "ENGLISH   ------->";
            lblEnglish.TextAlign = ContentAlignment.TopRight;
            lblEnglish.Click += label1_Click_1;
            // 
            // lblCancel
            // 
            lblCancel.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCancel.ForeColor = SystemColors.ControlLightLight;
            lblCancel.Location = new Point(30, 440);
            lblCancel.Margin = new Padding(2, 0, 2, 0);
            lblCancel.Name = "lblCancel";
            lblCancel.Size = new Size(774, 138);
            lblCancel.TabIndex = 5;
            lblCancel.Text = "LANGUAGE PREFERENCE";
            lblCancel.TextAlign = ContentAlignment.MiddleCenter;
            lblCancel.Click += lblCancel_Click;
            // 
            // lblSetorTunai
            // 
            lblSetorTunai.Font = new Font("Segoe UI", 18F);
            lblSetorTunai.ForeColor = SystemColors.ControlLightLight;
            lblSetorTunai.Location = new Point(11, 330);
            lblSetorTunai.Margin = new Padding(2, 0, 2, 0);
            lblSetorTunai.Name = "lblSetorTunai";
            lblSetorTunai.Size = new Size(431, 41);
            lblSetorTunai.TabIndex = 6;
            lblSetorTunai.Text = "<----  SETOR TUNAI";
            lblSetorTunai.Click += lblSetorTunai_Click;
            // 
            // lblUang
            // 
            lblUang.Font = new Font("Segoe UI", 18F);
            lblUang.ForeColor = SystemColors.GradientActiveCaption;
            lblUang.Location = new Point(206, 165);
            lblUang.Margin = new Padding(2, 0, 2, 0);
            lblUang.Name = "lblUang";
            lblUang.Size = new Size(431, 41);
            lblUang.TabIndex = 7;
            lblUang.Text = "Rp 10.000.000";
            lblUang.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI", 18F);
            lblWelcome.ForeColor = SystemColors.ControlLightLight;
            lblWelcome.Location = new Point(206, 216);
            lblWelcome.Margin = new Padding(2, 0, 2, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(431, 155);
            lblWelcome.TabIndex = 8;
            lblWelcome.Text = "WELCOME / SELAMAT DATANG";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcome.Click += lblWelcome_Click;
            // 
            // FrmUtama
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(851, 592);
            Controls.Add(lblWelcome);
            Controls.Add(lblUang);
            Controls.Add(lblSetorTunai);
            Controls.Add(lblCancel);
            Controls.Add(lblEnglish);
            Controls.Add(lblIndonesia);
            Controls.Add(lblBahasa);
            Controls.Add(lblSaldo);
            Controls.Add(lblTarikTunai);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2);
            Name = "FrmUtama";
            Load += Form1_Load;
            KeyDown += FrmUtama_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTarikTunai;
        private Label lblSaldo;
        private Label lblBahasa;
        private Label lblIndonesia;
        private Label lblEnglish;
        private Label label2;
        private Label lblCancel;
        private Label lblSetorTunai;
        private Label lblUang;
        private Label lblWelcome;
    }
}
