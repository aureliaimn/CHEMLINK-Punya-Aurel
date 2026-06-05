using System;

namespace CHEMLINK.Views.Interfaces
{
    public interface ILoginView
    {
        string Username { get; set; }
        string Password { get; set; }
        event EventHandler LoginEvent;
        void ShowMessage(string message);
        void HideView();
        void ShowView();
    }
}
