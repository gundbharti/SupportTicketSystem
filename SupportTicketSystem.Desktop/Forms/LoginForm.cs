using SupportTicketSystem.Desktop.Models;
using SupportTicketSystem.Desktop.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SupportTicketSystem.Desktop.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }



        private async void btnLogin_Click(object sender, EventArgs e)
        {
            ApiService api = new ApiService();

            LoginDto login = new LoginDto
            {
                Username = txtUsername.Text,
                Password = txtPassword.Text
            };

            var user = await api.Login(login);

            if (user == null)
            {
                MessageBox.Show("Invalid username or password");
                return;
            }

            TicketListForm form = new TicketListForm(user);
            form.Show();
            this.Hide();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
