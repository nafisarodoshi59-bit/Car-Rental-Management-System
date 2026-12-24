namespace CarRentalManagement.Forms
{
    partial class RegisterForm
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
            this._title = new System.Windows.Forms.Label();
            this._subtitle = new System.Windows.Forms.Label();
            this._nameLabel = new System.Windows.Forms.Label();
            this._name = new System.Windows.Forms.TextBox();
            this._emailLabel = new System.Windows.Forms.Label();
            this._email = new System.Windows.Forms.TextBox();
            this._mobileLabel = new System.Windows.Forms.Label();
            this._mobile = new System.Windows.Forms.TextBox();
            this._passwordLabel = new System.Windows.Forms.Label();
            this._password = new System.Windows.Forms.TextBox();
            this._againLabel = new System.Windows.Forms.Label();
            this._again = new System.Windows.Forms.TextBox();
            this._error = new System.Windows.Forms.Label();
            this._save = new System.Windows.Forms.Button();
            this._cancel = new System.Windows.Forms.Button();
            this._hint = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // _title
            //
            this._title.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._title.ForeColor = System.Drawing.Color.White;
            this._title.Location = new System.Drawing.Point(24, 18);
            this._title.Name = "_title";
            this._title.Size = new System.Drawing.Size(422, 28);
            this._title.TabIndex = 0;
            this._title.Text = "Create account";
            //
            // _subtitle
            //
            this._subtitle.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._subtitle.Location = new System.Drawing.Point(24, 46);
            this._subtitle.Name = "_subtitle";
            this._subtitle.Size = new System.Drawing.Size(422, 20);
            this._subtitle.TabIndex = 1;
            this._subtitle.Text = "Your login is saved in the database and works straight away.";
            //
            // _nameLabel
            //
            this._nameLabel.AutoSize = true;
            this._nameLabel.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._nameLabel.Location = new System.Drawing.Point(24, 80);
            this._nameLabel.Name = "_nameLabel";
            this._nameLabel.TabIndex = 2;
            this._nameLabel.Text = "Full name";
            //
            // _name
            //
            this._name.BackColor = System.Drawing.Color.FromArgb(255, 253, 252, 255);
            this._name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._name.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._name.ForeColor = System.Drawing.Color.FromArgb(255, 36, 28, 58);
            this._name.Location = new System.Drawing.Point(24, 102);
            this._name.Name = "_name";
            this._name.Size = new System.Drawing.Size(422, 27);
            this._name.TabIndex = 3;
            //
            // _emailLabel
            //
            this._emailLabel.AutoSize = true;
            this._emailLabel.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._emailLabel.Location = new System.Drawing.Point(24, 148);
            this._emailLabel.Name = "_emailLabel";
            this._emailLabel.TabIndex = 4;
            this._emailLabel.Text = "Email";
            //
            // _email
            //
            this._email.BackColor = System.Drawing.Color.FromArgb(255, 253, 252, 255);
            this._email.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._email.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._email.ForeColor = System.Drawing.Color.FromArgb(255, 36, 28, 58);
            this._email.Location = new System.Drawing.Point(24, 170);
            this._email.Name = "_email";
            this._email.Size = new System.Drawing.Size(422, 27);
            this._email.TabIndex = 5;
            //
            // _mobileLabel
            //
            this._mobileLabel.AutoSize = true;
            this._mobileLabel.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._mobileLabel.Location = new System.Drawing.Point(24, 216);
            this._mobileLabel.Name = "_mobileLabel";
            this._mobileLabel.TabIndex = 6;
            this._mobileLabel.Text = "Mobile";
            //
            // _mobile
            //
            this._mobile.BackColor = System.Drawing.Color.FromArgb(255, 253, 252, 255);
            this._mobile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._mobile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._mobile.ForeColor = System.Drawing.Color.FromArgb(255, 36, 28, 58);
            this._mobile.Location = new System.Drawing.Point(24, 238);
            this._mobile.Name = "_mobile";
            this._mobile.Size = new System.Drawing.Size(422, 27);
            this._mobile.TabIndex = 7;
            //
            // _passwordLabel
            //
            this._passwordLabel.AutoSize = true;
            this._passwordLabel.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._passwordLabel.Location = new System.Drawing.Point(24, 284);
            this._passwordLabel.Name = "_passwordLabel";
            this._passwordLabel.TabIndex = 8;
            this._passwordLabel.Text = "Password";
            //
            // _password
            //
            this._password.BackColor = System.Drawing.Color.FromArgb(255, 253, 252, 255);
            this._password.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._password.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._password.ForeColor = System.Drawing.Color.FromArgb(255, 36, 28, 58);
            this._password.Location = new System.Drawing.Point(24, 306);
            this._password.Name = "_password";
            this._password.Size = new System.Drawing.Size(422, 27);
            this._password.TabIndex = 9;
            this._password.UseSystemPasswordChar = true;
            //
            // _againLabel
            //
            this._againLabel.AutoSize = true;
            this._againLabel.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._againLabel.Location = new System.Drawing.Point(24, 352);
            this._againLabel.Name = "_againLabel";
            this._againLabel.TabIndex = 10;
            this._againLabel.Text = "Repeat password";
            //
            // _again
            //
            this._again.BackColor = System.Drawing.Color.FromArgb(255, 253, 252, 255);
            this._again.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._again.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._again.ForeColor = System.Drawing.Color.FromArgb(255, 36, 28, 58);
            this._again.Location = new System.Drawing.Point(24, 374);
            this._again.Name = "_again";
            this._again.Size = new System.Drawing.Size(422, 27);
            this._again.TabIndex = 11;
            this._again.UseSystemPasswordChar = true;
            //
            // _error
            //
            this._error.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._error.ForeColor = System.Drawing.Color.FromArgb(255, 255, 196, 210);
            this._error.Location = new System.Drawing.Point(24, 420);
            this._error.Name = "_error";
            this._error.Size = new System.Drawing.Size(422, 46);
            this._error.TabIndex = 12;
            //
            // _hint
            //
            this._hint.AutoSize = true;
            this._hint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._hint.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._hint.Location = new System.Drawing.Point(24, 488);
            this._hint.Name = "_hint";
            this._hint.TabIndex = 13;
            this._hint.Text = "Press Enter to create";
            //
            // _save
            //
            this._save.BackColor = System.Drawing.Color.FromArgb(255, 124, 58, 237);
            this._save.FlatAppearance.BorderSize = 0;
            this._save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._save.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._save.ForeColor = System.Drawing.Color.White;
            this._save.Location = new System.Drawing.Point(246, 478);
            this._save.Name = "_save";
            this._save.Size = new System.Drawing.Size(96, 34);
            this._save.TabIndex = 14;
            this._save.Text = "Create";
            this._save.UseVisualStyleBackColor = false;
            this._save.Click += new System.EventHandler(this.registerSave_Click);
            //
            // _cancel
            //
            this._cancel.BackColor = System.Drawing.Color.FromArgb(255, 52, 36, 92);
            this._cancel.FlatAppearance.BorderSize = 0;
            this._cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cancel.ForeColor = System.Drawing.Color.FromArgb(255, 242, 238, 255);
            this._cancel.Location = new System.Drawing.Point(350, 478);
            this._cancel.Name = "_cancel";
            this._cancel.Size = new System.Drawing.Size(96, 34);
            this._cancel.TabIndex = 15;
            this._cancel.Text = "Cancel";
            this._cancel.UseVisualStyleBackColor = false;
            this._cancel.Click += new System.EventHandler(this.registerCancel_Click);
            //
            // RegisterForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(255, 20, 13, 40);
            this.ClientSize = new System.Drawing.Size(470, 540);
            this.Controls.Add(this._title);
            this.Controls.Add(this._subtitle);
            this.Controls.Add(this._nameLabel);
            this.Controls.Add(this._name);
            this.Controls.Add(this._emailLabel);
            this.Controls.Add(this._email);
            this.Controls.Add(this._mobileLabel);
            this.Controls.Add(this._mobile);
            this.Controls.Add(this._passwordLabel);
            this.Controls.Add(this._password);
            this.Controls.Add(this._againLabel);
            this.Controls.Add(this._again);
            this.Controls.Add(this._error);
            this.Controls.Add(this._hint);
            this.Controls.Add(this._save);
            this.Controls.Add(this._cancel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(255, 242, 238, 255);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegisterForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "On The Go - Create account";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label _title;
        private System.Windows.Forms.Label _subtitle;
        private System.Windows.Forms.Label _nameLabel;
        private System.Windows.Forms.TextBox _name;
        private System.Windows.Forms.Label _emailLabel;
        private System.Windows.Forms.TextBox _email;
        private System.Windows.Forms.Label _mobileLabel;
        private System.Windows.Forms.TextBox _mobile;
        private System.Windows.Forms.Label _passwordLabel;
        private System.Windows.Forms.TextBox _password;
        private System.Windows.Forms.Label _againLabel;
        private System.Windows.Forms.TextBox _again;
        private System.Windows.Forms.Label _error;
        private System.Windows.Forms.Label _hint;
        private System.Windows.Forms.Button _save;
        private System.Windows.Forms.Button _cancel;
    }
}
