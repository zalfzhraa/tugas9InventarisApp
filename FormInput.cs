using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tugas9InventarisApp.InventarisApp;

namespace tugas9InventarisApp
{
    public partial class FormInput : Form
    {
        public Barang DataAset { get; private set; }
        private bool isEditMode = false;

        // Konstruktor Utama (Bisa menangani Tambah Baru maupun Edit)
        public FormInput(Barang aset = null, bool editHanyaTertentu = false)
        {
            InitializeComponent();

            // 1. Tambahkan isi pilihan untuk ComboBox
            IsiPilihanComboBox();

            // 2. Jika aset tidak null, berarti mode EDIT
            if (aset != null)
            {
                isEditMode = true;

                // Isi data lama ke control
                txtId.Text = aset.KodeAset;
                txtNama.Text = aset.NamaBarang;
                cmbLantai.Text = aset.LokasiLantai;
                cmbKategori.Text = aset.Kategori;
                numJumlah.Value = aset.Jumlah;
                dtpTanggal.Value = aset.TanggalMasuk;
                cmbKondisi.Text = aset.Kondisi;
                chkMaintenance.Checked = aset.PerluMaintenance;

                // Jika mode edit sesuai permintaan: hanya Kondisi dan Jumlah yang aktif
                if (editHanyaTertentu)
                {
                    txtId.Enabled = false;
                    txtNama.Enabled = false;
                    cmbLantai.Enabled = false;
                    cmbKategori.Enabled = false;
                    dtpTanggal.Enabled = false;
                    chkMaintenance.Enabled = false;
                }
            }
        }

        // Method pembantu untuk mengisi item ComboBox agar kode di atas tidak berantakan
        private void IsiPilihanComboBox()
        {
            // Pilihan Lantai
            cmbLantai.Items.AddRange(new string[] { "Lantai 1", "Lantai 2", "Lantai 3", "Basemen", "Rooftop" });

            // Pilihan Kategori
            cmbKategori.Items.AddRange(new string[] { "Elektronik", "Furniture", "Alat Kantor", "Alat Kebersihan", "Keamanan" });

            // Pilihan Kondisi
            cmbKondisi.Items.AddRange(new string[] { "Sangat Baik", "Baik", "Rusak Ringan", "Rusak Berat" });

            // Set agar user tidak bisa mengetik manual (hanya pilih saja)
            cmbLantai.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKondisi.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            // Pastikan semua ComboBox sudah dipilih, jika tidak maka return (berhenti di sini)
            if (string.IsNullOrEmpty(cmbLantai.Text) || string.IsNullOrEmpty(cmbKategori.Text) || string.IsNullOrEmpty(cmbKondisi.Text) || string.IsNullOrEmpty(txtId.Text) || string.IsNullOrEmpty(txtNama.Text))
            {
                MessageBox.Show("Harap isi ID Barang, Nama Barang, Lantai, Kategori, dan Kondisi terlebih dahulu!");
                return;
            }

            try
            {
                DataAset = new Barang
                {
                    KodeAset = txtId.Text,
                    NamaBarang = txtNama.Text,
                    LokasiLantai = cmbLantai.Text,
                    Kategori = cmbKategori.Text,
                    Jumlah = (int)numJumlah.Value,
                    TanggalMasuk = dtpTanggal.Value,
                    Kondisi = cmbKondisi.Text,
                    PerluMaintenance = chkMaintenance.Checked
                };

                this.DialogResult = DialogResult.OK; // Ini yang memberi tahu Form1 untuk menambah data
                this.Close(); // Ini yang menutup jendela
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
