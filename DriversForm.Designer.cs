namespace CarRentalManagement.Forms
{
    partial class DriversForm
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
            System.Windows.Forms.ColumnHeader colDriver = new System.Windows.Forms.ColumnHeader();
            System.Windows.Forms.ColumnHeader colMobile = new System.Windows.Forms.ColumnHeader();
            System.Windows.Forms.ColumnHeader colCar = new System.Windows.Forms.ColumnHeader();
            System.Windows.Forms.ColumnHeader colRides = new System.Windows.Forms.ColumnHeader();
            System.Windows.Forms.ColumnHeader colEarned = new System.Windows.Forms.ColumnHeader();
            System.Windows.Forms.ColumnHeader colStatus = new System.Windows.Forms.ColumnHeader();
            this._title = new System.Windows.Forms.Label();
            this._subtitle = new System.Windows.Forms.Label();
            this._list = new System.Windows.Forms.ListView();
            this._book = new System.Windows.Forms.Button();
            this._refresh = new System.Windows.Forms.Button();
            this._close = new System.Windows.Forms.Button();
            this._status = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // _title
            //
            this._title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._title.ForeColor = System.Drawing.Color.White;
            this._title.Location = new System.Drawing.Point(24, 18);
            this._title.Name = "_title";
            this._title.Size = new System.Drawing.Size(400, 32);
            this._title.TabIndex = 0;
            this._title.Text = "Find a Driver";
            this._title.UseMnemonic = false;
            //
            // _subtitle
            //
            this._subtitle.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._subtitle.Location = new System.Drawing.Point(24, 52);
            this._subtitle.Name = "_subtitle";
            this._subtitle.Size = new System.Drawing.Size(600, 22);
            this._subtitle.TabIndex = 1;
            this._subtitle.Text = "Drivers who are free right now. Pick one and book the ride.";
            //
            // _list
            //
            this._list.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this._list.BackColor = System.Drawing.Color.FromArgb(255, 31, 21, 60);
            this._list.BorderStyle = System.Windows.Forms.BorderStyle.None;
            colDriver.Text = "Driver";
            colDriver.Width = 190;
            colMobile.Text = "Mobile";
            colMobile.Width = 140;
            colCar.Text = "Car";
            colCar.Width = 200;
            colRides.Text = "Rides";
            colRides.Width = 80;
            colEarned.Text = "Earned (75%)";
            colEarned.Width = 130;
            colStatus.Text = "Status";
            colStatus.Width = 120;
            this._list.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                colDriver, colMobile, colCar, colRides, colEarned, colStatus });
            this._list.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._list.ForeColor = System.Drawing.Color.FromArgb(255, 242, 238, 255);
            this._list.FullRowSelect = true;
            this._list.HideSelection = false;
            this._list.Location = new System.Drawing.Point(24, 88);
            this._list.MultiSelect = false;
            this._list.Name = "_list";
            this._list.Size = new System.Drawing.Size(952, 430);
            this._list.TabIndex = 2;
            this._list.UseCompatibleStateImageBehavior = false;
            this._list.View = System.Windows.Forms.View.Details;
            this._list.DoubleClick += new System.EventHandler(this.driverList_DoubleClick);
            this._list.SelectedIndexChanged += new System.EventHandler(this.driverList_SelectedIndexChanged);
            //
            // _book
            //
            this._book.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._book.BackColor = System.Drawing.Color.FromArgb(255, 124, 58, 237);
            this._book.FlatAppearance.BorderSize = 0;
            this._book.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._book.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._book.ForeColor = System.Drawing.Color.White;
            this._book.Location = new System.Drawing.Point(24, 542);
            this._book.Name = "_book";
            this._book.Size = new System.Drawing.Size(150, 36);
            this._book.TabIndex = 3;
            this._book.Text = "Book This Driver";
            this._book.UseVisualStyleBackColor = false;
            this._book.Click += new System.EventHandler(this.bookButton_Click);
            //
            // _refresh
            //
            this._refresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._refresh.BackColor = System.Drawing.Color.FromArgb(255, 52, 36, 92);
            this._refresh.FlatAppearance.BorderSize = 0;
            this._refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._refresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._refresh.ForeColor = System.Drawing.Color.White;
            this._refresh.Location = new System.Drawing.Point(186, 542);
            this._refresh.Name = "_refresh";
            this._refresh.Size = new System.Drawing.Size(96, 36);
            this._refresh.TabIndex = 4;
            this._refresh.Text = "Refresh";
            this._refresh.UseVisualStyleBackColor = false;
            this._refresh.Click += new System.EventHandler(this.refreshButton_Click);
            //
            // _close
            //
            this._close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._close.BackColor = System.Drawing.Color.FromArgb(255, 52, 36, 92);
            this._close.FlatAppearance.BorderSize = 0;
            this._close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._close.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._close.ForeColor = System.Drawing.Color.White;
            this._close.Location = new System.Drawing.Point(880, 542);
            this._close.Name = "_close";
            this._close.Size = new System.Drawing.Size(96, 36);
            this._close.TabIndex = 5;
            this._close.Text = "Close";
            this._close.UseVisualStyleBackColor = false;
            this._close.Click += new System.EventHandler(this.closeButton_Click);
            //
            // _status
            //
            this._status.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._status.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._status.Location = new System.Drawing.Point(294, 550);
            this._status.Name = "_status";
            this._status.Size = new System.Drawing.Size(560, 22);
            this._status.TabIndex = 6;
            //
            // DriversForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(255, 20, 13, 40);
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this._title);
            this.Controls.Add(this._subtitle);
            this.Controls.Add(this._list);
            this.Controls.Add(this._book);
            this.Controls.Add(this._refresh);
            this.Controls.Add(this._close);
            this.Controls.Add(this._status);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(255, 242, 238, 255);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(900, 540);
            this.Name = "DriversForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "On The Go - Find a Driver";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label _title;
        private System.Windows.Forms.Label _subtitle;
        private System.Windows.Forms.ListView _list;
        private System.Windows.Forms.Button _book;
        private System.Windows.Forms.Button _refresh;
        private System.Windows.Forms.Button _close;
        private System.Windows.Forms.Label _status;
    }
}
