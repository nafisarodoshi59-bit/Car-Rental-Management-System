namespace CarRentalManagement.Forms
{
    partial class LoginForm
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
        /// Required method for Designer support - do not modify the contents of this
        /// method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelCard = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.btnMode = new System.Windows.Forms.Button();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkRemember = new System.Windows.Forms.CheckBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnForgot = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblVia = new System.Windows.Forms.Label();
            this.btnGoogle = new System.Windows.Forms.Button();
            this.btnFacebook = new System.Windows.Forms.Button();
            this.hotCar = new System.Windows.Forms.Button();
            this.btnHelp = new System.Windows.Forms.Button();
            this.btnContact = new System.Windows.Forms.Button();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();
            //
            // The login page design. Every part is a real WinForms control in the place
            // where the page paints that part. Click a part to select it; double-click it
            // to open its handler in LoginForm.cs (hotMode_Click, hotLogin_Click ...).
            // In the running app these parts are hidden; LoginScreen paints the page.
            //
            // panelCard - the light card behind the login parts
            //
            this.panelCard.BackColor = System.Drawing.Color.FromArgb(237, 225, 252);
            this.panelCard.Controls.Add(this.lblBrand);
            this.panelCard.Controls.Add(this.lblBrandSub);
            this.panelCard.Controls.Add(this.lblLogin);
            this.panelCard.Controls.Add(this.btnMode);
            this.panelCard.Controls.Add(this.txtEmail);
            this.panelCard.Controls.Add(this.txtPassword);
            this.panelCard.Controls.Add(this.chkRemember);
            this.panelCard.Controls.Add(this.btnCreate);
            this.panelCard.Controls.Add(this.btnForgot);
            this.panelCard.Controls.Add(this.btnLogin);
            this.panelCard.Controls.Add(this.lblVia);
            this.panelCard.Controls.Add(this.btnGoogle);
            this.panelCard.Controls.Add(this.btnFacebook);
            this.panelCard.Controls.Add(this.hotCar);
            this.panelCard.Location = new System.Drawing.Point(35, 127);
            this.panelCard.Name = "panelCard";
            this.panelCard.Size = new System.Drawing.Size(330, 514);
            this.panelCard.TabIndex = 0;
            //
            // lblBrand
            //
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(36, 28, 58);
            this.lblBrand.Location = new System.Drawing.Point(24, 22);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(140, 30);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "On The Go";
            //
            // lblBrandSub
            //
            this.lblBrandSub.AutoSize = true;
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(124, 107, 166);
            this.lblBrandSub.Location = new System.Drawing.Point(26, 56);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(113, 15);
            this.lblBrandSub.TabIndex = 1;
            this.lblBrandSub.Text = "CAR RENTAL SERVICE";
            //
            // lblLogin
            //
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb(36, 28, 58);
            this.lblLogin.Location = new System.Drawing.Point(22, 98);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(83, 36);
            this.lblLogin.TabIndex = 2;
            this.lblLogin.Text = "Login";
            //
            // btnMode  (handler: hotMode_Click)
            //
            this.btnMode.BackColor = System.Drawing.Color.FromArgb(237, 225, 252);
            this.btnMode.FlatAppearance.BorderSize = 0;
            this.btnMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMode.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMode.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.btnMode.Location = new System.Drawing.Point(142, 98);
            this.btnMode.Name = "btnMode";
            this.btnMode.Size = new System.Drawing.Size(164, 44);
            this.btnMode.TabIndex = 3;
            this.btnMode.Text = "Use mobile";
            this.btnMode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnMode.UseVisualStyleBackColor = false;
            this.btnMode.Click += new System.EventHandler(this.hotMode_Click);
            //
            // txtEmail  (handler: hotEmail_Click)
            //
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(36, 28, 58);
            this.txtEmail.Location = new System.Drawing.Point(24, 156);
            this.txtEmail.Multiline = true;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "Email or Mobile";
            this.txtEmail.Size = new System.Drawing.Size(282, 48);
            this.txtEmail.TabIndex = 4;
            this.txtEmail.TextChanged += new System.EventHandler(this.hotEmail_Click);
            this.txtEmail.Click += new System.EventHandler(this.hotEmail_Click);
            //
            // txtPassword  (handler: hotPassword_Click)
            //
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(36, 28, 58);
            this.txtPassword.Location = new System.Drawing.Point(24, 220);
            this.txtPassword.Multiline = true;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Password";
            this.txtPassword.Size = new System.Drawing.Size(282, 48);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.hotPassword_Click);
            this.txtPassword.Click += new System.EventHandler(this.hotPassword_Click);
            //
            // chkRemember  (handler: hotRemember_Click)
            //
            this.chkRemember.AutoSize = true;
            this.chkRemember.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRemember.ForeColor = System.Drawing.Color.FromArgb(107, 92, 148);
            this.chkRemember.Location = new System.Drawing.Point(24, 274);
            this.chkRemember.Name = "chkRemember";
            this.chkRemember.Size = new System.Drawing.Size(104, 19);
            this.chkRemember.TabIndex = 6;
            this.chkRemember.Text = "Remember me";
            this.chkRemember.UseVisualStyleBackColor = true;
            this.chkRemember.CheckedChanged += new System.EventHandler(this.hotRemember_Click);
            this.chkRemember.Click += new System.EventHandler(this.hotRemember_Click);
            //
            // btnCreate  (handler: hotCreate_Click)
            //
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(237, 225, 252);
            this.btnCreate.FlatAppearance.BorderSize = 0;
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreate.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.btnCreate.Location = new System.Drawing.Point(24, 302);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(152, 22);
            this.btnCreate.TabIndex = 7;
            this.btnCreate.Text = "Create account";
            this.btnCreate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.hotCreate_Click);
            //
            // btnForgot  (handler: hotForgot_Click)
            //
            this.btnForgot.BackColor = System.Drawing.Color.FromArgb(237, 225, 252);
            this.btnForgot.FlatAppearance.BorderSize = 0;
            this.btnForgot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnForgot.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnForgot.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.btnForgot.Location = new System.Drawing.Point(179, 302);
            this.btnForgot.Name = "btnForgot";
            this.btnForgot.Size = new System.Drawing.Size(127, 22);
            this.btnForgot.TabIndex = 8;
            this.btnForgot.Text = "Forgot Password?";
            this.btnForgot.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnForgot.UseVisualStyleBackColor = false;
            this.btnForgot.Click += new System.EventHandler(this.hotForgot_Click);
            //
            // btnLogin  (handler: hotLogin_Click)
            //
            this.btnLogin.BackColor = System.Drawing.Color.White;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.btnLogin.Location = new System.Drawing.Point(24, 334);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(282, 52);
            this.btnLogin.TabIndex = 9;
            this.btnLogin.Text = "LOG IN HERE";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.hotLogin_Click);
            //
            // lblVia
            //
            this.lblVia.AutoSize = true;
            this.lblVia.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVia.ForeColor = System.Drawing.Color.FromArgb(107, 92, 148);
            this.lblVia.Location = new System.Drawing.Point(24, 404);
            this.lblVia.Name = "lblVia";
            this.lblVia.Size = new System.Drawing.Size(61, 15);
            this.lblVia.TabIndex = 10;
            this.lblVia.Text = "Log In via";
            //
            // btnGoogle  (handler: hotGoogle_Click)
            //
            this.btnGoogle.BackColor = System.Drawing.Color.White;
            this.btnGoogle.FlatAppearance.BorderSize = 0;
            this.btnGoogle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoogle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGoogle.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.btnGoogle.Location = new System.Drawing.Point(240, 398);
            this.btnGoogle.Name = "btnGoogle";
            this.btnGoogle.Size = new System.Drawing.Size(28, 28);
            this.btnGoogle.TabIndex = 11;
            this.btnGoogle.Text = "G";
            this.btnGoogle.UseVisualStyleBackColor = false;
            this.btnGoogle.Click += new System.EventHandler(this.hotGoogle_Click);
            //
            // btnFacebook  (handler: hotFacebook_Click)
            //
            this.btnFacebook.BackColor = System.Drawing.Color.White;
            this.btnFacebook.FlatAppearance.BorderSize = 0;
            this.btnFacebook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFacebook.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFacebook.ForeColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.btnFacebook.Location = new System.Drawing.Point(278, 398);
            this.btnFacebook.Name = "btnFacebook";
            this.btnFacebook.Size = new System.Drawing.Size(28, 28);
            this.btnFacebook.TabIndex = 12;
            this.btnFacebook.Text = "f";
            this.btnFacebook.UseVisualStyleBackColor = false;
            this.btnFacebook.Click += new System.EventHandler(this.hotFacebook_Click);
            //
            // hotCar  (handler: hotCar_Click) - the bottom band: car and ledge
            //
            this.hotCar.BackColor = System.Drawing.Color.FromArgb(237, 225, 252);
            this.hotCar.FlatAppearance.BorderSize = 0;
            this.hotCar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.hotCar.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hotCar.ForeColor = System.Drawing.Color.FromArgb(214, 45, 45);
            this.hotCar.Location = new System.Drawing.Point(0, 390);
            this.hotCar.Name = "hotCar";
            this.hotCar.Size = new System.Drawing.Size(330, 124);
            this.hotCar.TabIndex = 13;
            this.hotCar.Text = "🚗";
            this.hotCar.UseVisualStyleBackColor = false;
            this.hotCar.Click += new System.EventHandler(this.hotCar_Click);
            //
            // btnHelp  (handler: hotHelp_Click)
            //
            this.btnHelp.BackColor = System.Drawing.Color.FromArgb(58, 43, 107);
            this.btnHelp.FlatAppearance.BorderSize = 0;
            this.btnHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHelp.ForeColor = System.Drawing.Color.White;
            this.btnHelp.Location = new System.Drawing.Point(18, 730);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(128, 40);
            this.btnHelp.TabIndex = 1;
            this.btnHelp.Text = "Need Help?";
            this.btnHelp.UseVisualStyleBackColor = false;
            this.btnHelp.Click += new System.EventHandler(this.hotHelp_Click);
            //
            // btnContact  (handler: hotContact_Click)
            //
            this.btnContact.BackColor = System.Drawing.Color.FromArgb(58, 43, 107);
            this.btnContact.FlatAppearance.BorderSize = 0;
            this.btnContact.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnContact.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContact.ForeColor = System.Drawing.Color.White;
            this.btnContact.Location = new System.Drawing.Point(254, 730);
            this.btnContact.Name = "btnContact";
            this.btnContact.Size = new System.Drawing.Size(128, 40);
            this.btnContact.TabIndex = 2;
            this.btnContact.Text = "Contact Us";
            this.btnContact.UseVisualStyleBackColor = false;
            this.btnContact.Click += new System.EventHandler(this.hotContact_Click);
            //
            // LoginForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(26, 16, 52);
            this.ClientSize = new System.Drawing.Size(400, 800);
            this.Controls.Add(this.panelCard);
            this.Controls.Add(this.btnHelp);
            this.Controls.Add(this.btnContact);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(360, 560);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "On The Go - Login";
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Button btnMode;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkRemember;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnForgot;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblVia;
        private System.Windows.Forms.Button btnGoogle;
        private System.Windows.Forms.Button btnFacebook;
        private System.Windows.Forms.Button hotCar;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Button btnContact;
    }
}
