using System.ComponentModel;
using tugas9InventarisApp.InventarisApp;

namespace tugas9InventarisApp
{


    public partial class Form1 : Form
    {
        BindingList<Barang> daftarAset = new BindingList<Barang>();

        public Form1()
        {
            InitializeComponent();
            dgvAset.DataSource = daftarAset;
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            FormInput formIn = new FormInput();

            // Program harus masuk ke dalam blok IF ini setelah tombol Simpan ditekan
            if (formIn.ShowDialog() == DialogResult.OK)
            {
                if (formIn.DataAset != null)
                {
                    daftarAset.Add(formIn.DataAset); // Menambah ke tabel
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvAset.CurrentRow != null)
            {
                Barang dipilih = (Barang)dgvAset.CurrentRow.DataBoundItem;

                // Panggil FormInput dengan parameter editHanyaTertentu = true
                FormInput form = new FormInput(dipilih, true);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    int index = daftarAset.IndexOf(dipilih);
                    daftarAset[index] = form.DataAset;
                    dgvAset.Refresh();
                }
            }
            else
            {
                MessageBox.Show("Pilih data di tabel terlebih dahulu!");
            }
        }
    }
}