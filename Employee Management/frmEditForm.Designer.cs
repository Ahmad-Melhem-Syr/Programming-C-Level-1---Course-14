namespace Employee_Management
{
    partial class frmEditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEditForm));
            this.mskname = new System.Windows.Forms.MaskedTextBox();
            this.lblname = new System.Windows.Forms.Label();
            this.lblemail = new System.Windows.Forms.Label();
            this.mskphone = new System.Windows.Forms.MaskedTextBox();
            this.mskemail = new System.Windows.Forms.MaskedTextBox();
            this.lblphone = new System.Windows.Forms.Label();
            this.lblbirthday = new System.Windows.Forms.Label();
            this.dateTimebirthday = new System.Windows.Forms.DateTimePicker();
            this.gbshift = new System.Windows.Forms.GroupBox();
            this.datetimeto = new System.Windows.Forms.DateTimePicker();
            this.datetimefrom = new System.Windows.Forms.DateTimePicker();
            this.lblfrom = new System.Windows.Forms.Label();
            this.lblto = new System.Windows.Forms.Label();
            this.btnedit = new System.Windows.Forms.Button();
            this.gbshift.SuspendLayout();
            this.SuspendLayout();
            // 
            // mskname
            // 
            this.mskname.BeepOnError = true;
            this.mskname.Location = new System.Drawing.Point(143, 92);
            this.mskname.Mask = "LLLLL LLLLLL";
            this.mskname.Name = "mskname";
            this.mskname.Size = new System.Drawing.Size(323, 23);
            this.mskname.TabIndex = 0;
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.BackColor = System.Drawing.Color.Transparent;
            this.lblname.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblname.Location = new System.Drawing.Point(59, 92);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(70, 16);
            this.lblname.TabIndex = 1;
            this.lblname.Text = "Full Name ";
            // 
            // lblemail
            // 
            this.lblemail.AutoSize = true;
            this.lblemail.BackColor = System.Drawing.Color.Transparent;
            this.lblemail.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblemail.Location = new System.Drawing.Point(90, 234);
            this.lblemail.Name = "lblemail";
            this.lblemail.Size = new System.Drawing.Size(39, 16);
            this.lblemail.TabIndex = 2;
            this.lblemail.Text = "Email";
            // 
            // mskphone
            // 
            this.mskphone.BeepOnError = true;
            this.mskphone.Location = new System.Drawing.Point(143, 165);
            this.mskphone.Mask = "+000-000-000-000";
            this.mskphone.Name = "mskphone";
            this.mskphone.Size = new System.Drawing.Size(323, 23);
            this.mskphone.TabIndex = 3;
            // 
            // mskemail
            // 
            this.mskemail.BeepOnError = true;
            this.mskemail.Location = new System.Drawing.Point(143, 231);
            this.mskemail.Mask = "LLLLL@LLLLLL";
            this.mskemail.Name = "mskemail";
            this.mskemail.Size = new System.Drawing.Size(323, 23);
            this.mskemail.TabIndex = 4;
            // 
            // lblphone
            // 
            this.lblphone.AutoSize = true;
            this.lblphone.BackColor = System.Drawing.Color.Transparent;
            this.lblphone.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblphone.Location = new System.Drawing.Point(81, 168);
            this.lblphone.Name = "lblphone";
            this.lblphone.Size = new System.Drawing.Size(47, 16);
            this.lblphone.TabIndex = 6;
            this.lblphone.Text = "Phone";
            // 
            // lblbirthday
            // 
            this.lblbirthday.AutoSize = true;
            this.lblbirthday.BackColor = System.Drawing.Color.Transparent;
            this.lblbirthday.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbirthday.Location = new System.Drawing.Point(62, 305);
            this.lblbirthday.Name = "lblbirthday";
            this.lblbirthday.Size = new System.Drawing.Size(67, 16);
            this.lblbirthday.TabIndex = 7;
            this.lblbirthday.Text = "Birth Day";
            // 
            // dateTimebirthday
            // 
            this.dateTimebirthday.Location = new System.Drawing.Point(143, 297);
            this.dateTimebirthday.Name = "dateTimebirthday";
            this.dateTimebirthday.Size = new System.Drawing.Size(323, 23);
            this.dateTimebirthday.TabIndex = 8;
            // 
            // gbshift
            // 
            this.gbshift.BackColor = System.Drawing.Color.Transparent;
            this.gbshift.Controls.Add(this.datetimeto);
            this.gbshift.Controls.Add(this.datetimefrom);
            this.gbshift.Controls.Add(this.lblfrom);
            this.gbshift.Controls.Add(this.lblto);
            this.gbshift.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbshift.ForeColor = System.Drawing.Color.Navy;
            this.gbshift.Location = new System.Drawing.Point(501, 89);
            this.gbshift.Name = "gbshift";
            this.gbshift.Size = new System.Drawing.Size(229, 100);
            this.gbshift.TabIndex = 9;
            this.gbshift.TabStop = false;
            this.gbshift.Text = "Shift";
            // 
            // datetimeto
            // 
            this.datetimeto.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.datetimeto.Location = new System.Drawing.Point(57, 69);
            this.datetimeto.Name = "datetimeto";
            this.datetimeto.ShowUpDown = true;
            this.datetimeto.Size = new System.Drawing.Size(158, 23);
            this.datetimeto.TabIndex = 10;
            // 
            // datetimefrom
            // 
            this.datetimefrom.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.datetimefrom.Location = new System.Drawing.Point(57, 30);
            this.datetimefrom.Name = "datetimefrom";
            this.datetimefrom.ShowUpDown = true;
            this.datetimefrom.Size = new System.Drawing.Size(158, 23);
            this.datetimefrom.TabIndex = 9;
            // 
            // lblfrom
            // 
            this.lblfrom.AutoSize = true;
            this.lblfrom.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfrom.ForeColor = System.Drawing.Color.Black;
            this.lblfrom.Location = new System.Drawing.Point(7, 30);
            this.lblfrom.Name = "lblfrom";
            this.lblfrom.Size = new System.Drawing.Size(38, 16);
            this.lblfrom.TabIndex = 4;
            this.lblfrom.Text = "From";
            // 
            // lblto
            // 
            this.lblto.AutoSize = true;
            this.lblto.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblto.ForeColor = System.Drawing.Color.Black;
            this.lblto.Location = new System.Drawing.Point(7, 76);
            this.lblto.Name = "lblto";
            this.lblto.Size = new System.Drawing.Size(22, 16);
            this.lblto.TabIndex = 3;
            this.lblto.Text = "To";
            // 
            // btnedit
            // 
            this.btnedit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnedit.ForeColor = System.Drawing.Color.Navy;
            this.btnedit.Location = new System.Drawing.Point(580, 267);
            this.btnedit.Name = "btnedit";
            this.btnedit.Size = new System.Drawing.Size(136, 54);
            this.btnedit.TabIndex = 10;
            this.btnedit.Text = "Edit";
            this.btnedit.UseVisualStyleBackColor = true;
            this.btnedit.Click += new System.EventHandler(this.btnedit_Click);
            // 
            // frmEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Employee_Management.Properties.Resources.rrrr;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(743, 369);
            this.Controls.Add(this.btnedit);
            this.Controls.Add(this.gbshift);
            this.Controls.Add(this.dateTimebirthday);
            this.Controls.Add(this.lblbirthday);
            this.Controls.Add(this.lblphone);
            this.Controls.Add(this.mskemail);
            this.Controls.Add(this.mskphone);
            this.Controls.Add(this.lblemail);
            this.Controls.Add(this.lblname);
            this.Controls.Add(this.mskname);
            this.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmEditForm";
            this.Text = "Edit Form";
            this.gbshift.ResumeLayout(false);
            this.gbshift.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MaskedTextBox mskname;
        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.Label lblemail;
        private System.Windows.Forms.MaskedTextBox mskphone;
        private System.Windows.Forms.MaskedTextBox mskemail;
        private System.Windows.Forms.Label lblphone;
        private System.Windows.Forms.Label lblbirthday;
        private System.Windows.Forms.DateTimePicker dateTimebirthday;
        private System.Windows.Forms.GroupBox gbshift;
        private System.Windows.Forms.DateTimePicker datetimeto;
        private System.Windows.Forms.DateTimePicker datetimefrom;
        private System.Windows.Forms.Label lblfrom;
        private System.Windows.Forms.Label lblto;
        private System.Windows.Forms.Button btnedit;
    }
}