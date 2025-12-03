using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace KasirSederhana
{
    public partial class Form1 : Form
    {
        private DataTable dataBarang;
        private DataTable dataKeranjang;

        public Form1()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            // Inisialisasi data barang
            dataBarang = new DataTable();
            dataBarang.Columns.Add("Kode", typeof(string));
            dataBarang.Columns.Add("Nama Barang", typeof(string));
            dataBarang.Columns.Add("Harga", typeof(decimal));
            dataBarang.Columns.Add("Stok", typeof(int));

            // Data contoh
            dataBarang.Rows.Add("BRG001", "Buku Tulis", 5000, 50);
            dataBarang.Rows.Add("BRG002", "Pulpen", 3000, 100);
            dataBarang.Rows.Add("BRG003", "Pensil", 2000, 80);
            dataBarang.Rows.Add("BRG004", "Penghapus", 1500, 60);
            dataBarang.Rows.Add("BRG005", "Penggaris", 4000, 40);
            dataBarang.Rows.Add("BRG006", "Spidol", 7000, 30);
            dataBarang.Rows.Add("BRG007", "Stabilo", 8000, 25);

            // Inisialisasi keranjang
            dataKeranjang = new DataTable();
            dataKeranjang.Columns.Add("Kode", typeof(string));
            dataKeranjang.Columns.Add("Nama Barang", typeof(string));
            dataKeranjang.Columns.Add("Harga Satuan", typeof(decimal));
            dataKeranjang.Columns.Add("Jumlah", typeof(int));
            dataKeranjang.Columns.Add("Sub Total", typeof(decimal));

            // Set DataSource
            dgvBarang.DataSource = dataBarang;
            dgvKeranjang.DataSource = dataKeranjang;
        }

        private void UpdateComboBoxBarang()
        {
            cmbBarang.Items.Clear();
            foreach (DataRow row in dataBarang.Rows)
            {
                cmbBarang.Items.Add($"{row["Kode"]} - {row["Nama Barang"]}");
            }
            if (cmbBarang.Items.Count > 0)
                cmbBarang.SelectedIndex = 0;
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in dataKeranjang.Rows)
            {
                total += Convert.ToDecimal(row["Sub Total"]);
            }
            lblTotal.Text = $"Total: Rp {total:N0}";
        }

        private void BtnTambahBarang_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtKode.Text) || string.IsNullOrEmpty(txtNama.Text) ||
                string.IsNullOrEmpty(txtHarga.Text) || string.IsNullOrEmpty(txtStok.Text))
            {
                MessageBox.Show("Harap isi semua field!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cek kode sudah ada
            foreach (DataRow row in dataBarang.Rows)
            {
                if (row["Kode"].ToString() == txtKode.Text)
                {
                    MessageBox.Show("Kode barang sudah ada!", "Peringatan",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (!decimal.TryParse(txtHarga.Text, out decimal harga) ||
                !int.TryParse(txtStok.Text, out int stok))
            {
                MessageBox.Show("Harga dan stok harus berupa angka!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataBarang.Rows.Add(txtKode.Text, txtNama.Text, harga, stok);
            ClearInputBarang();
            UpdateComboBoxBarang();
            MessageBox.Show("Barang berhasil ditambahkan!", "Sukses",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEditBarang_Click(object sender, EventArgs e)
        {
            if (dgvBarang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih barang yang akan diedit!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtHarga.Text, out decimal harga) ||
                !int.TryParse(txtStok.Text, out int stok))
            {
                MessageBox.Show("Harga dan stok harus berupa angka!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dgvBarang.SelectedRows[0];
            int rowIndex = selectedRow.Index;

            dataBarang.Rows[rowIndex]["Kode"] = txtKode.Text;
            dataBarang.Rows[rowIndex]["Nama Barang"] = txtNama.Text;
            dataBarang.Rows[rowIndex]["Harga"] = harga;
            dataBarang.Rows[rowIndex]["Stok"] = stok;

            ClearInputBarang();
            UpdateComboBoxBarang();
            MessageBox.Show("Barang berhasil diedit!", "Sukses",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnHapusBarang_Click(object sender, EventArgs e)
        {
            if (dgvBarang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih barang yang akan dihapus!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Apakah yakin menghapus barang ini?", "Konfirmasi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var selectedRow = dgvBarang.SelectedRows[0];
                dataBarang.Rows.RemoveAt(selectedRow.Index);
                ClearInputBarang();
                UpdateComboBoxBarang();
                MessageBox.Show("Barang berhasil dihapus!", "Sukses",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnTambahKeranjang_Click(object sender, EventArgs e)
        {
            if (cmbBarang.SelectedItem == null)
            {
                MessageBox.Show("Pilih barang terlebih dahulu!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtJumlah.Text, out int jumlah) || jumlah <= 0)
            {
                MessageBox.Show("Jumlah harus angka positif!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selected = cmbBarang.SelectedItem.ToString();
            string kode = selected.Split(' ')[0];

            // Cari barang di dataBarang
            DataRow[] found = dataBarang.Select($"Kode = '{kode}'");
            if (found.Length == 0)
            {
                MessageBox.Show("Barang tidak ditemukan!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRow barang = found[0];
            int stok = Convert.ToInt32(barang["Stok"]);

            if (jumlah > stok)
            {
                MessageBox.Show($"Stok tidak cukup! Stok tersedia: {stok}", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cek apakah barang sudah ada di keranjang
            DataRow[] existing = dataKeranjang.Select($"Kode = '{kode}'");
            if (existing.Length > 0)
            {
                // Update jumlah jika sudah ada
                int jumlahBaru = Convert.ToInt32(existing[0]["Jumlah"]) + jumlah;
                existing[0]["Jumlah"] = jumlahBaru;
                existing[0]["Sub Total"] = Convert.ToDecimal(existing[0]["Harga Satuan"]) * jumlahBaru;
            }
            else
            {
                // Tambah baru
                decimal harga = Convert.ToDecimal(barang["Harga"]);
                decimal subtotal = harga * jumlah;

                dataKeranjang.Rows.Add(kode, barang["Nama Barang"], harga, jumlah, subtotal);
            }

            // Kurangi stok
            barang["Stok"] = stok - jumlah;
            UpdateTotal();
            txtJumlah.Text = "1";
        }

        private void BtnHapusItem_Click(object sender, EventArgs e)
        {
            if (dgvKeranjang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih item yang akan dihapus!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dgvKeranjang.SelectedRows[0];
            string kode = selectedRow.Cells["Kode"].Value.ToString();
            int jumlah = Convert.ToInt32(selectedRow.Cells["Jumlah"].Value);

            // Kembalikan stok
            DataRow[] found = dataBarang.Select($"Kode = '{kode}'");
            if (found.Length > 0)
            {
                found[0]["Stok"] = Convert.ToInt32(found[0]["Stok"]) + jumlah;
            }

            dataKeranjang.Rows.RemoveAt(selectedRow.Index);
            UpdateTotal();
            UpdateComboBoxBarang();
            MessageBox.Show("Item berhasil dihapus dari keranjang!", "Sukses",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnHitung_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtBayar.Text, out decimal bayar))
            {
                MessageBox.Show("Masukkan jumlah pembayaran yang valid!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string totalStr = lblTotal.Text.Replace("Total: Rp ", "").Replace(".", "");
            if (!decimal.TryParse(totalStr, out decimal total))
            {
                MessageBox.Show("Total tidak valid!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (bayar < total)
            {
                MessageBox.Show("Pembayaran kurang!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal kembali = bayar - total;
            lblKembali.Text = $"Kembali: Rp {kembali:N0}";
            lblKembali.ForeColor = Color.DarkGreen;
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Apakah yakin mereset transaksi?", "Konfirmasi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Kembalikan semua stok
                foreach (DataRow row in dataKeranjang.Rows)
                {
                    string kode = row["Kode"].ToString();
                    int jumlah = Convert.ToInt32(row["Jumlah"]);

                    DataRow[] found = dataBarang.Select($"Kode = '{kode}'");
                    if (found.Length > 0)
                    {
                        found[0]["Stok"] = Convert.ToInt32(found[0]["Stok"]) + jumlah;
                    }
                }

                // Reset keranjang
                dataKeranjang.Rows.Clear();
                UpdateTotal();
                lblKembali.Text = "Kembali: Rp 0";
                txtBayar.Text = "";
                UpdateComboBoxBarang();
                MessageBox.Show("Transaksi telah direset!", "Sukses",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            if (dataKeranjang.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang kosong!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtBayar.Text))
            {
                MessageBox.Show("Masukkan jumlah pembayaran!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi pembayaran
            if (!decimal.TryParse(txtBayar.Text, out decimal bayar))
            {
                MessageBox.Show("Jumlah pembayaran tidak valid!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string totalStr = lblTotal.Text.Replace("Total: Rp ", "").Replace(".", "");
            if (!decimal.TryParse(totalStr, out decimal total) || bayar < total)
            {
                MessageBox.Show("Pembayaran kurang dari total!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Simpan transaksi
            decimal kembali = bayar - total;
            string struk = "==== STRUK PEMBELANJAAN ====\n";
            struk += $"Tanggal: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n";
            struk += "================================\n";

            foreach (DataRow row in dataKeranjang.Rows)
            {
                struk += $"{row["Nama Barang"]} x{row["Jumlah"]}: Rp {row["Sub Total"]:N0}\n";
            }

            struk += "================================\n";
            struk += $"Total: Rp {total:N0}\n";
            struk += $"Bayar: Rp {bayar:N0}\n";
            struk += $"Kembali: Rp {kembali:N0}\n";
            struk += "================================\n";
            struk += "Terima kasih telah berbelanja!";

            MessageBox.Show(struk, "Transaksi Berhasil",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Reset setelah simpan
            dataKeranjang.Rows.Clear();
            UpdateTotal();
            lblKembali.Text = "Kembali: Rp 0";
            txtBayar.Text = "";
            UpdateComboBoxBarang();
        }

        private void ClearInputBarang()
        {
            txtKode.Clear();
            txtNama.Clear();
            txtHarga.Clear();
            txtStok.Clear();
        }

        private void dgvBarang_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBarang.SelectedRows.Count > 0)
            {
                var selectedRow = dgvBarang.SelectedRows[0];
                txtKode.Text = selectedRow.Cells["Kode"].Value.ToString();
                txtNama.Text = selectedRow.Cells["Nama Barang"].Value.ToString();
                txtHarga.Text = selectedRow.Cells["Harga"].Value.ToString();
                txtStok.Text = selectedRow.Cells["Stok"].Value.ToString();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateComboBoxBarang();
            UpdateTotal();
        }
    }
}