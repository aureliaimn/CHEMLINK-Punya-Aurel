using System;
using CHEMLINK.Views.Interfaces;

namespace CHEMLINK.Controllers
{
    public class MainController
    {
        private readonly IMainView _view;

        public MainController(IMainView view)
        {
            _view = view;
            _view.ShowDashboardEvent += ShowDashboard;
            _view.ShowTransaksiEvent += ShowTransaksi;
            _view.ShowKatalogProdukEvent += ShowKatalogProduk;
            _view.ShowManajemenKasirEvent += ShowManajemenKasir;
            _view.ShowManajemenSupplierEvent += ShowManajemenSupplier;
            _view.ShowLaporanEvent += ShowLaporan;
            _view.ShowNotifikasiEvent += ShowNotifikasi;
        }

        private void ShowDashboard(object sender, EventArgs e) { }
        private void ShowTransaksi(object sender, EventArgs e) { }
        private void ShowKatalogProduk(object sender, EventArgs e) { }
        private void ShowManajemenKasir(object sender, EventArgs e) { }
        private void ShowManajemenSupplier(object sender, EventArgs e) { }
        private void ShowLaporan(object sender, EventArgs e) { }
        private void ShowNotifikasi(object sender, EventArgs e) { }
    }
}
