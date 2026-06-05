using System;

namespace CHEMLINK.Views.Interfaces
{
    public interface IMainView
    {
        event EventHandler ShowDashboardEvent;
        event EventHandler ShowTransaksiEvent;
        event EventHandler ShowKatalogProdukEvent;
        event EventHandler ShowManajemenKasirEvent;
        event EventHandler ShowManajemenSupplierEvent;
        event EventHandler ShowLaporanEvent;
        event EventHandler ShowNotifikasiEvent;
        
        void ShowMessage(string message);
        void ShowView();
        void HideView();
    }
}
