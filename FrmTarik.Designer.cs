namespace atm_simulation
{
    partial class FrmTarik
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnBatal = new Button();
            btnSubmit = new Button();
            txt50 = new TextBox();
            lblUang = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnBatal
            // 
            btnBatal.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBatal.Location = new Point(263, 195);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(132, 52);
            btnBatal.TabIndex = 7;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = true;
            btnBatal.Click += btnBatal_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(125, 195);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(132, 52);
            btnSubmit.TabIndex = 6;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // txt50
            // 
            txt50.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt50.Location = new Point(321, 126);
            txt50.MaxLength = 2;
            txt50.Name = "txt50";
            txt50.Size = new Size(63, 47);
            txt50.TabIndex = 5;
            txt50.TextAlign = HorizontalAlignment.Right;
            txt50.KeyPress += txt50_KeyPress;
            // 
            // lblUang
            // 
            lblUang.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUang.Location = new Point(127, 129);
            lblUang.Name = "lblUang";
            lblUang.Size = new Size(211, 41);
            lblUang.TabIndex = 4;
            lblUang.Text = "Rp   50.000 X";
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.GrayText;
            label1.Location = new Point(54, 21);
            label1.Name = "label1";
            label1.Size = new Size(413, 41);
            label1.TabIndex = 8;
            label1.Text = "MAX Rp 1.250.000 PERHARI";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmTarik
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(515, 323);
            Controls.Add(label1);
            Controls.Add(btnBatal);
            Controls.Add(btnSubmit);
            Controls.Add(txt50);
            Controls.Add(lblUang);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmTarik";
            FormClosing += FrmTarik_FormClosing;
            FormClosed += FrmTarik_FormClosed;
            Load += FrmTarik_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBatal;
        private Button btnSubmit;
        private TextBox txt50;
        private Label lblUang;
        private Label label1;
    }
}