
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
using SupportTicketSystem.Desktop.Models;




namespace SupportTicketSystem.Desktop.Forms    
{
    public partial class TicketListForm : Form
    {
        User _user;

        public TicketListForm(User user)
        {
            InitializeComponent();
            _user = user;
        }

        private async Task LoadTickets()
        {
            ApiService api = new ApiService();

            var tickets = await api.GetTickets(_user.Id, _user.Role);

            dvgTickets.DataSource = tickets;

            dvgTickets.Columns["TicketId"].Visible = false;
            dvgTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private async void TicketListForm_LoadAsync(object sender, EventArgs e)
        {
            await  LoadTickets();
        }


        private void btnCreateTicket_Click(object sender, EventArgs e)
        {
            CreateTicketForm form = new(_user);
            form.ShowDialog();

            LoadTickets();
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            if (dvgTickets.CurrentRow == null)
            {
                MessageBox.Show("Please select a ticket");
                return;
            }

            Ticket ticket = (Ticket)dvgTickets.CurrentRow.DataBoundItem;

            TicketDetailsForm form = new TicketDetailsForm(ticket, _user);

            form.ShowDialog();
        }
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadTickets();
        }
    }
}
