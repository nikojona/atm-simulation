namespace atm_simulation
{
    partial class FrmInput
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
            lbl50 = new Label();
            txt50 = new TextBox();
            btnSubmit = new Button();
            btnBatal = new Button();
            txt100 = new TextBox();
            lbl100 = new Label();
            lblLembar = new Label();
            lblTotal = new Label();
            lblTotalUang = new Label();
            lblTotalLembar = new Label();
            SuspendLayout();
            // 
            // lbl50
            // 
            lbl50.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl50.Location = new Point(12, 9);
            lbl50.Name = "lbl50";
            lbl50.Size = new Size(211, 41);
            lbl50.TabIndex = 0;
            lbl50.Text = "Rp   50.000 X";
            // 
            // txt50
            // 
            txt50.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt50.Location = new Point(206, 6);
            txt50.MaxLength = 2;
            txt50.Name = "txt50";
            txt50.Size = new Size(63, 47);
            txt50.TabIndex = 1;
            txt50.TextAlign = HorizontalAlignment.Right;
            txt50.TextChanged += textBox1_TextChanged;
            txt50.KeyPress += textBox1_KeyPress;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(12, 229);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(132, 52);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnBatal
            // 
            btnBatal.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBatal.Location = new Point(150, 229);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(132, 52);
            btnBatal.TabIndex = 4;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = true;
            btnBatal.Click += btnBatal_Click;
            // 
            // txt100
            // 
            txt100.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt100.Location = new Point(206, 62);
            txt100.MaxLength = 2;
            txt100.Name = "txt100";
            txt100.Size = new Size(63, 47);
            txt100.TabIndex = 2;
            txt100.TextAlign = HorizontalAlignment.Right;
            txt100.TextChanged += txt100_TextChanged;
            txt100.KeyPress += txt100_KeyPress;
            // 
            // lbl100
            // 
            lbl100.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl100.Location = new Point(12, 65);
            lbl100.Name = "lbl100";
            lbl100.Size = new Size(211, 41);
            lbl100.TabIndex = 4;
            lbl100.Text = "Rp 100.000 X";
            // 
            // lblLembar
            // 
            lblLembar.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLembar.Location = new Point(12, 122);
            lblLembar.Name = "lblLembar";
            lblLembar.Size = new Size(495, 41);
            lblLembar.TabIndex = 6;
            lblLembar.Text = "TOTAL LEMBAR (MAX 99): ";
            lblLembar.Click += label1_Click;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(12, 174);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(211, 41);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "TOTAL UANG:";
            // 
            // lblTotalUang
            // 
            lblTotalUang.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalUang.Location = new Point(217, 174);
            lblTotalUang.Name = "lblTotalUang";
            lblTotalUang.Size = new Size(211, 41);
            lblTotalUang.TabIndex = 8;
            lblTotalUang.Text = "Rp 0";
            // 
            // lblTotalLembar
            // 
            lblTotalLembar.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalLembar.Location = new Point(374, 122);
            lblTotalLembar.Name = "lblTotalLembar";
            lblTotalLembar.Size = new Size(128, 41);
            lblTotalLembar.TabIndex = 9;
            lblTotalLembar.Text = "0";
            // 
            // FrmInput
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(514, 301);
            Controls.Add(lblTotalLembar);
            Controls.Add(lblTotalUang);
            Controls.Add(lblTotal);
            Controls.Add(lblLembar);
            Controls.Add(txt100);
            Controls.Add(lbl100);
            Controls.Add(btnBatal);
            Controls.Add(btnSubmit);
            Controls.Add(txt50);
            Controls.Add(lbl50);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmInput";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmInput";
            Load += FrmInput_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl50;
        private TextBox txt50;
        private Button btnSubmit;
        private Button btnBatal;
        private TextBox txt100;
        private Label lbl100;
        private Label lblLembar;
        private Label lblTotal;
        private Label lblTotalUang;
        private Label lblTotalLembar;
    }
}