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
    public partial class TicketDetailsForm : Form
    {
        Ticket _ticket;
        User _user;
        public TicketDetailsForm(Ticket ticket, User user)
        {
            InitializeComponent();
            _ticket = ticket;
            _user = user;
        }

        private void dgvComments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void LoadTicketDetails()
        {
            ApiService api = new ApiService();

            var details = await api.GetTicketDetails(_ticket.TicketId);

            lblTicketNumber.Text = details.Ticket.TicketNumber;
            lblSubject.Text = details.Ticket.Subject;
            lblPriority.Text = details.Ticket.Priority;
            lblStatus.Text = details.Ticket.Status;
            lblCreatedDate.Text = details.Ticket.CreatedDate.ToString("dd-MM-yyyy HH:mm");

            lblAssignedTo.Text = details.Ticket.AssignedTo?.ToString() ?? "-";

            dgvComments.DataSource = details.Comments;
            dgvComments.Columns["CommentId"].Visible = false;

            dgvComments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvComments.RowHeadersVisible = false;
        }

        private void TicketDetailsForm_Load(object sender, EventArgs e)
        {
            cmbAssign.Items.Add(_user.Username);
            cmbAssign.SelectedIndex = 0;

            cmbStatus.Items.Add("Open");
            cmbStatus.Items.Add("In Progress");
            cmbStatus.Items.Add("Closed");

            cmbStatus.SelectedIndex = 0;
            LoadTicketDetails();
        }

        private async void btnAddComment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtComment.Text))
            {
                MessageBox.Show("Please enter a comment");
                return;
            }


            ApiService api = new ApiService();

            AddCommentDto comment = new AddCommentDto
            {
                TicketId = _ticket.TicketId,
                Comment = txtComment.Text,
                CreatedBy = _user.Id
            };

            bool success = await api.AddComment(comment);

            if (success)
            {
                MessageBox.Show("Comment added successfully");

                txtComment.Clear();

                LoadTicketDetails(); // refresh comments
            }
            else
            {
                MessageBox.Show("Failed to add comment");
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void btnAssign_Click(object sender, EventArgs e)
        {
            ApiService api = new ApiService();

            AssignTicketDto request = new AssignTicketDto
            {
                TicketId = _ticket.TicketId,
                AdminId = _user.Id
            };

            bool success = await api.AssignTicket(request);

            if (success)
            {
                MessageBox.Show("Ticket assigned successfully");
                lblAssignedTo.Text = _user.Username;
                LoadTicketDetails();
            }
        }



        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            ApiService api = new ApiService();

            UpdateStatusDto request = new UpdateStatusDto
            {
                TicketId = _ticket.TicketId,
                NewStatus = cmbStatus.Text,
                UpdatedBy = _user.Id
            };

            bool success = await api.UpdateStatus(request);

            if (success)
            {
                MessageBox.Show("Status updated successfully");
                LoadTicketDetails();
            }
        }



        private void IbIStatus_Click(object sender, EventArgs e)
        {

        }

        private void lblTicketNumber_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
