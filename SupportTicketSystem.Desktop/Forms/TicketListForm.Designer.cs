namespace SupportTicketSystem.Desktop.Forms
{
    partial class TicketListForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dvgTickets = new DataGridView();
            btnRefresh = new Button();
            btnDetails = new Button();
            label1 = new Label();
            btnCreateTicket = new Button();
            ((System.ComponentModel.ISupportInitialize)dvgTickets).BeginInit();
            SuspendLayout();
            // 
            // dvgTickets
            // 
            dvgTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgTickets.Dock = DockStyle.Top;
            dvgTickets.Location = new Point(0, 0);
            dvgTickets.Name = "dvgTickets";
            dvgTickets.RowHeadersWidth = 51;
            dvgTickets.Size = new Size(800, 200);
            dvgTickets.TabIndex = 0;
            Load += TicketListForm_LoadAsync;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(559, 295);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(134, 44);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnDetails
            // 
            btnDetails.Location = new Point(304, 293);
            btnDetails.Name = "btnDetails";
            btnDetails.Size = new Size(134, 46);
            btnDetails.TabIndex = 2;
            btnDetails.Text = "View Details";
            btnDetails.UseVisualStyleBackColor = true;
            btnDetails.Click += btnDetails_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 203);
            label1.Name = "label1";
            label1.Padding = new Padding(5);
            label1.Size = new Size(84, 30);
            label1.TabIndex = 3;
            label1.Text = "Ticket List";
            // 
            // btnCreateTicket
            // 
            btnCreateTicket.Location = new Point(68, 295);
            btnCreateTicket.Name = "btnCreateTicket";
            btnCreateTicket.Size = new Size(126, 44);
            btnCreateTicket.TabIndex = 4;
            btnCreateTicket.Text = "Create Ticket";
            btnCreateTicket.UseVisualStyleBackColor = true;
            btnCreateTicket.Click += btnCreateTicket_Click;
            // 
            // TicketListForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCreateTicket);
            Controls.Add(label1);
            Controls.Add(btnDetails);
            Controls.Add(btnRefresh);
            Controls.Add(dvgTickets);
            Name = "TicketListForm";
            Text = "TicketListForm";
            
            ((System.ComponentModel.ISupportInitialize)dvgTickets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dvgTickets;
        private Button btnRefresh;
        private Button btnDetails;
        private Label label1;
        private Button btnCreateTicket;
    }
}