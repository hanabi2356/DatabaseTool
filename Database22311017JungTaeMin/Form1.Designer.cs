namespace Database22311017JungTaeMin
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlConnection = new Panel();
            lblServer = new Label();
            txtServer = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            lblUser = new Label();
            txtUser = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblDatabase = new Label();
            txtDatabase = new TextBox();
            btnConnect = new Button();
            lblStatus = new Label();
            lstTables = new ListBox();
            pnlQuery = new Panel();
            txtQuery = new TextBox();
            btnRun = new Button();
            dgvResult = new DataGridView();
            pnlConnection.SuspendLayout();
            pnlQuery.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResult).BeginInit();
            SuspendLayout();
            // 
            // pnlConnection
            // 
            pnlConnection.Controls.Add(lblServer);
            pnlConnection.Controls.Add(txtServer);
            pnlConnection.Controls.Add(lblPort);
            pnlConnection.Controls.Add(txtPort);
            pnlConnection.Controls.Add(lblUser);
            pnlConnection.Controls.Add(txtUser);
            pnlConnection.Controls.Add(lblPassword);
            pnlConnection.Controls.Add(txtPassword);
            pnlConnection.Controls.Add(lblDatabase);
            pnlConnection.Controls.Add(txtDatabase);
            pnlConnection.Controls.Add(btnConnect);
            pnlConnection.Controls.Add(lblStatus);
            pnlConnection.Dock = DockStyle.Top;
            pnlConnection.Location = new Point(0, 0);
            pnlConnection.Name = "pnlConnection";
            pnlConnection.Size = new Size(1000, 60);
            pnlConnection.TabIndex = 3;
            // 
            // lblServer
            // 
            lblServer.AutoSize = true;
            lblServer.Location = new Point(10, 8);
            lblServer.Name = "lblServer";
            lblServer.Size = new Size(40, 15);
            lblServer.TabIndex = 0;
            lblServer.Text = "Server";
            // 
            // txtServer
            // 
            txtServer.Location = new Point(10, 26);
            txtServer.Name = "txtServer";
            txtServer.Size = new Size(120, 23);
            txtServer.TabIndex = 1;
            txtServer.Text = "localhost";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(140, 8);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(29, 15);
            lblPort.TabIndex = 2;
            lblPort.Text = "Port";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(140, 26);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(60, 23);
            txtPort.TabIndex = 3;
            txtPort.Text = "3306";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(210, 8);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(30, 15);
            lblUser.TabIndex = 4;
            lblUser.Text = "User";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(210, 26);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(100, 23);
            txtUser.TabIndex = 5;
            txtUser.Text = "root";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(320, 8);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(57, 15);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(320, 26);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(100, 23);
            txtPassword.TabIndex = 7;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblDatabase
            // 
            lblDatabase.AutoSize = true;
            lblDatabase.Location = new Point(430, 8);
            lblDatabase.Name = "lblDatabase";
            lblDatabase.Size = new Size(56, 15);
            lblDatabase.TabIndex = 8;
            lblDatabase.Text = "Database";
            // 
            // txtDatabase
            // 
            txtDatabase.Location = new Point(430, 26);
            txtDatabase.Name = "txtDatabase";
            txtDatabase.Size = new Size(120, 23);
            txtDatabase.TabIndex = 9;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(560, 25);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(80, 25);
            btnConnect.TabIndex = 10;
            btnConnect.Text = "연결";
            btnConnect.Click += btnConnect_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(650, 30);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(63, 15);
            lblStatus.TabIndex = 11;
            lblStatus.Text = "연결 안 됨";
            // 
            // lstTables
            // 
            lstTables.Dock = DockStyle.Left;
            lstTables.Location = new Point(0, 60);
            lstTables.Name = "lstTables";
            lstTables.Size = new Size(200, 540);
            lstTables.TabIndex = 2;
            lstTables.SelectedIndexChanged += lstTables_SelectedIndexChanged;
            // 
            // pnlQuery
            // 
            pnlQuery.Controls.Add(txtQuery);
            pnlQuery.Controls.Add(btnRun);
            pnlQuery.Dock = DockStyle.Top;
            pnlQuery.Location = new Point(200, 60);
            pnlQuery.Name = "pnlQuery";
            pnlQuery.Padding = new Padding(4);
            pnlQuery.Size = new Size(800, 32);
            pnlQuery.TabIndex = 1;
            // 
            // txtQuery
            // 
            txtQuery.Dock = DockStyle.Fill;
            txtQuery.Location = new Point(4, 4);
            txtQuery.Name = "txtQuery";
            txtQuery.Size = new Size(712, 23);
            txtQuery.TabIndex = 0;
            // 
            // btnRun
            // 
            btnRun.Dock = DockStyle.Right;
            btnRun.Location = new Point(716, 4);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(80, 24);
            btnRun.TabIndex = 1;
            btnRun.Text = "실행";
            btnRun.Click += btnRun_Click;
            // 
            // dgvResult
            // 
            dgvResult.AllowUserToAddRows = false;
            dgvResult.AllowUserToDeleteRows = false;
            dgvResult.Dock = DockStyle.Fill;
            dgvResult.Location = new Point(200, 92);
            dgvResult.Name = "dgvResult";
            dgvResult.ReadOnly = true;
            dgvResult.Size = new Size(800, 508);
            dgvResult.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(dgvResult);
            Controls.Add(pnlQuery);
            Controls.Add(lstTables);
            Controls.Add(pnlConnection);
            Name = "Form1";
            Text = "Database Tool";
            pnlConnection.ResumeLayout(false);
            pnlConnection.PerformLayout();
            pnlQuery.ResumeLayout(false);
            pnlQuery.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResult).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlConnection;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblDatabase;
        private System.Windows.Forms.TextBox txtDatabase;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ListBox lstTables;
        private System.Windows.Forms.Panel pnlQuery;
        private System.Windows.Forms.TextBox txtQuery;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.DataGridView dgvResult;
    }
}
