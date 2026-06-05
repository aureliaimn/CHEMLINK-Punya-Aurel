using System;
using System.Windows.Forms;
using CHEMLINK.Views;
using CHEMLINK.Controllers;

namespace CHEMLINK
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            var loginView = new LoginForm();
            var loginController = new LoginController(loginView);
            
            Application.Run(loginView);
        }
    }
}
