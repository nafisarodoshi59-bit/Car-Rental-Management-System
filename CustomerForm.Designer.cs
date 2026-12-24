namespace CarRentalManagement.Forms
{
    partial class CustomerForm
    {
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnFare = new System.Windows.Forms.Button();
            this.btnMap = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblFrom = new System.Windows.Forms.Label();
            this.txtFrom = new System.Windows.Forms.TextBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnCall = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // The Call a Ride page design. Every clickable part is a real WinForms Button
            // (or a TextBox) in the place where the page paints that part, so a
            // double-click in Visual Studio Design view opens its code.
            // Only Button, TextBox, CheckBox and DataGridView open code on double-click;
            // a Panel or Label does not. Keep that rule if you add a part here.
            // In the running app these parts are hidden; RideScreen paints the page.
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(60, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(136, 31);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Call a ride";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(170, 158, 208);
            this.lblSub.Location = new System.Drawing.Point(60, 60);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(198, 17);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Nusrat, your car comes to you.";
            //
            // btnLogout  (handler: hotLogout_Click)
            //
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(44, 30, 78);
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(200, 190, 230);
            this.btnLogout.Location = new System.Drawing.Point(294, 30);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(86, 30);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.hotLogout_Click);
            //
            // lblFrom
            //
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(170, 158, 208);
            this.lblFrom.Location = new System.Drawing.Point(20, 98);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(36, 15);
            this.lblFrom.TabIndex = 3;
            this.lblFrom.Text = "From";
            //
            // txtFrom  (handler: hotMap_Click)
            //
            this.txtFrom.BackColor = System.Drawing.Color.FromArgb(255, 253, 252, 255);
            this.txtFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFrom.ForeColor = System.Drawing.Color.FromArgb(36, 28, 58);
            this.txtFrom.Location = new System.Drawing.Point(70, 92);
            this.txtFrom.Multiline = true;
            this.txtFrom.Name = "txtFrom";
            this.txtFrom.Size = new System.Drawing.Size(310, 26);
            this.txtFrom.TabIndex = 4;
            this.txtFrom.Text = "Gulshan 1";
            this.txtFrom.TextChanged += new System.EventHandler(this.hotMap_Click);
            this.txtFrom.Click += new System.EventHandler(this.hotMap_Click);
            //
            // lblTo
            //
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(170, 158, 208);
            this.lblTo.Location = new System.Drawing.Point(20, 134);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(21, 15);
            this.lblTo.TabIndex = 5;
            this.lblTo.Text = "To";
            //
            // txtTo  (handler: hotMap_Click)
            //
            this.txtTo.BackColor = System.Drawing.Color.FromArgb(255, 253, 252, 255);
            this.txtTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTo.ForeColor = System.Drawing.Color.FromArgb(36, 28, 58);
            this.txtTo.Location = new System.Drawing.Point(70, 128);
            this.txtTo.Multiline = true;
            this.txtTo.Name = "txtTo";
            this.txtTo.Size = new System.Drawing.Size(310, 26);
            this.txtTo.TabIndex = 6;
            this.txtTo.Text = "Mirpur";
            this.txtTo.TextChanged += new System.EventHandler(this.hotMap_Click);
            this.txtTo.Click += new System.EventHandler(this.hotMap_Click);
            //
            // btnMap  (handler: hotMap_Click) - the map of Dhaka
            //
            this.btnMap.BackColor = System.Drawing.Color.FromArgb(20, 33, 43);
            this.btnMap.FlatAppearance.BorderSize = 0;
            this.btnMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMap.ForeColor = System.Drawing.Color.FromArgb(200, 190, 230);
            this.btnMap.Location = new System.Drawing.Point(20, 168);
            this.btnMap.Name = "btnMap";
            this.btnMap.Size = new System.Drawing.Size(360, 476);
            this.btnMap.TabIndex = 7;
            this.btnMap.Text = "DHAKA\r\n\r\nUttara · Gulshan\r\nMirpur · Banani\r\nDhanmondi · Motijheel\r\nSadarghat\r\n\r\n(map of Dhaka)";
            this.btnMap.UseVisualStyleBackColor = false;
            this.btnMap.Click += new System.EventHandler(this.hotMap_Click);
            //
            // btnFare  (handler: hotFare_Click) - route and fare card on the map
            //
            this.btnFare.BackColor = System.Drawing.Color.FromArgb(26, 20, 46);
            this.btnFare.FlatAppearance.BorderSize = 0;
            this.btnFare.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFare.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFare.ForeColor = System.Drawing.Color.White;
            this.btnFare.Location = new System.Drawing.Point(34, 576);
            this.btnFare.Name = "btnFare";
            this.btnFare.Size = new System.Drawing.Size(332, 54);
            this.btnFare.TabIndex = 8;
            this.btnFare.Text = "Gulshan 1  →  Mirpur\r\n18 minutes · 7 km   ·   ৳ 1,200";
            this.btnFare.UseVisualStyleBackColor = false;
            this.btnFare.Click += new System.EventHandler(this.hotFare_Click);
            //
            // lblStatus
            //
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(170, 158, 208);
            this.lblStatus.Location = new System.Drawing.Point(20, 656);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(360, 20);
            this.lblStatus.TabIndex = 9;
            this.lblStatus.Text = "Tap CALL RIDE to find a car near you.";
            //
            // btnCall  (handler: hotCall_Click)
            //
            this.btnCall.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.btnCall.FlatAppearance.BorderSize = 0;
            this.btnCall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCall.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCall.ForeColor = System.Drawing.Color.White;
            this.btnCall.Location = new System.Drawing.Point(20, 682);
            this.btnCall.Name = "btnCall";
            this.btnCall.Size = new System.Drawing.Size(360, 58);
            this.btnCall.TabIndex = 10;
            this.btnCall.Text = "CALL RIDE";
            this.btnCall.UseVisualStyleBackColor = false;
            this.btnCall.Click += new System.EventHandler(this.hotCall_Click);
            //
            // CustomerForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(20, 13, 40);
            this.ClientSize = new System.Drawing.Size(400, 760);
            // btnFare is added FIRST, so it sits in FRONT of btnMap (the fare card on the map).
            this.Controls.Add(this.btnFare);
            this.Controls.Add(this.btnMap);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.txtFrom);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.txtTo);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnCall);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(360, 560);
            this.Name = "CustomerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "On The Go - Call a ride";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnFare;
        private System.Windows.Forms.Button btnMap;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.TextBox txtFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.TextBox txtTo;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnCall;
    }
}
