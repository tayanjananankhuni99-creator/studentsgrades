namespace StudentGrades
{
    partial class Dashboard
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
            DgGrades = new DataGridView();
            Select = new DataGridViewTextBoxColumn();
            txtEmail = new TextBox();
            txtFname = new TextBox();
            txtLname = new TextBox();
            BtnUpdates = new Button();
            ((System.ComponentModel.ISupportInitialize)DgGrades).BeginInit();
            SuspendLayout();
            // 
            // DgGrades
            // 
            DgGrades.AllowUserToAddRows = false;
            DgGrades.AllowUserToDeleteRows = false;
            DgGrades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgGrades.Columns.AddRange(new DataGridViewColumn[] { Select });
            DgGrades.Location = new Point(31, 66);
            DgGrades.Name = "DgGrades";
            DgGrades.ReadOnly = true;
            DgGrades.Size = new Size(435, 282);
            DgGrades.TabIndex = 0;
            DgGrades.CellContentClick += DgGrades_CellContentClick;
            // 
            // Select
            // 
            Select.HeaderText = "Select";
            Select.Name = "Select";
            Select.ReadOnly = true;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(506, 66);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(253, 49);
            txtEmail.TabIndex = 1;
            // 
            // txtFname
            // 
            txtFname.Location = new Point(506, 186);
            txtFname.Multiline = true;
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(253, 49);
            txtFname.TabIndex = 2;
            // 
            // txtLname
            // 
            txtLname.Location = new Point(506, 294);
            txtLname.Multiline = true;
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(253, 49);
            txtLname.TabIndex = 3;
            // 
            // BtnUpdates
            // 
            BtnUpdates.Location = new Point(787, 66);
            BtnUpdates.Name = "BtnUpdates";
            BtnUpdates.Size = new Size(104, 277);
            BtnUpdates.TabIndex = 4;
            BtnUpdates.Text = "Update";
            BtnUpdates.UseVisualStyleBackColor = true;
            BtnUpdates.Click += BtnUpdates_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 380);
            Controls.Add(BtnUpdates);
            Controls.Add(txtLname);
            Controls.Add(txtFname);
            Controls.Add(txtEmail);
            Controls.Add(DgGrades);
            Name = "Dashboard";
            Text = "Dashboard";
            Load += Dashboard_Load;
            ((System.ComponentModel.ISupportInitialize)DgGrades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView DgGrades;
        private TextBox txtEmail;
        private TextBox txtFname;
        private TextBox txtLname;
        private DataGridViewTextBoxColumn Select;
        private Button BtnUpdates;
    }
}