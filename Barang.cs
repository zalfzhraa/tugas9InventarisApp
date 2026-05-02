using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tugas9InventarisApp
{
    namespace InventarisApp
    {
        public class Barang
        {
            public string KodeAset { get; set; }        // TextBox
            public string NamaBarang { get; set; }      // TextBox
            public string LokasiLantai { get; set; }    // ComboBox
            public string Kategori { get; set; }        // ComboBox
            public int Jumlah { get; set; }             // NumericUpDown
            public DateTime TanggalMasuk { get; set; }  // DateTimePicker
            public string Kondisi { get; set; }         // ComboBox
            public bool PerluMaintenance { get; set; }  // Checkbox
        }
    }
}
