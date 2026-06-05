using System;
using System.Drawing;
using System.Windows.Forms;
using CHEMLINK.Views.Interfaces;

namespace CHEMLINK.Views
{
    public class Form1 : Form, IMainView
    {
        public event EventHandler ShowDashboardEvent;
        public event EventHandler ShowTransaksiEvent;
        public event EventHandler ShowKatalogProdukEvent;
        public event EventHandler ShowManajemenKasirEvent;
        public event EventHandler ShowManajemenSupplierEvent;
        public event EventHandler ShowLaporanEvent;
        public event EventHandler ShowNotifikasiEvent;

        private Panel mainPanel;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "ChemLink - Manajemen Kios Pertanian v2.0";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel sidebar = new Panel { Dock = DockStyle.Left, Width = 200, BackColor = Color.ForestGreen };
            mainPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            Button btnDashboard = CreateNavButton("Dashboard", 50);
            Button btnTransaksi = CreateNavButton("Transaksi", 100);
            Button btnKatalog = CreateNavButton("Katalog Produk", 150);
            Button btnKasir = CreateNavButton("Manajemen Kasir", 200);
            Button btnSupplier = CreateNavButton("Manajemen Supplier", 250);
            Button btnLaporan = CreateNavButton("Laporan", 300);
            Button btnNotif = CreateNavButton("Notifikasi", 350);

            btnDashboard.Click += (s, e) => { ShowDashboardEvent?.Invoke(this, EventArgs.Empty); LoadContent(CreateDashboardContent()); };
            btnTransaksi.Click += (s, e) => { ShowTransaksiEvent?.Invoke(this, EventArgs.Empty); LoadContent(new Label { Text = "Point of Sales (Transaksi Kasir)\n\nFitur Kasir Menyusul...", AutoSize = true, Font = new Font("Segoe UI", 16) }); };
            btnKatalog.Click += (s, e) => { ShowKatalogProdukEvent?.Invoke(this, EventArgs.Empty); LoadContent(CreateKatalogContent()); };
            btnKasir.Click += (s, e) => { ShowManajemenKasirEvent?.Invoke(this, EventArgs.Empty); LoadContent(CreateManajemenKasirContent()); };
            btnSupplier.Click += (s, e) => { ShowManajemenSupplierEvent?.Invoke(this, EventArgs.Empty); LoadContent(new Label { Text = "Manajemen Mitra Supplier", AutoSize = true, Font = new Font("Segoe UI", 16) }); };
            btnLaporan.Click += (s, e) => { ShowLaporanEvent?.Invoke(this, EventArgs.Empty); LoadContent(CreateLaporanContent()); };
            btnNotif.Click += (s, e) => { ShowNotifikasiEvent?.Invoke(this, EventArgs.Empty); LoadContent(CreateNotifikasiContent()); };

            sidebar.Controls.AddRange(new Control[] { btnNotif, btnLaporan, btnSupplier, btnKasir, btnKatalog, btnTransaksi, btnDashboard });
            
            this.Controls.Add(mainPanel);
            this.Controls.Add(sidebar);

            // Load dashboard by default
            LoadContent(CreateDashboardContent());
        }

