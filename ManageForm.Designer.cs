namespace CarRentalManagement.Forms
{
    partial class ManageForm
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
            System.Windows.Forms.ColumnHeader colName = new System.Windows.Forms.ColumnHeader();
            System.Windows.Forms.ColumnHeader colEmail = new System.Windows.Forms.ColumnHeader();
            System.Windows.Forms.ColumnHeader colRole = new System.Windows.Forms.ColumnHeader();
            System.Windows.Forms.ColumnHeader colStatus = new System.Windows.Forms.ColumnHeader();
            this._title = new System.Windows.Forms.Label();
            this._subtitle = new System.Windows.Forms.Label();
            this._search = new System.Windows.Forms.TextBox();
            this._list = new System.Windows.Forms.ListView();
            this._add = new System.Windows.Forms.Button();
            this._edit = new System.Windows.Forms.Button();
            this._delete = new System.Windows.Forms.Button();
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
            this._title.Text = "Users & Logins";
            this._title.UseMnemonic = false;
            //
            // _subtitle
            //
            this._subtitle.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._subtitle.Location = new System.Drawing.Point(24, 52);
            this._subtitle.Name = "_subtitle";
            this._subtitle.Size = new System.Drawing.Size(600, 22);
            this._subtitle.TabIndex = 1;
            this._subtitle.Text = "Manage records (Design view preview)";
            //
            // _search
            //
            this._search.BackColor = System.Drawing.Color.FromArgb(255, 253, 252, 255);
            this._search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._search.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._search.ForeColor = System.Drawing.Color.FromArgb(255, 36, 28, 58);
            this._search.Location = new System.Drawing.Point(776, 30);
            this._search.Name = "_search";
            this._search.PlaceholderText = "Search…";
            this._search.Size = new System.Drawing.Size(240, 28);
            this._search.TabIndex = 2;
            this._search.TextChanged += new System.EventHandler(this.searchBox_TextChanged);
            //
            // _list
            //
            this._list.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this._list.BackColor = System.Drawing.Color.FromArgb(255, 31, 21, 60);
            this._list.BorderStyle = System.Windows.Forms.BorderStyle.None;
            colName.Text = "Name";
            colName.Width = 190;
            colEmail.Text = "Email / Mobile";
            colEmail.Width = 280;
            colRole.Text = "Role";
            colRole.Width = 140;
            colStatus.Text = "Status";
            colStatus.Width = 140;
            this._list.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                colName, colEmail, colRole, colStatus });
            this._list.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._list.ForeColor = System.Drawing.Color.FromArgb(255, 242, 238, 255);
            this._list.FullRowSelect = true;
            this._list.GridLines = false;
            this._list.HideSelection = false;
            this._list.Location = new System.Drawing.Point(24, 88);
            this._list.MultiSelect = false;
            this._list.Name = "_list";
            this._list.Size = new System.Drawing.Size(992, 450);
            this._list.TabIndex = 3;
            this._list.UseCompatibleStateImageBehavior = false;
            this._list.View = System.Windows.Forms.View.Details;
            this._list.DoubleClick += new System.EventHandler(this.list_DoubleClick);
            this._list.SelectedIndexChanged += new System.EventHandler(this.list_SelectedIndexChanged);
            this._list.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OnListKeyDown);
            //
            // _add
            //
            this._add.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._add.BackColor = System.Drawing.Color.FromArgb(255, 124, 58, 237);
            this._add.FlatAppearance.BorderSize = 0;
            this._add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._add.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._add.ForeColor = System.Drawing.Color.White;
            this._add.Location = new System.Drawing.Point(24, 562);
            this._add.Name = "_add";
            this._add.Size = new System.Drawing.Size(96, 36);
            this._add.TabIndex = 4;
            this._add.Text = "Add";
            this._add.UseVisualStyleBackColor = false;
            this._add.Click += new System.EventHandler(this.addButton_Click);
            //
            // _edit
            //
            this._edit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._edit.BackColor = System.Drawing.Color.FromArgb(255, 124, 58, 237);
            this._edit.FlatAppearance.BorderSize = 0;
            this._edit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._edit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._edit.ForeColor = System.Drawing.Color.White;
            this._edit.Location = new System.Drawing.Point(132, 562);
            this._edit.Name = "_edit";
            this._edit.Size = new System.Drawing.Size(96, 36);
            this._edit.TabIndex = 5;
            this._edit.Text = "Edit";
            this._edit.UseVisualStyleBackColor = false;
            this._edit.Click += new System.EventHandler(this.editButton_Click);
            //
            // _delete
            //
            this._delete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._delete.BackColor = System.Drawing.Color.FromArgb(255, 52, 36, 92);
            this._delete.FlatAppearance.BorderSize = 0;
            this._delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._delete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._delete.ForeColor = System.Drawing.Color.White;
            this._delete.Location = new System.Drawing.Point(240, 562);
            this._delete.Name = "_delete";
            this._delete.Size = new System.Drawing.Size(96, 36);
            this._delete.TabIndex = 6;
            this._delete.Text = "Delete";
            this._delete.UseVisualStyleBackColor = false;
            this._delete.Click += new System.EventHandler(this.deleteButton_Click);
            //
            // _refresh
            //
            this._refresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._refresh.BackColor = System.Drawing.Color.FromArgb(255, 52, 36, 92);
            this._refresh.FlatAppearance.BorderSize = 0;
            this._refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._refresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._refresh.ForeColor = System.Drawing.Color.White;
            this._refresh.Location = new System.Drawing.Point(348, 562);
            this._refresh.Name = "_refresh";
            this._refresh.Size = new System.Drawing.Size(96, 36);
            this._refresh.TabIndex = 7;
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
            this._close.Location = new System.Drawing.Point(920, 562);
            this._close.Name = "_close";
            this._close.Size = new System.Drawing.Size(96, 36);
            this._close.TabIndex = 8;
            this._close.Text = "Close";
            this._close.UseVisualStyleBackColor = false;
            this._close.Click += new System.EventHandler(this.closeButton_Click);
            //
            // _status
            //
            this._status.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._status.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._status.Location = new System.Drawing.Point(456, 570);
            this._status.Name = "_status";
            this._status.Size = new System.Drawing.Size(440, 22);
            this._status.TabIndex = 9;
            //
            // ManageForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(255, 20, 13, 40);
            this.ClientSize = new System.Drawing.Size(1040, 640);
            this.Controls.Add(this._title);
            this.Controls.Add(this._subtitle);
            this.Controls.Add(this._search);
            this.Controls.Add(this._list);
            this.Controls.Add(this._add);
            this.Controls.Add(this._edit);
            this.Controls.Add(this._delete);
            this.Controls.Add(this._refresh);
            this.Controls.Add(this._close);
            this.Controls.Add(this._status);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(255, 242, 238, 255);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "ManageForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "On The Go - Users & Logins";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label _title;
        private System.Windows.Forms.Label _subtitle;
        private System.Windows.Forms.TextBox _search;
        private System.Windows.Forms.ListView _list;
        private System.Windows.Forms.Button _add;
        private System.Windows.Forms.Button _edit;
        private System.Windows.Forms.Button _delete;
        private System.Windows.Forms.Button _refresh;
        private System.Windows.Forms.Button _close;
        private System.Windows.Forms.Label _status;
    }
}
