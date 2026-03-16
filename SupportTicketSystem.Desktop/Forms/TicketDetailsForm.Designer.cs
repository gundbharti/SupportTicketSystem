namespace SupportTicketSystem.Desktop.Forms
{
    partial class TicketDetailsForm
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
            IbITicketNumber1 = new Label();
            lblSubject1 = new Label();
            IbIPriority1 = new Label();
            IbIStatus1 = new Label();
            lblCreatedDate1 = new Label();
            lblAssignedTo1 = new Label();
            dgvComments = new DataGridView();
            label1 = new Label();
            txtComment = new TextBox();
            button1 = new Button();
            lblTicketNumber = new Label();
            lblPriority = new Label();
            lblSubject = new Label();
            lblStatus = new Label();
            lblCreatedDate = new Label();
            lblAssignedTo = new Label();
            cmbAssignTo = new Label();
            cmbAssign = new ComboBox();
            btnAssign = new Button();
            label2 = new Label();
            cmbStatus = new ComboBox();
            btnUpdateStatus = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvComments).BeginInit();
            SuspendLayout();
            // 
            // IbITicketNumber1
            // 
            IbITicketNumber1.AutoSize = true;
            IbITicketNumber1.Location = new Point(63, 9);
            IbITicketNumber1.Name = "IbITicketNumber1";
            IbITicketNumber1.Size = new Size(106, 20);
            IbITicketNumber1.TabIndex = 0;
            IbITicketNumber1.Text = "Ticket Number";
            IbITicketNumber1.Click += lblTicketNumber_Click;
            // 
            // lblSubject1
            // 
            lblSubject1.AutoSize = true;
            lblSubject1.Location = new Point(61, 29);
            lblSubject1.Name = "lblSubject1";
            lblSubject1.Size = new Size(58, 20);
            lblSubject1.TabIndex = 1;
            lblSubject1.Text = "Subject";
            // 
            // IbIPriority1
            // 
            IbIPriority1.AutoSize = true;
            IbIPriority1.Location = new Point(63, 49);
            IbIPriority1.Name = "IbIPriority1";
            IbIPriority1.Size = new Size(56, 20);
            IbIPriority1.TabIndex = 2;
            IbIPriority1.Text = "Priority";
            // 
            // IbIStatus1
            // 
            IbIStatus1.AutoSize = true;
            IbIStatus1.Location = new Point(61, 69);
            IbIStatus1.Name = "IbIStatus1";
            IbIStatus1.Size = new Size(49, 20);
            IbIStatus1.TabIndex = 3;
            IbIStatus1.Text = "Status";
            IbIStatus1.Click += IbIStatus_Click;
            // 
            // lblCreatedDate1
            // 
            lblCreatedDate1.AutoSize = true;
            lblCreatedDate1.Location = new Point(61, 89);
            lblCreatedDate1.Name = "lblCreatedDate1";
            lblCreatedDate1.Size = new Size(97, 20);
            lblCreatedDate1.TabIndex = 4;
            lblCreatedDate1.Text = "Created Date";
            // 
            // lblAssignedTo1
            // 
            lblAssignedTo1.AutoSize = true;
            lblAssignedTo1.Location = new Point(63, 109);
            lblAssignedTo1.Name = "lblAssignedTo1";
            lblAssignedTo1.Size = new Size(89, 20);
            lblAssignedTo1.TabIndex = 5;
            lblAssignedTo1.Text = "Assigned To";
            // 
            // dgvComments
            // 
            dgvComments.AllowUserToAddRows = false;
            dgvComments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvComments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvComments.Location = new Point(102, 216);
            dgvComments.Name = "dgvComments";
            dgvComments.ReadOnly = true;
            dgvComments.RowHeadersWidth = 51;
            dgvComments.Size = new Size(300, 94);
            dgvComments.TabIndex = 6;
            dgvComments.CellContentClick += dgvComments_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(63, 353);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 7;
            label1.Text = "Comment";
            // 
            // txtComment
            // 
            txtComment.Location = new Point(143, 328);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(200, 60);
            txtComment.TabIndex = 8;
            // 
            // button1
            // 
            button1.Location = new Point(132, 409);
            button1.Name = "button1";
            button1.Size = new Size(142, 29);
            button1.TabIndex = 9;
            button1.Text = "Add Comment";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnAddComment_Click;
            // 
            // lblTicketNumber
            // 
            lblTicketNumber.AutoSize = true;
            lblTicketNumber.Location = new Point(229, 9);
            lblTicketNumber.Name = "lblTicketNumber";
            lblTicketNumber.Size = new Size(15, 20);
            lblTicketNumber.TabIndex = 10;
            lblTicketNumber.Text = "-";
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Location = new Point(229, 49);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(15, 20);
            lblPriority.TabIndex = 12;
            lblPriority.Text = "-";
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(229, 29);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(15, 20);
            lblSubject.TabIndex = 13;
            lblSubject.Text = "-";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(229, 69);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(15, 20);
            lblStatus.TabIndex = 14;
            lblStatus.Text = "-";
            // 
            // lblCreatedDate
            // 
            lblCreatedDate.AutoSize = true;
            lblCreatedDate.Location = new Point(229, 89);
            lblCreatedDate.Name = "lblCreatedDate";
            lblCreatedDate.Size = new Size(15, 20);
            lblCreatedDate.TabIndex = 15;
            lblCreatedDate.Text = "-";
            // 
            // lblAssignedTo
            // 
            lblAssignedTo.AutoSize = true;
            lblAssignedTo.Location = new Point(229, 109);
            lblAssignedTo.Name = "lblAssignedTo";
            lblAssignedTo.Size = new Size(15, 20);
            lblAssignedTo.TabIndex = 16;
            lblAssignedTo.Text = "-";
            // 
            // cmbAssignTo
            // 
            cmbAssignTo.AutoSize = true;
            cmbAssignTo.Location = new Point(61, 144);
            cmbAssignTo.Name = "cmbAssignTo";
            cmbAssignTo.Size = new Size(72, 20);
            cmbAssignTo.TabIndex = 17;
            cmbAssignTo.Text = "Assign To";
            // 
            // cmbAssign
            // 
            cmbAssign.FormattingEnabled = true;
            cmbAssign.Location = new Point(180, 136);
            cmbAssign.Name = "cmbAssign";
            cmbAssign.Size = new Size(151, 28);
            cmbAssign.TabIndex = 18;
            // 
            // btnAssign
            // 
            btnAssign.Location = new Point(387, 135);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(94, 29);
            btnAssign.TabIndex = 19;
            btnAssign.Text = "Assign";
            btnAssign.UseVisualStyleBackColor = true;
            btnAssign.Click += btnAssign_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(63, 174);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 20;
            label2.Text = "Change Status";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(180, 174);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(151, 28);
            cmbStatus.TabIndex = 21;
            cmbStatus.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.Location = new Point(387, 170);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(124, 29);
            btnUpdateStatus.TabIndex = 22;
            btnUpdateStatus.Text = "Update Status";
            btnUpdateStatus.UseVisualStyleBackColor = true;
            btnUpdateStatus.Click += btnUpdateStatus_Click;
            // 
            // TicketDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnUpdateStatus);
            Controls.Add(cmbStatus);
            Controls.Add(label2);
            Controls.Add(btnAssign);
            Controls.Add(cmbAssign);
            Controls.Add(cmbAssignTo);
            Controls.Add(lblAssignedTo);
            Controls.Add(lblCreatedDate);
            Controls.Add(lblStatus);
            Controls.Add(lblSubject);
            Controls.Add(lblPriority);
            Controls.Add(lblTicketNumber);
            Controls.Add(button1);
            Controls.Add(txtComment);
            Controls.Add(label1);
            Controls.Add(dgvComments);
            Controls.Add(lblAssignedTo1);
            Controls.Add(lblCreatedDate1);
            Controls.Add(IbIStatus1);
            Controls.Add(IbIPriority1);
            Controls.Add(lblSubject1);
            Controls.Add(IbITicketNumber1);
            Name = "TicketDetailsForm";
            Text = "TicketDetailsForm";
            Load += TicketDetailsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvComments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label IbITicketNumber1;
        private Label lblSubject1;
        private Label IbIPriority1;
        private Label IbIStatus1;
        private Label lblCreatedDate1;
        private Label lblAssignedTo1;
        private DataGridView dgvComments;
        private Label label1;
        private TextBox txtComment;
        private Button button1;
        private Label lblTicketNumber;
        private Label lblPriority;
        private Label lblSubject;
        private Label lblStatus;
        private Label lblCreatedDate;
        private Label lblAssignedTo;
        private Label cmbAssignTo;
        private ComboBox cmbAssign;
        private Button btnAssign;
        private Label label2;
        private ComboBox cmbStatus;
        private Button btnUpdateStatus;
    }
}