        private Button CreateNavButton(string text, int top)
        {
            return new Button
            {
                Text = text,
                Top = top,
                Left = 0,
                Width = 200,
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
        }

        private void LoadContent(Control content)
        {
            mainPanel.Controls.Clear();
            content.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(content);
        }

        // ================= UI Generators for Features ================= //

        private Control CreateDashboardContent()
        {
            Panel pnl = new Panel { Padding = new Padding(20) };
            Label lblTitle = new Label { Text = "Ringkasan Dashboard & Notifikasi", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.ForestGreen, AutoSize = true };
            pnl.Controls.Add(lblTitle);
            return pnl;
        }

        private Control CreateKatalogContent()
        {
            Panel pnl = new Panel { Padding = new Padding(20) };
            Label lblTitle = new Label { Text = "Katalog Obat Pertanian", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.ForestGreen, AutoSize = true };
            
            // Feature #1: Search Bar
            Label lblSearch = new Label { Text = "Cari:", Location = new Point(20, 60), AutoSize = true };
            TextBox txtSearch = new TextBox { Location = new Point(60, 60), Width = 200 };
            ComboBox cmbSearchBy = new ComboBox { Location = new Point(270, 60), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSearchBy.Items.AddRange(new string[] { "Nama Produk", "Kategori" });
            cmbSearchBy.SelectedIndex = 0;
            Button btnSearch = new Button { Text = "Cari", Location = new Point(400, 58), BackColor = Color.ForestGreen, ForeColor = Color.White };

            // Feature #2: DataGridView with "Keterangan"
            DataGridView dgv = new DataGridView { Location = new Point(20, 100), Width = 700, Height = 400, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, AllowUserToAddRows = false };
            dgv.Columns.Add("Id", "Id");
            dgv.Columns.Add("Name", "Name");
            dgv.Columns.Add("Category", "Category");
            dgv.Columns.Add("Stock", "Stock");
            dgv.Columns.Add("Price", "Price");
            dgv.Columns.Add("Keterangan", "Keterangan"); // New Column at the end

            pnl.Controls.AddRange(new Control[] { lblTitle, lblSearch, txtSearch, cmbSearchBy, btnSearch, dgv });
            return pnl;
        }

        private Control CreateManajemenKasirContent()
        {
            Panel pnl = new Panel { Padding = new Padding(20) };
            Label lblTitle = new Label { Text = "Pengaturan Akun Operator (Kasir)", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.ForestGreen, AutoSize = true };
            
            // Feature #4: Tambah Kasir Form
            GroupBox gbAdd = new GroupBox { Text = "Tambah Kasir Baru", Location = new Point(20, 60), Size = new Size(500, 150) };
            gbAdd.Controls.Add(new Label { Text = "Username:", Location = new Point(10, 30), AutoSize = true });
            gbAdd.Controls.Add(new TextBox { Location = new Point(100, 30), Width = 150 });
            gbAdd.Controls.Add(new Label { Text = "Password:", Location = new Point(10, 60), AutoSize = true });
            gbAdd.Controls.Add(new TextBox { Location = new Point(100, 60), Width = 150, PasswordChar = '*' });
            gbAdd.Controls.Add(new Label { Text = "Nama Lengkap:", Location = new Point(10, 90), AutoSize = true });
            gbAdd.Controls.Add(new TextBox { Location = new Point(100, 90), Width = 150 });
            gbAdd.Controls.Add(new Button { Text = "Tambah Kasir", Location = new Point(270, 88), BackColor = Color.ForestGreen, ForeColor = Color.White, Width = 100 });

            DataGridView dgv = new DataGridView { Location = new Point(20, 230), Width = 700, Height = 300, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.Columns.Add("Username", "Username");
            dgv.Columns.Add("Role", "Role");
            dgv.Columns.Add("FullName", "FullName");

            pnl.Controls.AddRange(new Control[] { lblTitle, gbAdd, dgv });
            return pnl;
        }

        private Control CreateLaporanContent()
        {
            Panel pnl = new Panel { Padding = new Padding(20) };
            Label lblTitle = new Label { Text = "Laporan Analitik", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.ForestGreen, AutoSize = true };
            
            // Feature #6: Sub-menus for Laporan
            TabControl tcLaporan = new TabControl { Location = new Point(20, 60), Size = new Size(700, 500) };
            TabPage tpKeuangan = new TabPage("Laporan Keuangan");
            tpKeuangan.Controls.Add(new Label { Text = "Laporan Penjualan Agrokimia", Location = new Point(10, 10), AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) });
            
            TabPage tpKasir = new TabPage("Laporan dari Kasir");
            tpKasir.Controls.Add(new Label { Text = "Laporan Kinerja Kasir", Location = new Point(10, 10), AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) });

            tcLaporan.TabPages.Add(tpKeuangan);
            tcLaporan.TabPages.Add(tpKasir);

            pnl.Controls.AddRange(new Control[] { lblTitle, tcLaporan });
            return pnl;
        }

        private Control CreateNotifikasiContent()
        {
            Panel pnl = new Panel { Padding = new Padding(20) };
            Label lblTitle = new Label { Text = "Pusat Notifikasi", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.ForestGreen, AutoSize = true };
            
            // Feature #7: Notification Page
            Label lblDesc = new Label { Text = "Menampilkan notifikasi stok bertambah (dari Admin) dan stok berkurang (dari Kasir).", Location = new Point(20, 60), AutoSize = true };

            DataGridView dgv = new DataGridView { Location = new Point(20, 100), Width = 700, Height = 400, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, AllowUserToAddRows = false };
            dgv.Columns.Add("Tipe", "Tipe Notifikasi");
            dgv.Columns.Add("Pesan", "Detail Pesan");
            dgv.Columns.Add("Waktu", "Waktu");

            pnl.Controls.AddRange(new Control[] { lblTitle, lblDesc, dgv });
            return pnl;
        }

        public void ShowMessage(string message) => MessageBox.Show(message);
        public void HideView() => this.Hide();
        public void ShowView() => this.Show();
    }
}
