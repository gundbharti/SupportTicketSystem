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
    public partial class CreateTicketForm : Form
    {
        User _user;

        public CreateTicketForm(User user)
        {
            InitializeComponent();
            _user = user;
        }

        private void CreateTicketForm_Load(object sender, EventArgs e)
        {
            cmbPriority.Items.Add("Low");
            cmbPriority.Items.Add("Medium");
            cmbPriority.Items.Add("High");

            cmbPriority.SelectedIndex = 0;
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            ApiService api = new ApiService();

            CreateTicketDto ticket = new CreateTicketDto
            {
                Subject = txtSubject.Text,
                Description = txtDescription.Text,
                Priority = cmbPriority.Text,
                CreatedBy = _user.Id
            };

            bool success = await api.CreateTicket(ticket);

            if (success)
            {
                MessageBox.Show("Ticket created successfully");
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to create ticket");
            }
        }
    }
}
