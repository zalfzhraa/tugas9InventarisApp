namespace tugas9InventarisApp
{
    partial class FormInput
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            txtId = new TextBox();
            txtNama = new TextBox();
            cmbLantai = new ComboBox();
            cmbKategori = new ComboBox();
            dtpTanggal = new DateTimePicker();
            cmbKondisi = new ComboBox();
            numJumlah = new NumericUpDown();
            chkMaintenance = new CheckBox();
            btnSimpan = new Button();
            btnBatal = new Button();
            ((System.ComponentModel.ISupportInitialize)numJumlah).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(62, 94);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 0;
            label1.Text = "ID Barang";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(62, 133);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 1;
            label2.Text = "Nama Barang";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 207);
            label3.Name = "label3";
            label3.Size = new Size(66, 20);
            label3.TabIndex = 2;
            label3.Text = "Kategori";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(62, 170);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 3;
            label4.Text = "Lantai";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(62, 363);
            label5.Name = "label5";
            label5.Size = new Size(115, 20);
            label5.TabIndex = 4;
            label5.Text = "Perawatan Rutin";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(62, 285);
            label6.Name = "label6";
            label6.Size = new Size(90, 20);
            label6.TabIndex = 5;
            label6.Text = "Tanggal Beli";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(62, 244);
            label7.Name = "label7";
            label7.Size = new Size(55, 20);
            label7.TabIndex = 6;
            label7.Text = "Jumlah";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(60, 324);
            label8.Name = "label8";
            label8.Size = new Size(58, 20);
            label8.TabIndex = 7;
            label8.Text = "Kondisi";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(328, 32);
            label9.Name = "label9";
            label9.Size = new Size(151, 20);
            label9.TabIndex = 8;
            label9.Text = "Form Input Data Baru";
            // 
            // txtId
            // 
            txtId.Location = new Point(190, 87);
            txtId.Name = "txtId";
            txtId.Size = new Size(125, 27);
            txtId.TabIndex = 9;
            // 
            // txtNama
            // 
            txtNama.Location = new Point(190, 126);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(125, 27);
            txtNama.TabIndex = 10;
            // 
            // cmbLantai
            // 
            cmbLantai.FormattingEnabled = true;
            cmbLantai.Location = new Point(190, 162);
            cmbLantai.Name = "cmbLantai";
            cmbLantai.Size = new Size(151, 28);
            cmbLantai.TabIndex = 17;
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(190, 199);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(151, 28);
            cmbKategori.TabIndex = 18;
            // 
            // dtpTanggal
            // 
            dtpTanggal.Location = new Point(190, 278);
            dtpTanggal.Name = "dtpTanggal";
            dtpTanggal.Size = new Size(250, 27);
            dtpTanggal.TabIndex = 20;
            // 
            // cmbKondisi
            // 
            cmbKondisi.FormattingEnabled = true;
            cmbKondisi.Location = new Point(190, 316);
            cmbKondisi.Name = "cmbKondisi";
            cmbKondisi.Size = new Size(151, 28);
            cmbKondisi.TabIndex = 21;
            // 
            // numJumlah
            // 
            numJumlah.Location = new Point(190, 237);
            numJumlah.Name = "numJumlah";
            numJumlah.Size = new Size(150, 27);
            numJumlah.TabIndex = 22;
            // 
            // chkMaintenance
            // 
            chkMaintenance.AutoSize = true;
            chkMaintenance.Location = new Point(190, 359);
            chkMaintenance.Name = "chkMaintenance";
            chkMaintenance.Size = new Size(63, 24);
            chkMaintenance.TabIndex = 23;
            chkMaintenance.Text = "Perlu";
            chkMaintenance.UseVisualStyleBackColor = true;
            // 
            // btnSimpan
            // 
            btnSimpan.Location = new Point(694, 407);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(94, 29);
            btnSimpan.TabIndex = 24;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = true;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // btnBatal
            // 
            btnBatal.Location = new Point(594, 407);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(94, 29);
            btnBatal.TabIndex = 25;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = true;
            btnBatal.Click += btnBatal_Click;
            // 
            // FormInput
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBatal);
            Controls.Add(btnSimpan);
            Controls.Add(chkMaintenance);
            Controls.Add(numJumlah);
            Controls.Add(cmbKondisi);
            Controls.Add(dtpTanggal);
            Controls.Add(cmbKategori);
            Controls.Add(cmbLantai);
            Controls.Add(txtNama);
            Controls.Add(txtId);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormInput";
            Text = "FormInput";
            ((System.ComponentModel.ISupportInitialize)numJumlah).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox txtId;
        private TextBox txtNama;
        private TextBox txtKategori;
        private TextBox txtLantai;
        private TextBox txtHargaJual;
        private TextBox txtStok;
        private ComboBox cmbLantai;
        private ComboBox cmbKategori;
        private DateTimePicker dtpTanggal;
        private ComboBox cmbKondisi;
        private NumericUpDown numJumlah;
        private CheckBox chkMaintenance;
        private Button btnSimpan;
        private Button btnBatal;
    }
}