namespace CarRentalManagement.Forms
{
    partial class FieldForm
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
            this._ok = new System.Windows.Forms.Button();
            this._cancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // _title
            //
            this._title.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._title.ForeColor = System.Drawing.Color.White;
            this._title.Location = new System.Drawing.Point(24, 18);
            this._title.Name = "_title";
            this._title.Size = new System.Drawing.Size(422, 26);
            this._title.TabIndex = 0;
            this._title.Text = "Sample form";
            //
            // _subtitle
            //
            this._subtitle.ForeColor = System.Drawing.Color.FromArgb(255, 176, 164, 208);
            this._subtitle.Location = new System.Drawing.Point(24, 44);
            this._subtitle.Name = "_subtitle";
            this._subtitle.Size = new System.Drawing.Size(422, 20);
            this._subtitle.TabIndex = 1;
            this._subtitle.Text = "Design view preview";
            //
            // _ok
            //
            this._ok.BackColor = System.Drawing.Color.FromArgb(255, 124, 58, 237);
            this._ok.FlatAppearance.BorderSize = 0;
            this._ok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._ok.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._ok.ForeColor = System.Drawing.Color.White;
            this._ok.Location = new System.Drawing.Point(246, 202);
            this._ok.Name = "_ok";
            this._ok.Size = new System.Drawing.Size(96, 34);
            this._ok.TabIndex = 2;
            this._ok.Text = "Save";
            this._ok.UseVisualStyleBackColor = false;
            this._ok.Click += new System.EventHandler(this.fieldOk_Click);
            //
            // _cancel
            //
            this._cancel.BackColor = System.Drawing.Color.FromArgb(255, 52, 36, 92);
            this._cancel.FlatAppearance.BorderSize = 0;
            this._cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._cancel.ForeColor = System.Drawing.Color.FromArgb(255, 242, 238, 255);
            this._cancel.Location = new System.Drawing.Point(350, 202);
            this._cancel.Name = "_cancel";
            this._cancel.Size = new System.Drawing.Size(96, 34);
            this._cancel.TabIndex = 3;
            this._cancel.Text = "Cancel";
            this._cancel.UseVisualStyleBackColor = false;
            this._cancel.Click += new System.EventHandler(this.fieldCancel_Click);
            //
            // FieldForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(255, 20, 13, 40);
            this.ClientSize = new System.Drawing.Size(470, 264);
            this.Controls.Add(this._title);
            this.Controls.Add(this._subtitle);
            this.Controls.Add(this._ok);
            this.Controls.Add(this._cancel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(255, 242, 238, 255);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FieldForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "On The Go";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label _title;
        private System.Windows.Forms.Label _subtitle;
        private System.Windows.Forms.Button _ok;
        private System.Windows.Forms.Button _cancel;
    }
}
