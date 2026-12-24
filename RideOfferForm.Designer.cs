namespace CarRentalManagement.Forms
{
    partial class RideOfferForm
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
            this._car = new System.Windows.Forms.Label();
            this._price = new System.Windows.Forms.Label();
            this._route = new System.Windows.Forms.Label();
            this._note = new System.Windows.Forms.Label();
            this._accept = new System.Windows.Forms.Button();
            this._reject = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // _title
            //
            this._title.AutoSize = true;
            this._title.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._title.ForeColor = System.Drawing.Color.FromArgb(255, 242, 238, 255);
            this._title.Location = new System.Drawing.Point(26, 20);
            this._title.Name = "_title";
            this._title.TabIndex = 0;
            this._title.Text = "Your ride is here";
            //
            // _car
            //
            this._car.AutoSize = true;
            this._car.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._car.ForeColor = System.Drawing.Color.FromArgb(255, 167, 139, 250);
            this._car.Location = new System.Drawing.Point(26, 52);
            this._car.Name = "_car";
            this._car.TabIndex = 1;
            this._car.Text = "Toyota Corolla Axio · DHA-GA-11-2233";
            //
            // _price
            //
            this._price.AutoSize = true;
            this._price.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._price.ForeColor = System.Drawing.Color.White;
            this._price.Location = new System.Drawing.Point(24, 74);
            this._price.Name = "_price";
            this._price.TabIndex = 2;
            this._price.Text = "৳2,400";
            //
            // _route
            //
            this._route.AutoSize = true;
            this._route.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._route.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._route.Location = new System.Drawing.Point(26, 124);
            this._route.Name = "_route";
            this._route.TabIndex = 3;
            this._route.Text = "Gulshan 1  →  Dhanmondi";
            //
            // _note
            //
            this._note.AutoSize = true;
            this._note.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._note.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._note.Location = new System.Drawing.Point(26, 148);
            this._note.Name = "_note";
            this._note.TabIndex = 4;
            this._note.Text = "Accept and the driver starts now.";
            //
            // _accept
            //
            this._accept.BackColor = System.Drawing.Color.FromArgb(255, 124, 58, 237);
            this._accept.Cursor = System.Windows.Forms.Cursors.Hand;
            this._accept.FlatAppearance.BorderSize = 0;
            this._accept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._accept.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._accept.ForeColor = System.Drawing.Color.White;
            this._accept.Location = new System.Drawing.Point(26, 190);
            this._accept.Name = "_accept";
            this._accept.Size = new System.Drawing.Size(186, 44);
            this._accept.TabIndex = 5;
            this._accept.Text = "Accept ride";
            this._accept.UseVisualStyleBackColor = false;
            this._accept.Click += new System.EventHandler(this.rideAccept_Click);
            //
            // _reject
            //
            this._reject.BackColor = System.Drawing.Color.FromArgb(255, 40, 30, 66);
            this._reject.Cursor = System.Windows.Forms.Cursors.Hand;
            this._reject.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(255, 70, 58, 110);
            this._reject.FlatAppearance.BorderSize = 1;
            this._reject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._reject.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._reject.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._reject.Location = new System.Drawing.Point(222, 190);
            this._reject.Name = "_reject";
            this._reject.Size = new System.Drawing.Size(124, 44);
            this._reject.TabIndex = 6;
            this._reject.Text = "Reject";
            this._reject.UseVisualStyleBackColor = false;
            this._reject.Click += new System.EventHandler(this.rideReject_Click);
            //
            // RideOfferForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(255, 20, 13, 40);
            this.ClientSize = new System.Drawing.Size(372, 258);
            this.Controls.Add(this._title);
            this.Controls.Add(this._car);
            this.Controls.Add(this._price);
            this.Controls.Add(this._route);
            this.Controls.Add(this._note);
            this.Controls.Add(this._accept);
            this.Controls.Add(this._reject);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RideOfferForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Your ride is here";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label _title;
        private System.Windows.Forms.Label _car;
        private System.Windows.Forms.Label _price;
        private System.Windows.Forms.Label _route;
        private System.Windows.Forms.Label _note;
        private System.Windows.Forms.Button _accept;
        private System.Windows.Forms.Button _reject;
    }
}
