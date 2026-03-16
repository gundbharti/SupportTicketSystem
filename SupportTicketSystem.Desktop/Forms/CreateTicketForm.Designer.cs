namespace SupportTicketSystem.Desktop.Forms
{
    partial class CreateTicketForm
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
            lable1 = new Label();
            label1 = new Label();
            txtSubject = new TextBox();
            txtDescription = new TextBox();
            label2 = new Label();
            cmbPriority = new ComboBox();
            btnSubmit = new Button();
            SuspendLayout();
            // 
            // lable1
            // 
            lable1.AutoSize = true;
            lable1.Location = new Point(47, 45);
            lable1.Name = "lable1";
            lable1.Size = new Size(58, 20);
            lable1.TabIndex = 0;
            lable1.Text = "Subject";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 128);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 1;
            label1.Text = "Description";
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(172, 38);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(125, 27);
            txtSubject.TabIndex = 2;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(172, 98);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(125, 80);
            txtDescription.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 209);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 4;
            label2.Text = "Priority";
            // 
            // cmbPriority
            // 
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Location = new Point(172, 206);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(151, 28);
            cmbPriority.TabIndex = 5;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(125, 297);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(94, 29);
            btnSubmit.TabIndex = 6;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // CreateTicketForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSubmit);
            Controls.Add(cmbPriority);
            Controls.Add(label2);
            Controls.Add(txtDescription);
            Controls.Add(txtSubject);
            Controls.Add(label1);
            Controls.Add(lable1);
            Name = "CreateTicketForm";
            Text = "CreateTicketForm";
            Load += CreateTicketForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lable1;
        private Label label1;
        private TextBox txtSubject;
        private TextBox txtDescription;
        private Label label2;
        private ComboBox cmbPriority;
        private Button btnSubmit;
    }
}