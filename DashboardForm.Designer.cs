namespace CarRentalManagement.Forms
{
    partial class DashboardForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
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
            this.railPanel = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnNavUsers = new System.Windows.Forms.Button();
            this.btnNavCars = new System.Windows.Forms.Button();
            this.btnNavTrips = new System.Windows.Forms.Button();
            this.btnNavPayments = new System.Windows.Forms.Button();
            this.btnNavReports = new System.Windows.Forms.Button();
            this.btnNavSettings = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnSession = new System.Windows.Forms.Button();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblChip = new System.Windows.Forms.Label();
            this.btnStatRides = new System.Windows.Forms.Button();
            this.btnStatMoney = new System.Windows.Forms.Button();
            this.btnStatCommission = new System.Windows.Forms.Button();
            this.btnStatOnTrip = new System.Windows.Forms.Button();
            this.panelLogins = new System.Windows.Forms.Panel();
            this.btnLoginsTitle = new System.Windows.Forms.Button();
            this.btnLoginsChip = new System.Windows.Forms.Button();
            this.gridLogins = new System.Windows.Forms.DataGridView();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.railPanel.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.panelLogins.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridLogins)).BeginInit();
            this.SuspendLayout();
            //
            // The dashboard design (Super Admin). Every clickable part is a real WinForms
            // Button (or the table grid) in the place where the page paints that part, so
            // a double-click in Visual Studio Design view opens its code.
            // Only Button, TextBox, CheckBox and DataGridView open code on double-click;
            // a Panel or Label does not. Keep that rule if you add a part here.
            // In the running app these parts are hidden; DashboardScreen paints the page.
            //
            // railPanel - the left rail: brand, menu, log out, signed-in box
            //
            this.railPanel.BackColor = System.Drawing.Color.FromArgb(44, 30, 78);
            this.railPanel.Controls.Add(this.lblBrand);
            this.railPanel.Controls.Add(this.lblBrandSub);
            this.railPanel.Controls.Add(this.btnNavDashboard);
            this.railPanel.Controls.Add(this.btnNavUsers);
            this.railPanel.Controls.Add(this.btnNavCars);
            this.railPanel.Controls.Add(this.btnNavTrips);
            this.railPanel.Controls.Add(this.btnNavPayments);
            this.railPanel.Controls.Add(this.btnNavReports);
            this.railPanel.Controls.Add(this.btnNavSettings);
            this.railPanel.Controls.Add(this.btnLogout);
            this.railPanel.Controls.Add(this.btnSession);
            this.railPanel.Location = new System.Drawing.Point(0, 0);
            this.railPanel.Name = "railPanel";
            this.railPanel.Size = new System.Drawing.Size(232, 740);
            this.railPanel.TabIndex = 0;
            //
            // lblBrand
            //
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(22, 22);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(104, 21);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "On The Go";
            //
            // lblBrandSub
            //
            this.lblBrandSub.AutoSize = true;
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(170, 158, 208);
            this.lblBrandSub.Location = new System.Drawing.Point(24, 48);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(113, 15);
            this.lblBrandSub.TabIndex = 1;
            this.lblBrandSub.Text = "CAR RENTAL SERVICE";
            //
            // btnNavDashboard  (handler: hotNavDashboard_Click) - the current page
            //
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(75, 58, 126);
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(16, 108);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(200, 44);
            this.btnNavDashboard.TabIndex = 2;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.Click += new System.EventHandler(this.hotNavDashboard_Click);
            //
            // btnNavUsers  (handler: hotNavUsers_Click)
            //
            this.btnNavUsers.BackColor = System.Drawing.Color.FromArgb(52, 36, 92);
            this.btnNavUsers.FlatAppearance.BorderSize = 0;
            this.btnNavUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavUsers.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavUsers.ForeColor = System.Drawing.Color.White;
            this.btnNavUsers.Location = new System.Drawing.Point(16, 158);
            this.btnNavUsers.Name = "btnNavUsers";
            this.btnNavUsers.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavUsers.Size = new System.Drawing.Size(200, 44);
            this.btnNavUsers.TabIndex = 3;
            this.btnNavUsers.Text = "Users & Logins";
            this.btnNavUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavUsers.UseVisualStyleBackColor = false;
            this.btnNavUsers.Click += new System.EventHandler(this.hotNavUsers_Click);
            //
            // btnNavCars  (handler: hotNavCars_Click)
            //
            this.btnNavCars.BackColor = System.Drawing.Color.FromArgb(52, 36, 92);
            this.btnNavCars.FlatAppearance.BorderSize = 0;
            this.btnNavCars.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavCars.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavCars.ForeColor = System.Drawing.Color.White;
            this.btnNavCars.Location = new System.Drawing.Point(16, 208);
            this.btnNavCars.Name = "btnNavCars";
            this.btnNavCars.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavCars.Size = new System.Drawing.Size(200, 44);
            this.btnNavCars.TabIndex = 4;
            this.btnNavCars.Text = "Cars";
            this.btnNavCars.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCars.UseVisualStyleBackColor = false;
            this.btnNavCars.Click += new System.EventHandler(this.hotNavCars_Click);
            //
            // btnNavTrips  (handler: hotNavTrips_Click)
            //
            this.btnNavTrips.BackColor = System.Drawing.Color.FromArgb(52, 36, 92);
            this.btnNavTrips.FlatAppearance.BorderSize = 0;
            this.btnNavTrips.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavTrips.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavTrips.ForeColor = System.Drawing.Color.White;
            this.btnNavTrips.Location = new System.Drawing.Point(16, 258);
            this.btnNavTrips.Name = "btnNavTrips";
            this.btnNavTrips.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavTrips.Size = new System.Drawing.Size(200, 44);
            this.btnNavTrips.TabIndex = 5;
            this.btnNavTrips.Text = "Trips";
            this.btnNavTrips.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavTrips.UseVisualStyleBackColor = false;
            this.btnNavTrips.Click += new System.EventHandler(this.hotNavTrips_Click);
            //
            // btnNavPayments  (handler: hotNavPayments_Click)
            //
            this.btnNavPayments.BackColor = System.Drawing.Color.FromArgb(52, 36, 92);
            this.btnNavPayments.FlatAppearance.BorderSize = 0;
            this.btnNavPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPayments.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavPayments.ForeColor = System.Drawing.Color.White;
            this.btnNavPayments.Location = new System.Drawing.Point(16, 308);
            this.btnNavPayments.Name = "btnNavPayments";
            this.btnNavPayments.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavPayments.Size = new System.Drawing.Size(200, 44);
            this.btnNavPayments.TabIndex = 6;
            this.btnNavPayments.Text = "Payments";
            this.btnNavPayments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPayments.UseVisualStyleBackColor = false;
            this.btnNavPayments.Click += new System.EventHandler(this.hotNavPayments_Click);
            //
            // btnNavReports  (handler: hotNavReports_Click)
            //
            this.btnNavReports.BackColor = System.Drawing.Color.FromArgb(52, 36, 92);
            this.btnNavReports.FlatAppearance.BorderSize = 0;
            this.btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavReports.ForeColor = System.Drawing.Color.White;
            this.btnNavReports.Location = new System.Drawing.Point(16, 358);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavReports.Size = new System.Drawing.Size(200, 44);
            this.btnNavReports.TabIndex = 7;
            this.btnNavReports.Text = "Reports";
            this.btnNavReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReports.UseVisualStyleBackColor = false;
            this.btnNavReports.Click += new System.EventHandler(this.hotNavReports_Click);
            //
            // btnNavSettings  (handler: hotNavSettings_Click)
            //
            this.btnNavSettings.BackColor = System.Drawing.Color.FromArgb(52, 36, 92);
            this.btnNavSettings.FlatAppearance.BorderSize = 0;
            this.btnNavSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSettings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavSettings.ForeColor = System.Drawing.Color.White;
            this.btnNavSettings.Location = new System.Drawing.Point(16, 408);
            this.btnNavSettings.Name = "btnNavSettings";
            this.btnNavSettings.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavSettings.Size = new System.Drawing.Size(200, 44);
            this.btnNavSettings.TabIndex = 8;
            this.btnNavSettings.Text = "Settings";
            this.btnNavSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSettings.UseVisualStyleBackColor = false;
            this.btnNavSettings.Click += new System.EventHandler(this.hotNavSettings_Click);
            //
            // btnLogout  (handler: hotLogout_Click)
            //
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(52, 36, 92);
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(170, 158, 208);
            this.btnLogout.Location = new System.Drawing.Point(16, 610);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(200, 40);
            this.btnLogout.TabIndex = 9;
            this.btnLogout.Text = "Log out";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.hotLogout_Click);
            //
            // btnSession  (handler: hotSession_Click) - the signed-in box
            //
            this.btnSession.BackColor = System.Drawing.Color.FromArgb(70, 51, 111);
            this.btnSession.FlatAppearance.BorderSize = 0;
            this.btnSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSession.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSession.ForeColor = System.Drawing.Color.White;
            this.btnSession.Location = new System.Drawing.Point(16, 660);
            this.btnSession.Name = "btnSession";
            this.btnSession.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnSession.Size = new System.Drawing.Size(200, 58);
            this.btnSession.TabIndex = 10;
            this.btnSession.Text = "Sajib\r\nSuper Admin";
            this.btnSession.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSession.UseVisualStyleBackColor = false;
            this.btnSession.Click += new System.EventHandler(this.hotSession_Click);
            //
            // mainPanel - the page next to the rail
            //
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(20, 13, 40);
            this.mainPanel.Controls.Add(this.lblTitle);
            this.mainPanel.Controls.Add(this.lblSub);
            this.mainPanel.Controls.Add(this.lblChip);
            this.mainPanel.Controls.Add(this.btnStatRides);
            this.mainPanel.Controls.Add(this.btnStatMoney);
            this.mainPanel.Controls.Add(this.btnStatCommission);
            this.mainPanel.Controls.Add(this.btnStatOnTrip);
            this.mainPanel.Controls.Add(this.panelLogins);
            this.mainPanel.Location = new System.Drawing.Point(232, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(948, 740);
            this.mainPanel.TabIndex = 1;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(28, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(145, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Dashboard";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(170, 158, 208);
            this.lblSub.Location = new System.Drawing.Point(28, 60);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(403, 17);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Welcome back, Sajib. Every ride, every taka and every login in one place.";
            //
            // lblChip
            //
            this.lblChip.BackColor = System.Drawing.Color.FromArgb(61, 47, 104);
            this.lblChip.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChip.ForeColor = System.Drawing.Color.White;
            this.lblChip.Location = new System.Drawing.Point(756, 28);
            this.lblChip.Name = "lblChip";
            this.lblChip.Size = new System.Drawing.Size(164, 32);
            this.lblChip.TabIndex = 2;
            this.lblChip.Text = "Super Admin";
            this.lblChip.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnStatRides  (handler: hotStatRides_Click) - card "Total Rides"
            //
            this.btnStatRides.BackColor = System.Drawing.Color.FromArgb(42, 31, 74);
            this.btnStatRides.FlatAppearance.BorderSize = 0;
            this.btnStatRides.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStatRides.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatRides.ForeColor = System.Drawing.Color.White;
            this.btnStatRides.Location = new System.Drawing.Point(28, 102);
            this.btnStatRides.Name = "btnStatRides";
            this.btnStatRides.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnStatRides.Size = new System.Drawing.Size(212, 96);
            this.btnStatRides.TabIndex = 3;
            this.btnStatRides.Text = "Total Rides\r\n17\r\nall bookings, app wide";
            this.btnStatRides.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStatRides.UseVisualStyleBackColor = false;
            this.btnStatRides.Click += new System.EventHandler(this.hotStatRides_Click);
            //
            // btnStatMoney  (handler: hotStatMoney_Click) - card "Total Money"
            //
            this.btnStatMoney.BackColor = System.Drawing.Color.FromArgb(42, 31, 74);
            this.btnStatMoney.FlatAppearance.BorderSize = 0;
            this.btnStatMoney.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStatMoney.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatMoney.ForeColor = System.Drawing.Color.White;
            this.btnStatMoney.Location = new System.Drawing.Point(255, 102);
            this.btnStatMoney.Name = "btnStatMoney";
            this.btnStatMoney.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnStatMoney.Size = new System.Drawing.Size(212, 96);
            this.btnStatMoney.TabIndex = 4;
            this.btnStatMoney.Text = "Total Money\r\n৳1,42,500\r\n2 payments still due";
            this.btnStatMoney.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStatMoney.UseVisualStyleBackColor = false;
            this.btnStatMoney.Click += new System.EventHandler(this.hotStatMoney_Click);
            //
            // btnStatCommission  (handler: hotStatCommission_Click) - card "App Commission (25%)"
            //
            this.btnStatCommission.BackColor = System.Drawing.Color.FromArgb(42, 31, 74);
            this.btnStatCommission.FlatAppearance.BorderSize = 0;
            this.btnStatCommission.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStatCommission.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatCommission.ForeColor = System.Drawing.Color.White;
            this.btnStatCommission.Location = new System.Drawing.Point(481, 102);
            this.btnStatCommission.Name = "btnStatCommission";
            this.btnStatCommission.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnStatCommission.Size = new System.Drawing.Size(212, 96);
            this.btnStatCommission.TabIndex = 5;
            this.btnStatCommission.Text = "App Commission (25%)\r\n৳35,625\r\nthe app\'s share of every ride";
            this.btnStatCommission.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStatCommission.UseVisualStyleBackColor = false;
            this.btnStatCommission.Click += new System.EventHandler(this.hotStatCommission_Click);
            //
            // btnStatOnTrip  (handler: hotStatOnTrip_Click) - card "On Trip Now"
            //
            this.btnStatOnTrip.BackColor = System.Drawing.Color.FromArgb(42, 31, 74);
            this.btnStatOnTrip.FlatAppearance.BorderSize = 0;
            this.btnStatOnTrip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStatOnTrip.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatOnTrip.ForeColor = System.Drawing.Color.White;
            this.btnStatOnTrip.Location = new System.Drawing.Point(708, 102);
            this.btnStatOnTrip.Name = "btnStatOnTrip";
            this.btnStatOnTrip.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnStatOnTrip.Size = new System.Drawing.Size(212, 96);
            this.btnStatOnTrip.TabIndex = 6;
            this.btnStatOnTrip.Text = "On Trip Now\r\n2\r\n7 logins · 2 waiting";
            this.btnStatOnTrip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStatOnTrip.UseVisualStyleBackColor = false;
            this.btnStatOnTrip.Click += new System.EventHandler(this.hotStatOnTrip_Click);
            //
            // panelLogins - the "All logins" table panel (title, chip and the grid)
            //
            this.panelLogins.BackColor = System.Drawing.Color.FromArgb(37, 27, 68);
            this.panelLogins.Controls.Add(this.btnLoginsTitle);
            this.panelLogins.Controls.Add(this.btnLoginsChip);
            this.panelLogins.Controls.Add(this.gridLogins);
            this.panelLogins.Location = new System.Drawing.Point(28, 216);
            this.panelLogins.Name = "panelLogins";
            this.panelLogins.Size = new System.Drawing.Size(892, 502);
            this.panelLogins.TabIndex = 7;
            this.panelLogins.Click += new System.EventHandler(this.hotLogins_Click);
            //
            // btnLoginsTitle  (handler: hotLogins_Click)
            //
            this.btnLoginsTitle.BackColor = System.Drawing.Color.FromArgb(37, 27, 68);
            this.btnLoginsTitle.FlatAppearance.BorderSize = 0;
            this.btnLoginsTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoginsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoginsTitle.ForeColor = System.Drawing.Color.White;
            this.btnLoginsTitle.Location = new System.Drawing.Point(14, 8);
            this.btnLoginsTitle.Name = "btnLoginsTitle";
            this.btnLoginsTitle.Size = new System.Drawing.Size(220, 34);
            this.btnLoginsTitle.TabIndex = 0;
            this.btnLoginsTitle.Text = "All logins";
            this.btnLoginsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLoginsTitle.UseVisualStyleBackColor = false;
            this.btnLoginsTitle.Click += new System.EventHandler(this.hotLogins_Click);
            //
            // btnLoginsChip  (handler: hotLogins_Click)
            //
            this.btnLoginsChip.BackColor = System.Drawing.Color.FromArgb(61, 47, 104);
            this.btnLoginsChip.FlatAppearance.BorderSize = 0;
            this.btnLoginsChip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoginsChip.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoginsChip.ForeColor = System.Drawing.Color.FromArgb(170, 158, 208);
            this.btnLoginsChip.Location = new System.Drawing.Point(794, 14);
            this.btnLoginsChip.Name = "btnLoginsChip";
            this.btnLoginsChip.Size = new System.Drawing.Size(78, 26);
            this.btnLoginsChip.TabIndex = 1;
            this.btnLoginsChip.Text = "0 accounts";
            this.btnLoginsChip.UseVisualStyleBackColor = false;
            this.btnLoginsChip.Click += new System.EventHandler(this.hotLogins_Click);
            //
            // gridLogins  (handler: hotLogins_Click) - the columns of the "All logins" table
            //
            this.gridLogins.AllowUserToAddRows = false;
            this.gridLogins.AllowUserToDeleteRows = false;
            this.gridLogins.AllowUserToResizeRows = false;
            this.gridLogins.BackgroundColor = System.Drawing.Color.FromArgb(30, 22, 56);
            this.gridLogins.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridLogins.ColumnHeadersHeight = 34;
            this.gridLogins.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridLogins.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colName,
            this.colEmail,
            this.colRole,
            this.colStatus});
            this.gridLogins.EnableHeadersVisualStyles = false;
            this.gridLogins.Location = new System.Drawing.Point(20, 58);
            this.gridLogins.MultiSelect = false;
            this.gridLogins.Name = "gridLogins";
            this.gridLogins.ReadOnly = true;
            this.gridLogins.RowHeadersVisible = false;
            this.gridLogins.RowTemplate.Height = 40;
            this.gridLogins.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridLogins.Size = new System.Drawing.Size(852, 430);
            this.gridLogins.TabIndex = 2;
            this.gridLogins.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.hotLogins_Click);
            this.gridLogins.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.hotLogins_Click);
            //
            // colName
            //
            this.colName.HeaderText = "Name";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.Width = 240;
            //
            // colEmail
            //
            this.colEmail.HeaderText = "Email / Mobile";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            this.colEmail.Width = 300;
            //
            // colRole
            //
            this.colRole.HeaderText = "Role";
            this.colRole.Name = "colRole";
            this.colRole.ReadOnly = true;
            this.colRole.Width = 150;
            //
            // colStatus
            //
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Width = 160;
            //
            // DashboardForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(20, 13, 40);
            this.ClientSize = new System.Drawing.Size(1180, 740);
            this.Controls.Add(this.railPanel);
            this.Controls.Add(this.mainPanel);
            this.MinimumSize = new System.Drawing.Size(980, 640);
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "On The Go - Super Admin";
            this.railPanel.ResumeLayout(false);
            this.railPanel.PerformLayout();
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.panelLogins.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridLogins)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel railPanel;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavUsers;
        private System.Windows.Forms.Button btnNavCars;
        private System.Windows.Forms.Button btnNavTrips;
        private System.Windows.Forms.Button btnNavPayments;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Button btnNavSettings;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnSession;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblChip;
        private System.Windows.Forms.Button btnStatRides;
        private System.Windows.Forms.Button btnStatMoney;
        private System.Windows.Forms.Button btnStatCommission;
        private System.Windows.Forms.Button btnStatOnTrip;
        private System.Windows.Forms.Panel panelLogins;
        private System.Windows.Forms.Button btnLoginsTitle;
        private System.Windows.Forms.Button btnLoginsChip;
        private System.Windows.Forms.DataGridView gridLogins;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    }
}
