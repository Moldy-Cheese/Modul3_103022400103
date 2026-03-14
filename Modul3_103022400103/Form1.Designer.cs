namespace Modul3_103022400103
{
    partial class Form1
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
            cbAwal = new ComboBox();
            nilAwal = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            cbAkhir = new ComboBox();
            nilAkhir = new TextBox();
            btn = new Button();
            SuspendLayout();
            // 
            // cbAwal
            // 
            cbAwal.FormattingEnabled = true;
            cbAwal.Items.AddRange(new object[] { "Celcius", "Fahrenheit", "Kelvin", "Reamur" });
            cbAwal.Location = new Point(12, 27);
            cbAwal.Name = "cbAwal";
            cbAwal.Size = new Size(74, 23);
            cbAwal.TabIndex = 0;
            cbAwal.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // nilAwal
            // 
            nilAwal.Location = new Point(114, 27);
            nilAwal.Name = "nilAwal";
            nilAwal.Size = new Size(122, 23);
            nilAwal.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(72, 15);
            label1.TabIndex = 2;
            label1.Text = "Satuan Awal";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 65);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 3;
            label2.Text = "Satuan Akhir";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(114, 9);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 4;
            label3.Text = "Nilai Awal";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(114, 65);
            label4.Name = "label4";
            label4.Size = new Size(62, 15);
            label4.TabIndex = 5;
            label4.Text = "Nilai Akhir";
            // 
            // cbAkhir
            // 
            cbAkhir.FormattingEnabled = true;
            cbAkhir.Items.AddRange(new object[] { "Celcius", "Fahrenheit", "Kelvin", "Reamur" });
            cbAkhir.Location = new Point(10, 83);
            cbAkhir.Name = "cbAkhir";
            cbAkhir.Size = new Size(74, 23);
            cbAkhir.TabIndex = 6;
            cbAkhir.SelectedIndexChanged += cbAkhir_SelectedIndexChanged;
            // 
            // nilAkhir
            // 
            nilAkhir.Location = new Point(114, 83);
            nilAkhir.Name = "nilAkhir";
            nilAkhir.ReadOnly = true;
            nilAkhir.Size = new Size(122, 23);
            nilAkhir.TabIndex = 7;
            // 
            // btn
            // 
            btn.Location = new Point(267, 26);
            btn.Name = "btn";
            btn.Size = new Size(75, 23);
            btn.TabIndex = 8;
            btn.Text = "Convert";
            btn.UseVisualStyleBackColor = true;
            btn.Click += btn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(361, 145);
            Controls.Add(btn);
            Controls.Add(nilAkhir);
            Controls.Add(cbAkhir);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(nilAwal);
            Controls.Add(cbAwal);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbAwal;
        private TextBox nilAwal;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox cbAkhir;
        private TextBox nilAkhir;
        private Button btn;
    }
}
