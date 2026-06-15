namespace Employee_Management
{
    partial class frmEmployeeManagement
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEmployeeManagement));
            this.gbeinformation = new System.Windows.Forms.GroupBox();
            this.gbshift = new System.Windows.Forms.GroupBox();
            this.timeto = new System.Windows.Forms.DateTimePicker();
            this.lblto = new System.Windows.Forms.Label();
            this.timefrom = new System.Windows.Forms.DateTimePicker();
            this.lblfrom = new System.Windows.Forms.Label();
            this.gbgender = new System.Windows.Forms.GroupBox();
            this.rbfemale = new System.Windows.Forms.RadioButton();
            this.rbmale = new System.Windows.Forms.RadioButton();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.lbldate = new System.Windows.Forms.Label();
            this.mskphone = new System.Windows.Forms.MaskedTextBox();
            this.lblPhon = new System.Windows.Forms.Label();
            this.mskemail = new System.Windows.Forms.MaskedTextBox();
            this.lblEmai = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.mskfullname = new System.Windows.Forms.MaskedTextBox();
            this.gbid = new System.Windows.Forms.GroupBox();
            this.lblid = new System.Windows.Forms.Label();
            this.lblname = new System.Windows.Forms.Label();
            this.lblphone = new System.Windows.Forms.Label();
            this.lblage = new System.Windows.Forms.Label();
            this.lblshift = new System.Windows.Forms.Label();
            this.lblemail = new System.Windows.Forms.Label();
            this.lblgender = new System.Windows.Forms.Label();
            this.lbl6 = new System.Windows.Forms.Label();
            this.lbl7 = new System.Windows.Forms.Label();
            this.lbl5 = new System.Windows.Forms.Label();
            this.lbl4 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl1 = new System.Windows.Forms.Label();
            this.pbimage = new System.Windows.Forms.PictureBox();
            this.gbOptions = new System.Windows.Forms.GroupBox();
            this.gbview = new System.Windows.Forms.GroupBox();
            this.rbTile = new System.Windows.Forms.RadioButton();
            this.rbList = new System.Windows.Forms.RadioButton();
            this.rbLDitails = new System.Windows.Forms.RadioButton();
            this.rbLargIcon = new System.Windows.Forms.RadioButton();
            this.rbsmall = new System.Windows.Forms.RadioButton();
            this.btnrandom = new System.Windows.Forms.Button();
            this.btnedit = new System.Windows.Forms.Button();
            this.btnremove = new System.Windows.Forms.Button();
            this.btnadd = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.LargImage = new System.Windows.Forms.ImageList(this.components);
            this.Smallimage = new System.Windows.Forms.ImageList(this.components);
            this.gbeinformation.SuspendLayout();
            this.gbshift.SuspendLayout();
            this.gbgender.SuspendLayout();
            this.gbid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbimage)).BeginInit();
            this.gbOptions.SuspendLayout();
            this.gbview.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbeinformation
            // 
            this.gbeinformation.BackColor = System.Drawing.Color.Transparent;
            this.gbeinformation.Controls.Add(this.gbshift);
            this.gbeinformation.Controls.Add(this.gbgender);
            this.gbeinformation.Controls.Add(this.dateTimePicker1);
            this.gbeinformation.Controls.Add(this.lbldate);
            this.gbeinformation.Controls.Add(this.mskphone);
            this.gbeinformation.Controls.Add(this.lblPhon);
            this.gbeinformation.Controls.Add(this.mskemail);
            this.gbeinformation.Controls.Add(this.lblEmai);
            this.gbeinformation.Controls.Add(this.lblFullName);
            this.gbeinformation.Controls.Add(this.mskfullname);
            this.gbeinformation.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbeinformation.ForeColor = System.Drawing.Color.Navy;
            this.gbeinformation.Location = new System.Drawing.Point(774, 354);
            this.gbeinformation.Name = "gbeinformation";
            this.gbeinformation.Size = new System.Drawing.Size(615, 192);
            this.gbeinformation.TabIndex = 2;
            this.gbeinformation.TabStop = false;
            this.gbeinformation.Text = "Employee Information";
            // 
            // gbshift
            // 
            this.gbshift.BackColor = System.Drawing.Color.Transparent;
            this.gbshift.Controls.Add(this.timeto);
            this.gbshift.Controls.Add(this.lblto);
            this.gbshift.Controls.Add(this.timefrom);
            this.gbshift.Controls.Add(this.lblfrom);
            this.gbshift.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbshift.ForeColor = System.Drawing.Color.Navy;
            this.gbshift.Location = new System.Drawing.Point(326, 116);
            this.gbshift.Name = "gbshift";
            this.gbshift.Size = new System.Drawing.Size(283, 52);
            this.gbshift.TabIndex = 10;
            this.gbshift.TabStop = false;
            this.gbshift.Text = "Shift";
            // 
            // timeto
            // 
            this.timeto.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.timeto.Location = new System.Drawing.Point(174, 20);
            this.timeto.Name = "timeto";
            this.timeto.ShowUpDown = true;
            this.timeto.Size = new System.Drawing.Size(91, 26);
            this.timeto.TabIndex = 12;
            // 
            // lblto
            // 
            this.lblto.AutoSize = true;
            this.lblto.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblto.ForeColor = System.Drawing.Color.Black;
            this.lblto.Location = new System.Drawing.Point(146, 24);
            this.lblto.Name = "lblto";
            this.lblto.Size = new System.Drawing.Size(26, 18);
            this.lblto.TabIndex = 2;
            this.lblto.Text = "To";
            // 
            // timefrom
            // 
            this.timefrom.CustomFormat = "";
            this.timefrom.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.timefrom.Location = new System.Drawing.Point(49, 19);
            this.timefrom.Name = "timefrom";
            this.timefrom.ShowUpDown = true;
            this.timefrom.Size = new System.Drawing.Size(91, 26);
            this.timefrom.TabIndex = 11;
            // 
            // lblfrom
            // 
            this.lblfrom.AutoSize = true;
            this.lblfrom.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfrom.ForeColor = System.Drawing.Color.Black;
            this.lblfrom.Location = new System.Drawing.Point(6, 20);
            this.lblfrom.Name = "lblfrom";
            this.lblfrom.Size = new System.Drawing.Size(46, 18);
            this.lblfrom.TabIndex = 1;
            this.lblfrom.Text = "From";
            // 
            // gbgender
            // 
            this.gbgender.BackColor = System.Drawing.Color.Transparent;
            this.gbgender.Controls.Add(this.rbfemale);
            this.gbgender.Controls.Add(this.rbmale);
            this.gbgender.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbgender.ForeColor = System.Drawing.Color.Navy;
            this.gbgender.Location = new System.Drawing.Point(326, 42);
            this.gbgender.Name = "gbgender";
            this.gbgender.Size = new System.Drawing.Size(283, 52);
            this.gbgender.TabIndex = 9;
            this.gbgender.TabStop = false;
            this.gbgender.Text = "Gender";
            // 
            // rbfemale
            // 
            this.rbfemale.AutoSize = true;
            this.rbfemale.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbfemale.ForeColor = System.Drawing.Color.Black;
            this.rbfemale.Location = new System.Drawing.Point(184, 19);
            this.rbfemale.Name = "rbfemale";
            this.rbfemale.Size = new System.Drawing.Size(83, 22);
            this.rbfemale.TabIndex = 1;
            this.rbfemale.TabStop = true;
            this.rbfemale.Text = "Female";
            this.rbfemale.UseVisualStyleBackColor = true;
            // 
            // rbmale
            // 
            this.rbmale.AutoSize = true;
            this.rbmale.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbmale.ForeColor = System.Drawing.Color.Black;
            this.rbmale.Location = new System.Drawing.Point(25, 19);
            this.rbmale.Name = "rbmale";
            this.rbmale.Size = new System.Drawing.Size(65, 22);
            this.rbmale.TabIndex = 0;
            this.rbmale.TabStop = true;
            this.rbmale.Text = "Male";
            this.rbmale.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(96, 154);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(199, 26);
            this.dateTimePicker1.TabIndex = 7;
            // 
            // lbldate
            // 
            this.lbldate.AutoSize = true;
            this.lbldate.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldate.ForeColor = System.Drawing.Color.Black;
            this.lbldate.Location = new System.Drawing.Point(11, 154);
            this.lbldate.Name = "lbldate";
            this.lbldate.Size = new System.Drawing.Size(82, 18);
            this.lbldate.TabIndex = 6;
            this.lbldate.Text = "Birth Day ";
            // 
            // mskphone
            // 
            this.mskphone.BeepOnError = true;
            this.mskphone.Location = new System.Drawing.Point(96, 116);
            this.mskphone.Mask = "+000-000-000-000";
            this.mskphone.Name = "mskphone";
            this.mskphone.Size = new System.Drawing.Size(199, 26);
            this.mskphone.TabIndex = 5;
            // 
            // lblPhon
            // 
            this.lblPhon.AutoSize = true;
            this.lblPhon.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhon.ForeColor = System.Drawing.Color.Black;
            this.lblPhon.Location = new System.Drawing.Point(11, 116);
            this.lblPhon.Name = "lblPhon";
            this.lblPhon.Size = new System.Drawing.Size(58, 18);
            this.lblPhon.TabIndex = 4;
            this.lblPhon.Text = "Phone ";
            // 
            // mskemail
            // 
            this.mskemail.BeepOnError = true;
            this.mskemail.Location = new System.Drawing.Point(96, 76);
            this.mskemail.Mask = "LLLLL@LLLLLL";
            this.mskemail.Name = "mskemail";
            this.mskemail.Size = new System.Drawing.Size(199, 26);
            this.mskemail.TabIndex = 3;
            // 
            // lblEmai
            // 
            this.lblEmai.AutoSize = true;
            this.lblEmai.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmai.ForeColor = System.Drawing.Color.Black;
            this.lblEmai.Location = new System.Drawing.Point(11, 79);
            this.lblEmai.Name = "lblEmai";
            this.lblEmai.Size = new System.Drawing.Size(53, 18);
            this.lblEmai.TabIndex = 2;
            this.lblEmai.Text = "Email ";
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFullName.ForeColor = System.Drawing.Color.Black;
            this.lblFullName.Location = new System.Drawing.Point(11, 42);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(87, 18);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "Full Name ";
            // 
            // mskfullname
            // 
            this.mskfullname.BeepOnError = true;
            this.mskfullname.Location = new System.Drawing.Point(96, 36);
            this.mskfullname.Mask = "LLLLL LLLLLL";
            this.mskfullname.Name = "mskfullname";
            this.mskfullname.Size = new System.Drawing.Size(199, 26);
            this.mskfullname.TabIndex = 0;
            // 
            // gbid
            // 
            this.gbid.BackColor = System.Drawing.Color.Transparent;
            this.gbid.Controls.Add(this.lblid);
            this.gbid.Controls.Add(this.lblname);
            this.gbid.Controls.Add(this.lblphone);
            this.gbid.Controls.Add(this.lblage);
            this.gbid.Controls.Add(this.lblshift);
            this.gbid.Controls.Add(this.lblemail);
            this.gbid.Controls.Add(this.lblgender);
            this.gbid.Controls.Add(this.lbl6);
            this.gbid.Controls.Add(this.lbl7);
            this.gbid.Controls.Add(this.lbl5);
            this.gbid.Controls.Add(this.lbl4);
            this.gbid.Controls.Add(this.lbl3);
            this.gbid.Controls.Add(this.lbl2);
            this.gbid.Controls.Add(this.lbl1);
            this.gbid.Controls.Add(this.pbimage);
            this.gbid.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbid.ForeColor = System.Drawing.Color.Navy;
            this.gbid.Location = new System.Drawing.Point(41, 354);
            this.gbid.Name = "gbid";
            this.gbid.Size = new System.Drawing.Size(676, 192);
            this.gbid.TabIndex = 4;
            this.gbid.TabStop = false;
            this.gbid.Text = "ID card";
            // 
            // lblid
            // 
            this.lblid.AutoSize = true;
            this.lblid.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblid.ForeColor = System.Drawing.Color.White;
            this.lblid.Location = new System.Drawing.Point(74, 23);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(0, 18);
            this.lblid.TabIndex = 17;
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblname.ForeColor = System.Drawing.Color.White;
            this.lblname.Location = new System.Drawing.Point(74, 46);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(0, 18);
            this.lblname.TabIndex = 16;
            // 
            // lblphone
            // 
            this.lblphone.AutoSize = true;
            this.lblphone.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblphone.ForeColor = System.Drawing.Color.White;
            this.lblphone.Location = new System.Drawing.Point(74, 71);
            this.lblphone.Name = "lblphone";
            this.lblphone.Size = new System.Drawing.Size(0, 18);
            this.lblphone.TabIndex = 15;
            // 
            // lblage
            // 
            this.lblage.AutoSize = true;
            this.lblage.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblage.ForeColor = System.Drawing.Color.White;
            this.lblage.Location = new System.Drawing.Point(74, 95);
            this.lblage.Name = "lblage";
            this.lblage.Size = new System.Drawing.Size(0, 18);
            this.lblage.TabIndex = 14;
            // 
            // lblshift
            // 
            this.lblshift.AutoSize = true;
            this.lblshift.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblshift.ForeColor = System.Drawing.Color.White;
            this.lblshift.Location = new System.Drawing.Point(74, 120);
            this.lblshift.Name = "lblshift";
            this.lblshift.Size = new System.Drawing.Size(0, 18);
            this.lblshift.TabIndex = 13;
            // 
            // lblemail
            // 
            this.lblemail.AutoSize = true;
            this.lblemail.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblemail.ForeColor = System.Drawing.Color.White;
            this.lblemail.Location = new System.Drawing.Point(74, 144);
            this.lblemail.Name = "lblemail";
            this.lblemail.Size = new System.Drawing.Size(0, 18);
            this.lblemail.TabIndex = 12;
            // 
            // lblgender
            // 
            this.lblgender.AutoSize = true;
            this.lblgender.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgender.ForeColor = System.Drawing.Color.White;
            this.lblgender.Location = new System.Drawing.Point(74, 169);
            this.lblgender.Name = "lblgender";
            this.lblgender.Size = new System.Drawing.Size(0, 18);
            this.lblgender.TabIndex = 11;
            // 
            // lbl6
            // 
            this.lbl6.AutoSize = true;
            this.lbl6.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl6.ForeColor = System.Drawing.Color.Black;
            this.lbl6.Location = new System.Drawing.Point(10, 144);
            this.lbl6.Name = "lbl6";
            this.lbl6.Size = new System.Drawing.Size(58, 18);
            this.lbl6.TabIndex = 10;
            this.lbl6.Text = "Email :";
            // 
            // lbl7
            // 
            this.lbl7.AutoSize = true;
            this.lbl7.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl7.ForeColor = System.Drawing.Color.Black;
            this.lbl7.Location = new System.Drawing.Point(10, 169);
            this.lbl7.Name = "lbl7";
            this.lbl7.Size = new System.Drawing.Size(71, 18);
            this.lbl7.TabIndex = 9;
            this.lbl7.Text = "Gender :";
            // 
            // lbl5
            // 
            this.lbl5.AutoSize = true;
            this.lbl5.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl5.ForeColor = System.Drawing.Color.Black;
            this.lbl5.Location = new System.Drawing.Point(10, 120);
            this.lbl5.Name = "lbl5";
            this.lbl5.Size = new System.Drawing.Size(53, 18);
            this.lbl5.TabIndex = 8;
            this.lbl5.Text = "Shift :";
            // 
            // lbl4
            // 
            this.lbl4.AutoSize = true;
            this.lbl4.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl4.ForeColor = System.Drawing.Color.Black;
            this.lbl4.Location = new System.Drawing.Point(10, 95);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(45, 18);
            this.lbl4.TabIndex = 7;
            this.lbl4.Text = "Age :";
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.ForeColor = System.Drawing.Color.Black;
            this.lbl3.Location = new System.Drawing.Point(6, 71);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(63, 18);
            this.lbl3.TabIndex = 6;
            this.lbl3.Text = "Phone :";
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.ForeColor = System.Drawing.Color.Black;
            this.lbl2.Location = new System.Drawing.Point(7, 46);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(64, 18);
            this.lbl2.TabIndex = 5;
            this.lbl2.Text = "Name : ";
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.ForeColor = System.Drawing.Color.Black;
            this.lbl1.Location = new System.Drawing.Point(7, 22);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(39, 18);
            this.lbl1.TabIndex = 4;
            this.lbl1.Text = "ID : ";
            // 
            // pbimage
            // 
            this.pbimage.BackColor = System.Drawing.Color.Transparent;
            this.pbimage.Location = new System.Drawing.Point(480, 8);
            this.pbimage.Name = "pbimage";
            this.pbimage.Size = new System.Drawing.Size(190, 185);
            this.pbimage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbimage.TabIndex = 3;
            this.pbimage.TabStop = false;
            // 
            // gbOptions
            // 
            this.gbOptions.BackColor = System.Drawing.Color.Transparent;
            this.gbOptions.Controls.Add(this.gbview);
            this.gbOptions.Controls.Add(this.btnrandom);
            this.gbOptions.Controls.Add(this.btnedit);
            this.gbOptions.Controls.Add(this.btnremove);
            this.gbOptions.Controls.Add(this.btnadd);
            this.gbOptions.Location = new System.Drawing.Point(41, 563);
            this.gbOptions.Name = "gbOptions";
            this.gbOptions.Size = new System.Drawing.Size(1335, 66);
            this.gbOptions.TabIndex = 5;
            this.gbOptions.TabStop = false;
            // 
            // gbview
            // 
            this.gbview.Controls.Add(this.rbTile);
            this.gbview.Controls.Add(this.rbList);
            this.gbview.Controls.Add(this.rbLDitails);
            this.gbview.Controls.Add(this.rbLargIcon);
            this.gbview.Controls.Add(this.rbsmall);
            this.gbview.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbview.ForeColor = System.Drawing.Color.Navy;
            this.gbview.Location = new System.Drawing.Point(10, 14);
            this.gbview.Name = "gbview";
            this.gbview.Size = new System.Drawing.Size(434, 46);
            this.gbview.TabIndex = 11;
            this.gbview.TabStop = false;
            this.gbview.Text = "View Style";
            // 
            // rbTile
            // 
            this.rbTile.AutoSize = true;
            this.rbTile.ForeColor = System.Drawing.Color.Black;
            this.rbTile.Location = new System.Drawing.Point(347, 20);
            this.rbTile.Name = "rbTile";
            this.rbTile.Size = new System.Drawing.Size(57, 22);
            this.rbTile.TabIndex = 14;
            this.rbTile.TabStop = true;
            this.rbTile.Text = "Tile";
            this.rbTile.UseVisualStyleBackColor = true;
            this.rbTile.CheckedChanged += new System.EventHandler(this.rbTitle_CheckedChanged);
            // 
            // rbList
            // 
            this.rbList.AutoSize = true;
            this.rbList.ForeColor = System.Drawing.Color.Black;
            this.rbList.Location = new System.Drawing.Point(271, 20);
            this.rbList.Name = "rbList";
            this.rbList.Size = new System.Drawing.Size(57, 22);
            this.rbList.TabIndex = 13;
            this.rbList.TabStop = true;
            this.rbList.Text = "List";
            this.rbList.UseVisualStyleBackColor = true;
            this.rbList.CheckedChanged += new System.EventHandler(this.rbList_CheckedChanged);
            // 
            // rbLDitails
            // 
            this.rbLDitails.AutoSize = true;
            this.rbLDitails.ForeColor = System.Drawing.Color.Black;
            this.rbLDitails.Location = new System.Drawing.Point(176, 20);
            this.rbLDitails.Name = "rbLDitails";
            this.rbLDitails.Size = new System.Drawing.Size(82, 22);
            this.rbLDitails.TabIndex = 12;
            this.rbLDitails.TabStop = true;
            this.rbLDitails.Text = "Details";
            this.rbLDitails.UseVisualStyleBackColor = true;
            this.rbLDitails.CheckedChanged += new System.EventHandler(this.rbDetalis_CheckedChanged);
            // 
            // rbLargIcon
            // 
            this.rbLargIcon.AutoSize = true;
            this.rbLargIcon.ForeColor = System.Drawing.Color.Black;
            this.rbLargIcon.Location = new System.Drawing.Point(93, 20);
            this.rbLargIcon.Name = "rbLargIcon";
            this.rbLargIcon.Size = new System.Drawing.Size(63, 22);
            this.rbLargIcon.TabIndex = 11;
            this.rbLargIcon.TabStop = true;
            this.rbLargIcon.Text = "Larg";
            this.rbLargIcon.UseVisualStyleBackColor = true;
            this.rbLargIcon.CheckedChanged += new System.EventHandler(this.rbLargIcon_CheckedChanged);
            // 
            // rbsmall
            // 
            this.rbsmall.AutoSize = true;
            this.rbsmall.ForeColor = System.Drawing.Color.Black;
            this.rbsmall.Location = new System.Drawing.Point(6, 20);
            this.rbsmall.Name = "rbsmall";
            this.rbsmall.Size = new System.Drawing.Size(71, 22);
            this.rbsmall.TabIndex = 10;
            this.rbsmall.TabStop = true;
            this.rbsmall.Text = "Small";
            this.rbsmall.UseVisualStyleBackColor = true;
            this.rbsmall.CheckedChanged += new System.EventHandler(this.rbsmall_CheckedChanged);
            // 
            // btnrandom
            // 
            this.btnrandom.BackColor = System.Drawing.Color.White;
            this.btnrandom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnrandom.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnrandom.ForeColor = System.Drawing.Color.Yellow;
            this.btnrandom.Image = global::Employee_Management.Properties.Resources.icons8_dice_48;
            this.btnrandom.Location = new System.Drawing.Point(1024, 12);
            this.btnrandom.Name = "btnrandom";
            this.btnrandom.Size = new System.Drawing.Size(62, 48);
            this.btnrandom.TabIndex = 9;
            this.btnrandom.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnrandom.UseVisualStyleBackColor = false;
            this.btnrandom.Click += new System.EventHandler(this.btnrandom_Click);
            // 
            // btnedit
            // 
            this.btnedit.BackColor = System.Drawing.Color.White;
            this.btnedit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnedit.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnedit.ForeColor = System.Drawing.Color.Yellow;
            this.btnedit.Image = global::Employee_Management.Properties.Resources.icons8_edit_file_48;
            this.btnedit.Location = new System.Drawing.Point(1103, 11);
            this.btnedit.Name = "btnedit";
            this.btnedit.Size = new System.Drawing.Size(62, 48);
            this.btnedit.TabIndex = 8;
            this.btnedit.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnedit.UseVisualStyleBackColor = false;
            this.btnedit.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnremove
            // 
            this.btnremove.BackColor = System.Drawing.Color.White;
            this.btnremove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnremove.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnremove.ForeColor = System.Drawing.Color.Red;
            this.btnremove.Image = global::Employee_Management.Properties.Resources.icons8_remove_48;
            this.btnremove.Location = new System.Drawing.Point(1183, 11);
            this.btnremove.Name = "btnremove";
            this.btnremove.Size = new System.Drawing.Size(62, 48);
            this.btnremove.TabIndex = 7;
            this.btnremove.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnremove.UseVisualStyleBackColor = false;
            this.btnremove.Click += new System.EventHandler(this.btnremove_Click);
            // 
            // btnadd
            // 
            this.btnadd.BackColor = System.Drawing.Color.White;
            this.btnadd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnadd.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadd.ForeColor = System.Drawing.Color.Green;
            this.btnadd.Image = global::Employee_Management.Properties.Resources.icons8_add_48;
            this.btnadd.Location = new System.Drawing.Point(1267, 11);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(62, 48);
            this.btnadd.TabIndex = 6;
            this.btnadd.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnadd.UseVisualStyleBackColor = false;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // listView1
            // 
            this.listView1.HideSelection = false;
            this.listView1.LargeImageList = this.LargImage;
            this.listView1.Location = new System.Drawing.Point(41, 648);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(1335, 135);
            this.listView1.SmallImageList = this.Smallimage;
            this.listView1.TabIndex = 6;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Tile;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged_1);
            this.listView1.DoubleClick += new System.EventHandler(this.listView1_DoubleClick);
            // 
            // LargImage
            // 
            this.LargImage.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("LargImage.ImageStream")));
            this.LargImage.TransparentColor = System.Drawing.Color.Transparent;
            this.LargImage.Images.SetKeyName(0, "ChatGPT Image 17 فبراير 2026، 10_55_07 م.png");
            this.LargImage.Images.SetKeyName(1, "ChatGPT Image 17 فبراير 2026، 10_54_08 م.png");
            // 
            // Smallimage
            // 
            this.Smallimage.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("Smallimage.ImageStream")));
            this.Smallimage.TransparentColor = System.Drawing.Color.Transparent;
            this.Smallimage.Images.SetKeyName(0, "1730268.png");
            this.Smallimage.Images.SetKeyName(1, "1761895.png");
            // 
            // frmEmployeeManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackgroundImage = global::Employee_Management.Properties.Resources.ttt;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1411, 799);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.gbOptions);
            this.Controls.Add(this.gbid);
            this.Controls.Add(this.gbeinformation);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Tahoma", 7.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmEmployeeManagement";
            this.Text = "Employee Management";
            this.Load += new System.EventHandler(this.frmEmployeeManagement_Load);
            this.gbeinformation.ResumeLayout(false);
            this.gbeinformation.PerformLayout();
            this.gbshift.ResumeLayout(false);
            this.gbshift.PerformLayout();
            this.gbgender.ResumeLayout(false);
            this.gbgender.PerformLayout();
            this.gbid.ResumeLayout(false);
            this.gbid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbimage)).EndInit();
            this.gbOptions.ResumeLayout(false);
            this.gbview.ResumeLayout(false);
            this.gbview.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox gbeinformation;
        private System.Windows.Forms.MaskedTextBox mskfullname;
        private System.Windows.Forms.MaskedTextBox mskemail;
        private System.Windows.Forms.Label lblEmai;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lbldate;
        private System.Windows.Forms.MaskedTextBox mskphone;
        private System.Windows.Forms.Label lblPhon;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.GroupBox gbshift;
        private System.Windows.Forms.GroupBox gbgender;
        private System.Windows.Forms.RadioButton rbfemale;
        private System.Windows.Forms.RadioButton rbmale;
        private System.Windows.Forms.Label lblfrom;
        private System.Windows.Forms.Label lblto;
        private System.Windows.Forms.PictureBox pbimage;
        private System.Windows.Forms.GroupBox gbid;
        private System.Windows.Forms.Label lbl6;
        private System.Windows.Forms.Label lbl7;
        private System.Windows.Forms.Label lbl5;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lblphone;
        private System.Windows.Forms.Label lblage;
        private System.Windows.Forms.Label lblshift;
        private System.Windows.Forms.Label lblemail;
        private System.Windows.Forms.Label lblgender;
        private System.Windows.Forms.Label lblid;
        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.GroupBox gbOptions;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button btnremove;
        private System.Windows.Forms.Button btnedit;
        private System.Windows.Forms.Button btnrandom;
        private System.Windows.Forms.RadioButton rbsmall;
        private System.Windows.Forms.GroupBox gbview;
        private System.Windows.Forms.RadioButton rbLDitails;
        private System.Windows.Forms.RadioButton rbLargIcon;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ImageList LargImage;
        private System.Windows.Forms.ImageList Smallimage;
        private System.Windows.Forms.DateTimePicker timefrom;
        private System.Windows.Forms.DateTimePicker timeto;
        private System.Windows.Forms.RadioButton rbList;
        private System.Windows.Forms.RadioButton rbTile;
    }
}

