using System;
using CHEMLINK.Views.Interfaces;
using CHEMLINK.Models;

namespace CHEMLINK.Controllers
{
    public class LoginController
    {
        private readonly ILoginView _view;

        public LoginController(ILoginView view)
        {
            _view = view;
            _view.LoginEvent += Login;
        }

        private void Login(object sender, EventArgs e)
        {
            if (_view.Username == "admin" && _view.Password == "admin")
            {
                _view.HideView();
                _view.ShowMessage("Login Berhasil!");
            }
            else
            {
                _view.ShowMessage("Kredensial tidak valid.");
            }
        }
    }
}
