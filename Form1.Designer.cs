namespace GUITravel
{
    partial class Form1
    {
       
        private System.ComponentModel.IContainer components = null;

        
        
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
            this.TabControl = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.labelPhone = new System.Windows.Forms.Label();
            this.labelEmail = new System.Windows.Forms.Label();
            this.labelLastName = new System.Windows.Forms.Label();
            this.labelFirstName = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.AddClient = new System.Windows.Forms.Button();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.dataGridViewClients = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dataGridViewTours = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.labelComboTours = new System.Windows.Forms.Label();
            this.labelComboClients = new System.Windows.Forms.Label();
            this.btnBookTour = new System.Windows.Forms.Button();
            this.dataGridViewBookings = new System.Windows.Forms.DataGridView();
            this.comboBoxTours = new System.Windows.Forms.ComboBox();
            this.comboBoxClients = new System.Windows.Forms.ComboBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.btnShowActiveClients = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewActiveClients = new System.Windows.Forms.DataGridView();
            this.dataGridViewAvailableTours = new System.Windows.Forms.DataGridView();
            this.btnShowAvailableTours = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnCheckAvailability = new System.Windows.Forms.Button();
            this.TabControl.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClients)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTours)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBookings)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewActiveClients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAvailableTours)).BeginInit();
            this.SuspendLayout();
            // 
            // TabControl
            // 
            this.TabControl.Controls.Add(this.tabPage1);
            this.TabControl.Controls.Add(this.tabPage2);
            this.TabControl.Controls.Add(this.tabPage3);
            this.TabControl.Controls.Add(this.tabPage4);
            this.TabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabControl.Location = new System.Drawing.Point(0, 0);
            this.TabControl.Name = "TabControl";
            this.TabControl.SelectedIndex = 0;
            this.TabControl.Size = new System.Drawing.Size(800, 450);
            this.TabControl.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.labelPhone);
            this.tabPage1.Controls.Add(this.labelEmail);
            this.tabPage1.Controls.Add(this.labelLastName);
            this.tabPage1.Controls.Add(this.labelFirstName);
            this.tabPage1.Controls.Add(this.txtPhone);
            this.tabPage1.Controls.Add(this.txtEmail);
            this.tabPage1.Controls.Add(this.AddClient);
            this.tabPage1.Controls.Add(this.txtLastName);
            this.tabPage1.Controls.Add(this.txtFirstName);
            this.tabPage1.Controls.Add(this.dataGridViewClients);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 424);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Clients";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // labelPhone
            // 
            this.labelPhone.AutoSize = true;
            this.labelPhone.Location = new System.Drawing.Point(207, 390);
            this.labelPhone.Name = "labelPhone";
            this.labelPhone.Size = new System.Drawing.Size(38, 13);
            this.labelPhone.TabIndex = 13;
            this.labelPhone.Text = "Phone";
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Location = new System.Drawing.Point(24, 390);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(32, 13);
            this.labelEmail.TabIndex = 12;
            this.labelEmail.Text = "Email";
            // 
            // labelLastName
            // 
            this.labelLastName.AutoSize = true;
            this.labelLastName.Location = new System.Drawing.Point(207, 344);
            this.labelLastName.Name = "labelLastName";
            this.labelLastName.Size = new System.Drawing.Size(58, 13);
            this.labelLastName.TabIndex = 11;
            this.labelLastName.Text = "Last Name";
            // 
            // labelFirstName
            // 
            this.labelFirstName.AutoSize = true;
            this.labelFirstName.Location = new System.Drawing.Point(24, 344);
            this.labelFirstName.Name = "labelFirstName";
            this.labelFirstName.Size = new System.Drawing.Size(57, 13);
            this.labelFirstName.TabIndex = 10;
            this.labelFirstName.Text = "First Name";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(271, 387);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(100, 20);
            this.txtPhone.TabIndex = 9;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(87, 387);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(100, 20);
            this.txtEmail.TabIndex = 8;
            // 
            // AddClient
            // 
            this.AddClient.Location = new System.Drawing.Point(633, 344);
            this.AddClient.Name = "AddClient";
            this.AddClient.Size = new System.Drawing.Size(122, 40);
            this.AddClient.TabIndex = 7;
            this.AddClient.Text = "Add Client";
            this.AddClient.UseVisualStyleBackColor = true;
            this.AddClient.Click += new System.EventHandler(this.AddClient_Click);
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(271, 341);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(100, 20);
            this.txtLastName.TabIndex = 4;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(87, 341);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(100, 20);
            this.txtFirstName.TabIndex = 3;
            // 
            // dataGridViewClients
            // 
            this.dataGridViewClients.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridViewClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewClients.Location = new System.Drawing.Point(3, 3);
            this.dataGridViewClients.Name = "dataGridViewClients";
            this.dataGridViewClients.Size = new System.Drawing.Size(800, 300);
            this.dataGridViewClients.TabIndex = 0;
            this.dataGridViewClients.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewClients_CellContentClick);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dataGridViewTours);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(792, 424);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Tours";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGridViewTours
            // 
            this.dataGridViewTours.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTours.GridColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridViewTours.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewTours.Name = "dataGridViewTours";
            this.dataGridViewTours.Size = new System.Drawing.Size(800, 300);
            this.dataGridViewTours.TabIndex = 2;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.labelComboTours);
            this.tabPage3.Controls.Add(this.labelComboClients);
            this.tabPage3.Controls.Add(this.btnBookTour);
            this.tabPage3.Controls.Add(this.dataGridViewBookings);
            this.tabPage3.Controls.Add(this.comboBoxTours);
            this.tabPage3.Controls.Add(this.comboBoxClients);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(792, 424);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Bookings";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // labelComboTours
            // 
            this.labelComboTours.AutoSize = true;
            this.labelComboTours.Location = new System.Drawing.Point(359, 360);
            this.labelComboTours.Name = "labelComboTours";
            this.labelComboTours.Size = new System.Drawing.Size(34, 13);
            this.labelComboTours.TabIndex = 11;
            this.labelComboTours.Text = "Tours";
            // 
            // labelComboClients
            // 
            this.labelComboClients.AutoSize = true;
            this.labelComboClients.Location = new System.Drawing.Point(20, 360);
            this.labelComboClients.Name = "labelComboClients";
            this.labelComboClients.Size = new System.Drawing.Size(38, 13);
            this.labelComboClients.TabIndex = 10;
            this.labelComboClients.Text = "Clients";
            // 
            // btnBookTour
            // 
            this.btnBookTour.Location = new System.Drawing.Point(671, 345);
            this.btnBookTour.Name = "btnBookTour";
            this.btnBookTour.Size = new System.Drawing.Size(89, 32);
            this.btnBookTour.TabIndex = 9;
            this.btnBookTour.Text = "Book Tour";
            this.btnBookTour.UseVisualStyleBackColor = true;
            this.btnBookTour.Click += new System.EventHandler(this.btnBookTour_Click_1);
            // 
            // dataGridViewBookings
            // 
            this.dataGridViewBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBookings.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewBookings.Name = "dataGridViewBookings";
            this.dataGridViewBookings.Size = new System.Drawing.Size(800, 300);
            this.dataGridViewBookings.TabIndex = 8;
            // 
            // comboBoxTours
            // 
            this.comboBoxTours.FormattingEnabled = true;
            this.comboBoxTours.Location = new System.Drawing.Point(399, 352);
            this.comboBoxTours.Name = "comboBoxTours";
            this.comboBoxTours.Size = new System.Drawing.Size(224, 21);
            this.comboBoxTours.TabIndex = 7;
            // 
            // comboBoxClients
            // 
            this.comboBoxClients.FormattingEnabled = true;
            this.comboBoxClients.Location = new System.Drawing.Point(64, 352);
            this.comboBoxClients.Name = "comboBoxClients";
            this.comboBoxClients.Size = new System.Drawing.Size(248, 21);
            this.comboBoxClients.TabIndex = 6;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.btnCheckAvailability);
            this.tabPage4.Controls.Add(this.btnRefresh);
            this.tabPage4.Controls.Add(this.btnShowAvailableTours);
            this.tabPage4.Controls.Add(this.dataGridViewAvailableTours);
            this.tabPage4.Controls.Add(this.dataGridViewActiveClients);
            this.tabPage4.Controls.Add(this.label1);
            this.tabPage4.Controls.Add(this.btnShowActiveClients);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(792, 424);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Reports";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // btnShowActiveClients
            // 
            this.btnShowActiveClients.Location = new System.Drawing.Point(8, 45);
            this.btnShowActiveClients.Name = "btnShowActiveClients";
            this.btnShowActiveClients.Size = new System.Drawing.Size(146, 32);
            this.btnShowActiveClients.TabIndex = 0;
            this.btnShowActiveClients.Text = "Show Active Clients";
            this.btnShowActiveClients.UseVisualStyleBackColor = true;
            this.btnShowActiveClients.Click += new System.EventHandler(this.btnShowActiveClients_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(44, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Other Menus";
            // 
            // dataGridViewActiveClients
            // 
            this.dataGridViewActiveClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewActiveClients.Location = new System.Drawing.Point(187, 25);
            this.dataGridViewActiveClients.Name = "dataGridViewActiveClients";
            this.dataGridViewActiveClients.Size = new System.Drawing.Size(597, 66);
            this.dataGridViewActiveClients.TabIndex = 2;
            this.dataGridViewActiveClients.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewActiveClients_CellContentClick);
            // 
            // dataGridViewAvailableTours
            // 
            this.dataGridViewAvailableTours.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewAvailableTours.Location = new System.Drawing.Point(187, 97);
            this.dataGridViewAvailableTours.Name = "dataGridViewAvailableTours";
            this.dataGridViewAvailableTours.Size = new System.Drawing.Size(597, 64);
            this.dataGridViewAvailableTours.TabIndex = 3;
            // 
            // btnShowAvailableTours
            // 
            this.btnShowAvailableTours.Location = new System.Drawing.Point(8, 111);
            this.btnShowAvailableTours.Name = "btnShowAvailableTours";
            this.btnShowAvailableTours.Size = new System.Drawing.Size(146, 32);
            this.btnShowAvailableTours.TabIndex = 4;
            this.btnShowAvailableTours.Text = "Show Available Tours";
            this.btnShowAvailableTours.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(341, 374);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnCheckAvailability
            // 
            this.btnCheckAvailability.Location = new System.Drawing.Point(8, 186);
            this.btnCheckAvailability.Name = "btnCheckAvailability";
            this.btnCheckAvailability.Size = new System.Drawing.Size(146, 28);
            this.btnCheckAvailability.TabIndex = 6;
            this.btnCheckAvailability.Text = "Check Availability";
            this.btnCheckAvailability.UseVisualStyleBackColor = true;
            this.btnCheckAvailability.Click += new System.EventHandler(this.btnCheckAvailability_Click);
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.TabControl);
            this.Name = "Form1";
            this.Text = "Travel Application Managment System";
            this.TabControl.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClients)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTours)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBookings)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewActiveClients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAvailableTours)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl TabControl;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.DataGridView dataGridViewClients;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button AddClient;
        private System.Windows.Forms.Label labelPhone;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.Label labelLastName;
        private System.Windows.Forms.Label labelFirstName;
        private System.Windows.Forms.DataGridView dataGridViewTours;
        private System.Windows.Forms.Button btnBookTour;
        private System.Windows.Forms.DataGridView dataGridViewBookings;
        private System.Windows.Forms.ComboBox comboBoxTours;
        private System.Windows.Forms.ComboBox comboBoxClients;
        private System.Windows.Forms.Label labelComboTours;
        private System.Windows.Forms.Label labelComboClients;
        private System.Windows.Forms.Button btnShowActiveClients;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewAvailableTours;
        private System.Windows.Forms.DataGridView dataGridViewActiveClients;
        private System.Windows.Forms.Button btnShowAvailableTours;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnCheckAvailability;
    }
}

