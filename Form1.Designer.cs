namespace tugas9InventarisApp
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
            dgvAset = new DataGridView();
            btnTambah = new Button();
            btnEdit = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAset).BeginInit();
            SuspendLayout();
            // 
            // dgvAset
            // 
            dgvAset.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAset.Location = new Point(37, 12);
            dgvAset.Name = "dgvAset";
            dgvAset.RowHeadersWidth = 51;
            dgvAset.Size = new Size(720, 363);
            dgvAset.TabIndex = 0;
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(682, 400);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(94, 29);
            btnTambah.TabIndex = 1;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(572, 400);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEdit);
            Controls.Add(btnTambah);
            Controls.Add(dgvAset);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvAset).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvAset;
        private Button btnTambah;
        private Button btnEdit;
    }
}
