using System;
using System.Drawing;
using System.Windows.Forms;
using CHEMLINK.Views.Interfaces;

namespace CHEMLINK.Views
{
    public class LoginForm : Form, ILoginView
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        
        public string Username { get => txtUsername.Text; set => txtUsername.Text = value; }
        public string Password { get => txtPassword.Text; set => txtPassword.Text = value; }
        public event EventHandler LoginEvent;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "ChemLink - Login Operator";
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label { Text = "ChemLink", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Top, Height = 100, TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.SeaGreen };
            
            txtUsername = new TextBox { Location = new Point(50, 180), Width = 280 };
            txtPassword = new TextBox { Location = new Point(50, 240), Width = 280, PasswordChar = '*' };
            
            btnLogin = new Button { Text = "LOGIN SYSTEM", Location = new Point(50, 300), Width = 280, Height = 40, BackColor = Color.SeaGreen, ForeColor = Color.White };
            btnLogin.Click += delegate { LoginEvent?.Invoke(this, EventArgs.Empty); };

            this.Controls.Add(btnLogin);
            this.Controls.Add(txtPassword);
            this.Controls.Add(new Label { Text = "Password", Location = new Point(50, 220), AutoSize = true });
            this.Controls.Add(txtUsername);
            this.Controls.Add(new Label { Text = "Username", Location = new Point(50, 160), AutoSize = true });
            this.Controls.Add(lblTitle);
        }

        public void ShowMessage(string message) => MessageBox.Show(message);
        public void HideView() => this.Hide();
        public void ShowView() => this.Show();
    }
}
