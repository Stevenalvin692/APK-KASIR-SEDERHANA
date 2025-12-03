namespace KasirSederhana
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvBarang = new System.Windows.Forms.DataGridView();
            this.dgvKeranjang = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblKembali = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtKode = new System.Windows.Forms.TextBox();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.txtHarga = new System.Windows.Forms.TextBox();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.txtJumlah = new System.Windows.Forms.TextBox();
            this.txtBayar = new System.Windows.Forms.TextBox();
            this.btnTambahBarang = new System.Windows.Forms.Button();
            this.btnEditBarang = new System.Windows.Forms.Button();
            this.btnHapusBarang = new System.Windows.Forms.Button();
            this.btnTambahKeranjang = new System.Windows.Forms.Button();
            this.btnHapusItem = new System.Windows.Forms.Button();
            this.btnHitung = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.cmbBarang = new System.Windows.Forms.ComboBox();
            this.panelKiri = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.panelKanan = new System.Windows.Forms.Panel();
            this.panelPembayaran = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBarang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).BeginInit();
            this.panelKiri.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panelKanan.SuspendLayout();
            this.panelPembayaran.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvBarang
            // 
            this.dgvBarang.AllowUserToAddRows = false;
            this.dgvBarang.AllowUserToDeleteRows = false;
            this.dgvBarang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBarang.Location = new System.Drawing.Point(15, 45);
            this.dgvBarang.Name = "dgvBarang";
            this.dgvBarang.ReadOnly = true;
            this.dgvBarang.RowHeadersWidth = 51;
            this.dgvBarang.RowTemplate.Height = 24;
            this.dgvBarang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBarang.Size = new System.Drawing.Size(570, 200);
            this.dgvBarang.TabIndex = 0;
            this.dgvBarang.SelectionChanged += new System.EventHandler(this.dgvBarang_SelectionChanged);
            // 
            // dgvKeranjang
            // 
            this.dgvKeranjang.AllowUserToAddRows = false;
            this.dgvKeranjang.AllowUserToDeleteRows = false;
            this.dgvKeranjang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKeranjang.Location = new System.Drawing.Point(15, 45);
            this.dgvKeranjang.Name = "dgvKeranjang";
            this.dgvKeranjang.ReadOnly = true;
            this.dgvKeranjang.RowHeadersWidth = 51;
            this.dgvKeranjang.RowTemplate.Height = 24;
            this.dgvKeranjang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKeranjang.Size = new System.Drawing.Size(570, 200);
            this.dgvKeranjang.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(15, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(166, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "DAFTAR BARANG";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Kode";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Nama";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 110);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "Harga";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 150);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 20);
            this.label5.TabIndex = 6;
            this.label5.Text = "Stok";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(15, 15);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(163, 23);
            this.label6.TabIndex = 7;
            this.label6.Text = "KERANJANG BELANJA";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTotal.Location = new System.Drawing.Point(20, 50);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(104, 28);
            this.lblTotal.TabIndex = 8;
            this.lblTotal.Text = "Total: Rp 0";
            // 
            // lblKembali
            // 
            this.lblKembali.AutoSize = true;
            this.lblKembali.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKembali.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblKembali.Location = new System.Drawing.Point(20, 140);
            this.lblKembali.Name = "lblKembali";
            this.lblKembali.Size = new System.Drawing.Size(110, 23);
            this.lblKembali.TabIndex = 9;
            this.lblKembali.Text = "Kembali: Rp 0";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(15, 320);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(96, 20);
            this.label9.TabIndex = 11;
            this.label9.Text = "Pilih Barang:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(20, 90);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(50, 20);
            this.label10.TabIndex = 12;
            this.label10.Text = "Bayar:";
            // 
            // txtKode
            // 
            this.txtKode.Location = new System.Drawing.Point(80, 27);
            this.txtKode.Name = "txtKode";
            this.txtKode.Size = new System.Drawing.Size(150, 27);
            this.txtKode.TabIndex = 13;
            // 
            // txtNama
            // 
            this.txtNama.Location = new System.Drawing.Point(80, 67);
            this.txtNama.Name = "txtNama";
            this.txtNama.Size = new System.Drawing.Size(200, 27);
            this.txtNama.TabIndex = 14;
            // 
            // txtHarga
            // 
            this.txtHarga.Location = new System.Drawing.Point(80, 107);
            this.txtHarga.Name = "txtHarga";
            this.txtHarga.Size = new System.Drawing.Size(150, 27);
            this.txtHarga.TabIndex = 15;
            // 
            // txtStok
            // 
            this.txtStok.Location = new System.Drawing.Point(80, 147);
            this.txtStok.Name = "txtStok";
            this.txtStok.Size = new System.Drawing.Size(100, 27);
            this.txtStok.TabIndex = 16;
            // 
            // txtJumlah
            // 
            this.txtJumlah.Location = new System.Drawing.Point(485, 317);
            this.txtJumlah.Name = "txtJumlah";
            this.txtJumlah.Size = new System.Drawing.Size(100, 27);
            this.txtJumlah.TabIndex = 17;
            this.txtJumlah.Text = "1";
            // 
            // txtBayar
            // 
            this.txtBayar.Location = new System.Drawing.Point(80, 87);
            this.txtBayar.Name = "txtBayar";
            this.txtBayar.Size = new System.Drawing.Size(150, 27);
            this.txtBayar.TabIndex = 18;
            // 
            // btnTambahBarang
            // 
            this.btnTambahBarang.BackColor = System.Drawing.Color.LightGreen;
            this.btnTambahBarang.Location = new System.Drawing.Point(250, 25);
            this.btnTambahBarang.Name = "btnTambahBarang";
            this.btnTambahBarang.Size = new System.Drawing.Size(150, 30);
            this.btnTambahBarang.TabIndex = 19;
            this.btnTambahBarang.Text = "Tambah Barang";
            this.btnTambahBarang.UseVisualStyleBackColor = false;
            this.btnTambahBarang.Click += new System.EventHandler(this.BtnTambahBarang_Click);
            // 
            // btnEditBarang
            // 
            this.btnEditBarang.BackColor = System.Drawing.Color.LightBlue;
            this.btnEditBarang.Location = new System.Drawing.Point(250, 65);
            this.btnEditBarang.Name = "btnEditBarang";
            this.btnEditBarang.Size = new System.Drawing.Size(150, 30);
            this.btnEditBarang.TabIndex = 20;
            this.btnEditBarang.Text = "Edit Barang";
            this.btnEditBarang.UseVisualStyleBackColor = false;
            this.btnEditBarang.Click += new System.EventHandler(this.BtnEditBarang_Click);
            // 
            // btnHapusBarang
            // 
            this.btnHapusBarang.BackColor = System.Drawing.Color.LightCoral;
            this.btnHapusBarang.Location = new System.Drawing.Point(250, 105);
            this.btnHapusBarang.Name = "btnHapusBarang";
            this.btnHapusBarang.Size = new System.Drawing.Size(150, 30);
            this.btnHapusBarang.TabIndex = 21;
            this.btnHapusBarang.Text = "Hapus Barang";
            this.btnHapusBarang.UseVisualStyleBackColor = false;
            this.btnHapusBarang.Click += new System.EventHandler(this.BtnHapusBarang_Click);
            // 
            // btnTambahKeranjang
            // 
            this.btnTambahKeranjang.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnTambahKeranjang.Location = new System.Drawing.Point(200, 360);
            this.btnTambahKeranjang.Name = "btnTambahKeranjang";
            this.btnTambahKeranjang.Size = new System.Drawing.Size(200, 35);
            this.btnTambahKeranjang.TabIndex = 22;
            this.btnTambahKeranjang.Text = "Tambah ke Keranjang";
            this.btnTambahKeranjang.UseVisualStyleBackColor = false;
            this.btnTambahKeranjang.Click += new System.EventHandler(this.BtnTambahKeranjang_Click);
            // 
            // btnHapusItem
            // 
            this.btnHapusItem.BackColor = System.Drawing.Color.LightCoral;
            this.btnHapusItem.Location = new System.Drawing.Point(15, 255);
            this.btnHapusItem.Name = "btnHapusItem";
            this.btnHapusItem.Size = new System.Drawing.Size(180, 35);
            this.btnHapusItem.TabIndex = 23;
            this.btnHapusItem.Text = "Hapus Item Terpilih";
            this.btnHapusItem.UseVisualStyleBackColor = false;
            this.btnHapusItem.Click += new System.EventHandler(this.BtnHapusItem_Click);
            // 
            // btnHitung
            // 
            this.btnHitung.Location = new System.Drawing.Point(240, 85);
            this.btnHitung.Name = "btnHitung";
            this.btnHitung.Size = new System.Drawing.Size(120, 30);
            this.btnHitung.TabIndex = 24;
            this.btnHitung.Text = "Hitung Kembali";
            this.btnHitung.UseVisualStyleBackColor = true;
            this.btnHitung.Click += new System.EventHandler(this.BtnHitung_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.LightGray;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(20, 180);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(180, 40);
            this.btnReset.TabIndex = 25;
            this.btnReset.Text = "Reset Transaksi";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);
            // 
            // btnSimpan
            // 
            this.btnSimpan.BackColor = System.Drawing.Color.LightGreen;
            this.btnSimpan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSimpan.Location = new System.Drawing.Point(220, 180);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(180, 40);
            this.btnSimpan.TabIndex = 26;
            this.btnSimpan.Text = "Simpan Transaksi";
            this.btnSimpan.UseVisualStyleBackColor = false;
            this.btnSimpan.Click += new System.EventHandler(this.BtnSimpan_Click);
            // 
            // cmbBarang
            // 
            this.cmbBarang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBarang.FormattingEnabled = true;
            this.cmbBarang.Location = new System.Drawing.Point(120, 317);
            this.cmbBarang.Name = "cmbBarang";
            this.cmbBarang.Size = new System.Drawing.Size(250, 28);
            this.cmbBarang.TabIndex = 27;
            // 
            // panelKiri
            // 
            this.panelKiri.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelKiri.Controls.Add(this.groupBox1);
            this.panelKiri.Controls.Add(this.label8);
            this.panelKiri.Controls.Add(this.label9);
            this.panelKiri.Controls.Add(this.cmbBarang);
            this.panelKiri.Controls.Add(this.txtJumlah);
            this.panelKiri.Controls.Add(this.btnTambahKeranjang);
            this.panelKiri.Controls.Add(this.dgvBarang);
            this.panelKiri.Controls.Add(this.label1);
            this.panelKiri.Location = new System.Drawing.Point(20, 60);
            this.panelKiri.Name = "panelKiri";
            this.panelKiri.Size = new System.Drawing.Size(600, 420);
            this.panelKiri.TabIndex = 28;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtKode);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtNama);
            this.groupBox1.Controls.Add(this.btnHapusBarang);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.btnEditBarang);
            this.groupBox1.Controls.Add(this.txtHarga);
            this.groupBox1.Controls.Add(this.btnTambahBarang);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtStok);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Location = new System.Drawing.Point(15, 250);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(420, 190);
            this.groupBox1.TabIndex = 29;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Manajemen Barang";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(440, 320);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 20);
            this.label8.TabIndex = 28;
            this.label8.Text = "Jumlah:";
            // 
            // panelKanan
            // 
            this.panelKanan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelKanan.Controls.Add(this.panelPembayaran);
            this.panelKanan.Controls.Add(this.btnHapusItem);
            this.panelKanan.Controls.Add(this.dgvKeranjang);
            this.panelKanan.Controls.Add(this.label6);
            this.panelKanan.Location = new System.Drawing.Point(640, 60);
            this.panelKanan.Name = "panelKanan";
            this.panelKanan.Size = new System.Drawing.Size(600, 420);
            this.panelKanan.TabIndex = 29;
            // 
            // panelPembayaran
            // 
            this.panelPembayaran.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelPembayaran.Controls.Add(this.label7);
            this.panelPembayaran.Controls.Add(this.lblTotal);
            this.panelPembayaran.Controls.Add(this.btnSimpan);
            this.panelPembayaran.Controls.Add(this.lblKembali);
            this.panelPembayaran.Controls.Add(this.btnReset);
            this.panelPembayaran.Controls.Add(this.txtBayar);
            this.panelPembayaran.Controls.Add(this.btnHitung);
            this.panelPembayaran.Controls.Add(this.label10);
            this.panelPembayaran.Location = new System.Drawing.Point(15, 300);
            this.panelPembayaran.Name = "panelPembayaran";
            this.panelPembayaran.Size = new System.Drawing.Size(570, 110);
            this.panelPembayaran.TabIndex = 30;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(20, 10);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(142, 20);
            this.label7.TabIndex = 27;
            this.label7.Text = "PROSES PEMBAYARAN";
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.labelTitle.Location = new System.Drawing.Point(20, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(221, 38);
            this.labelTitle.TabIndex = 30;
            this.labelTitle.Text = "INPUT TRANSAKSI";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1260, 500);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.panelKanan);
            this.Controls.Add(this.panelKiri);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kasir Sederhana";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBarang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).EndInit();
            this.panelKiri.ResumeLayout(false);
            this.panelKiri.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panelKanan.ResumeLayout(false);
            this.panelKanan.PerformLayout();
            this.panelPembayaran.ResumeLayout(false);
            this.panelPembayaran.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvBarang;
        private System.Windows.Forms.DataGridView dgvKeranjang;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblKembali;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtKode;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.TextBox txtHarga;
        private System.Windows.Forms.TextBox txtStok;
        private System.Windows.Forms.TextBox txtJumlah;
        private System.Windows.Forms.TextBox txtBayar;
        private System.Windows.Forms.Button btnTambahBarang;
        private System.Windows.Forms.Button btnEditBarang;
        private System.Windows.Forms.Button btnHapusBarang;
        private System.Windows.Forms.Button btnTambahKeranjang;
        private System.Windows.Forms.Button btnHapusItem;
        private System.Windows.Forms.Button btnHitung;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.ComboBox cmbBarang;
        private System.Windows.Forms.Panel panelKiri;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panelKanan;
        private System.Windows.Forms.Panel panelPembayaran;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label labelTitle;
    }
}