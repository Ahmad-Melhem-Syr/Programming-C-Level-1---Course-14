namespace Pizza_Project___
{
    partial class frmPizza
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPizza));
            this.lblmakeyourpizza = new System.Windows.Forms.Label();
            this.gbSize = new System.Windows.Forms.GroupBox();
            this.rbLarg = new System.Windows.Forms.RadioButton();
            this.rbMeduim = new System.Windows.Forms.RadioButton();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.gbToppings = new System.Windows.Forms.GroupBox();
            this.chkMushrooms = new System.Windows.Forms.CheckBox();
            this.chkTomatous = new System.Windows.Forms.CheckBox();
            this.chkOnion = new System.Windows.Forms.CheckBox();
            this.chkOlives = new System.Windows.Forms.CheckBox();
            this.chkPeppers = new System.Windows.Forms.CheckBox();
            this.chkExtraChess = new System.Windows.Forms.CheckBox();
            this.gbCrustType = new System.Windows.Forms.GroupBox();
            this.rbThinCrust = new System.Windows.Forms.RadioButton();
            this.rbThickCrust = new System.Windows.Forms.RadioButton();
            this.btnOrdrePizza = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.gbOrderSummary = new System.Windows.Forms.GroupBox();
            this.lblOrderWhereToEat = new System.Windows.Forms.Label();
            this.lblSummaryWhereToEat = new System.Windows.Forms.Label();
            this.lblOrderCrustType = new System.Windows.Forms.Label();
            this.lblSummaryCrustType = new System.Windows.Forms.Label();
            this.lblOrderToppings = new System.Windows.Forms.Label();
            this.lblSummaryToppings = new System.Windows.Forms.Label();
            this.lblOrderSize = new System.Windows.Forms.Label();
            this.lblSummarySize = new System.Windows.Forms.Label();
            this.lblTotalP = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.gbWhereToEat = new System.Windows.Forms.GroupBox();
            this.rbEatIn = new System.Windows.Forms.RadioButton();
            this.rbTakeOut = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.lblPricePer = new System.Windows.Forms.Label();
            this.lblquantity = new System.Windows.Forms.Label();
            this.numquantity = new System.Windows.Forms.NumericUpDown();
            this.gbSize.SuspendLayout();
            this.gbToppings.SuspendLayout();
            this.gbCrustType.SuspendLayout();
            this.gbOrderSummary.SuspendLayout();
            this.gbWhereToEat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numquantity)).BeginInit();
            this.SuspendLayout();
            // 
            // lblmakeyourpizza
            // 
            this.lblmakeyourpizza.AutoSize = true;
            this.lblmakeyourpizza.BackColor = System.Drawing.Color.Transparent;
            this.lblmakeyourpizza.Font = new System.Drawing.Font("Traditional Arabic", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmakeyourpizza.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lblmakeyourpizza.Location = new System.Drawing.Point(257, 19);
            this.lblmakeyourpizza.Name = "lblmakeyourpizza";
            this.lblmakeyourpizza.Size = new System.Drawing.Size(664, 123);
            this.lblmakeyourpizza.TabIndex = 0;
            this.lblmakeyourpizza.Text = "Make Your Pizza";
            // 
            // gbSize
            // 
            this.gbSize.BackColor = System.Drawing.Color.Transparent;
            this.gbSize.Controls.Add(this.rbLarg);
            this.gbSize.Controls.Add(this.rbMeduim);
            this.gbSize.Controls.Add(this.rbSmall);
            this.gbSize.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.gbSize.Location = new System.Drawing.Point(39, 119);
            this.gbSize.Name = "gbSize";
            this.gbSize.Size = new System.Drawing.Size(200, 172);
            this.gbSize.TabIndex = 1;
            this.gbSize.TabStop = false;
            this.gbSize.Text = "Size";
            // 
            // rbLarg
            // 
            this.rbLarg.AutoSize = true;
            this.rbLarg.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbLarg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.rbLarg.Location = new System.Drawing.Point(6, 130);
            this.rbLarg.Name = "rbLarg";
            this.rbLarg.Size = new System.Drawing.Size(57, 20);
            this.rbLarg.TabIndex = 2;
            this.rbLarg.TabStop = true;
            this.rbLarg.Tag = "15";
            this.rbLarg.Text = "Larg";
            this.rbLarg.UseVisualStyleBackColor = true;
            this.rbLarg.CheckedChanged += new System.EventHandler(this.rbLarg_CheckedChanged);
            // 
            // rbMeduim
            // 
            this.rbMeduim.AutoSize = true;
            this.rbMeduim.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbMeduim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.rbMeduim.Location = new System.Drawing.Point(6, 82);
            this.rbMeduim.Name = "rbMeduim";
            this.rbMeduim.Size = new System.Drawing.Size(77, 20);
            this.rbMeduim.TabIndex = 1;
            this.rbMeduim.TabStop = true;
            this.rbMeduim.Tag = "10";
            this.rbMeduim.Text = "Meduim";
            this.rbMeduim.UseVisualStyleBackColor = true;
            this.rbMeduim.CheckedChanged += new System.EventHandler(this.rbMeduim_CheckedChanged);
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbSmall.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.rbSmall.Location = new System.Drawing.Point(7, 37);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(61, 20);
            this.rbSmall.TabIndex = 0;
            this.rbSmall.TabStop = true;
            this.rbSmall.Tag = "5";
            this.rbSmall.Text = "Small";
            this.rbSmall.UseVisualStyleBackColor = true;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.rbSmall_CheckedChanged);
            // 
            // gbToppings
            // 
            this.gbToppings.Controls.Add(this.chkMushrooms);
            this.gbToppings.Controls.Add(this.chkTomatous);
            this.gbToppings.Controls.Add(this.chkOnion);
            this.gbToppings.Controls.Add(this.chkOlives);
            this.gbToppings.Controls.Add(this.chkPeppers);
            this.gbToppings.Controls.Add(this.chkExtraChess);
            this.gbToppings.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbToppings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.gbToppings.Location = new System.Drawing.Point(39, 310);
            this.gbToppings.Name = "gbToppings";
            this.gbToppings.Size = new System.Drawing.Size(200, 253);
            this.gbToppings.TabIndex = 2;
            this.gbToppings.TabStop = false;
            this.gbToppings.Text = "Toppings";
            // 
            // chkMushrooms
            // 
            this.chkMushrooms.AutoSize = true;
            this.chkMushrooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.chkMushrooms.Location = new System.Drawing.Point(7, 76);
            this.chkMushrooms.Name = "chkMushrooms";
            this.chkMushrooms.Size = new System.Drawing.Size(103, 20);
            this.chkMushrooms.TabIndex = 5;
            this.chkMushrooms.Tag = "5";
            this.chkMushrooms.Text = "Mushrooms";
            this.chkMushrooms.UseVisualStyleBackColor = true;
            this.chkMushrooms.CheckedChanged += new System.EventHandler(this.chkMushrooms_CheckedChanged);
            // 
            // chkTomatous
            // 
            this.chkTomatous.AutoSize = true;
            this.chkTomatous.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.chkTomatous.Location = new System.Drawing.Point(7, 115);
            this.chkTomatous.Name = "chkTomatous";
            this.chkTomatous.Size = new System.Drawing.Size(92, 20);
            this.chkTomatous.TabIndex = 4;
            this.chkTomatous.Tag = "5";
            this.chkTomatous.Text = "Tomatous";
            this.chkTomatous.UseVisualStyleBackColor = true;
            this.chkTomatous.CheckedChanged += new System.EventHandler(this.chkTomatous_CheckedChanged);
            // 
            // chkOnion
            // 
            this.chkOnion.AutoSize = true;
            this.chkOnion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.chkOnion.Location = new System.Drawing.Point(6, 155);
            this.chkOnion.Name = "chkOnion";
            this.chkOnion.Size = new System.Drawing.Size(65, 20);
            this.chkOnion.TabIndex = 3;
            this.chkOnion.Tag = "5";
            this.chkOnion.Text = "Onion";
            this.chkOnion.UseVisualStyleBackColor = true;
            this.chkOnion.CheckedChanged += new System.EventHandler(this.chkOnion_CheckedChanged);
            // 
            // chkOlives
            // 
            this.chkOlives.AutoSize = true;
            this.chkOlives.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.chkOlives.Location = new System.Drawing.Point(6, 190);
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Size = new System.Drawing.Size(67, 20);
            this.chkOlives.TabIndex = 2;
            this.chkOlives.Tag = "5";
            this.chkOlives.Text = "Olives";
            this.chkOlives.UseVisualStyleBackColor = true;
            this.chkOlives.CheckedChanged += new System.EventHandler(this.chkOlives_CheckedChanged);
            // 
            // chkPeppers
            // 
            this.chkPeppers.AutoSize = true;
            this.chkPeppers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.chkPeppers.Location = new System.Drawing.Point(7, 227);
            this.chkPeppers.Name = "chkPeppers";
            this.chkPeppers.Size = new System.Drawing.Size(82, 20);
            this.chkPeppers.TabIndex = 1;
            this.chkPeppers.Tag = "5";
            this.chkPeppers.Text = "Peppers";
            this.chkPeppers.UseVisualStyleBackColor = true;
            this.chkPeppers.CheckedChanged += new System.EventHandler(this.chkPeppers_CheckedChanged);
            // 
            // chkExtraChess
            // 
            this.chkExtraChess.AutoSize = true;
            this.chkExtraChess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.chkExtraChess.Location = new System.Drawing.Point(7, 39);
            this.chkExtraChess.Name = "chkExtraChess";
            this.chkExtraChess.Size = new System.Drawing.Size(105, 20);
            this.chkExtraChess.TabIndex = 0;
            this.chkExtraChess.Tag = "5";
            this.chkExtraChess.Text = "Extra Chess";
            this.chkExtraChess.UseVisualStyleBackColor = true;
            this.chkExtraChess.CheckedChanged += new System.EventHandler(this.chkExtraChess_CheckedChanged);
            // 
            // gbCrustType
            // 
            this.gbCrustType.Controls.Add(this.rbThinCrust);
            this.gbCrustType.Controls.Add(this.rbThickCrust);
            this.gbCrustType.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCrustType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.gbCrustType.Location = new System.Drawing.Point(39, 591);
            this.gbCrustType.Name = "gbCrustType";
            this.gbCrustType.Size = new System.Drawing.Size(215, 65);
            this.gbCrustType.TabIndex = 3;
            this.gbCrustType.TabStop = false;
            this.gbCrustType.Text = "Crust Type";
            // 
            // rbThinCrust
            // 
            this.rbThinCrust.AutoSize = true;
            this.rbThinCrust.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbThinCrust.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.rbThinCrust.Location = new System.Drawing.Point(12, 39);
            this.rbThinCrust.Name = "rbThinCrust";
            this.rbThinCrust.Size = new System.Drawing.Size(93, 20);
            this.rbThinCrust.TabIndex = 2;
            this.rbThinCrust.TabStop = true;
            this.rbThinCrust.Tag = "0";
            this.rbThinCrust.Text = "Thin Crust";
            this.rbThinCrust.UseVisualStyleBackColor = true;
            this.rbThinCrust.CheckedChanged += new System.EventHandler(this.rbThinCrust_CheckedChanged);
            // 
            // rbThickCrust
            // 
            this.rbThickCrust.AutoSize = true;
            this.rbThickCrust.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbThickCrust.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.rbThickCrust.Location = new System.Drawing.Point(109, 39);
            this.rbThickCrust.Name = "rbThickCrust";
            this.rbThickCrust.Size = new System.Drawing.Size(100, 20);
            this.rbThickCrust.TabIndex = 1;
            this.rbThickCrust.TabStop = true;
            this.rbThickCrust.Tag = "5";
            this.rbThickCrust.Text = "Think Crust";
            this.rbThickCrust.UseVisualStyleBackColor = true;
            this.rbThickCrust.CheckedChanged += new System.EventHandler(this.rbThickCrust_CheckedChanged);
            // 
            // btnOrdrePizza
            // 
            this.btnOrdrePizza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnOrdrePizza.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrdrePizza.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnOrdrePizza.Location = new System.Drawing.Point(521, 618);
            this.btnOrdrePizza.Name = "btnOrdrePizza";
            this.btnOrdrePizza.Size = new System.Drawing.Size(122, 45);
            this.btnOrdrePizza.TabIndex = 4;
            this.btnOrdrePizza.Text = "Order Pizza";
            this.btnOrdrePizza.UseVisualStyleBackColor = false;
            this.btnOrdrePizza.Click += new System.EventHandler(this.btnOrdrePizza_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnReset.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnReset.Location = new System.Drawing.Point(669, 618);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(122, 45);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // gbOrderSummary
            // 
            this.gbOrderSummary.Controls.Add(this.lblOrderWhereToEat);
            this.gbOrderSummary.Controls.Add(this.lblSummaryWhereToEat);
            this.gbOrderSummary.Controls.Add(this.lblOrderCrustType);
            this.gbOrderSummary.Controls.Add(this.lblSummaryCrustType);
            this.gbOrderSummary.Controls.Add(this.lblOrderToppings);
            this.gbOrderSummary.Controls.Add(this.lblSummaryToppings);
            this.gbOrderSummary.Controls.Add(this.lblOrderSize);
            this.gbOrderSummary.Controls.Add(this.lblSummarySize);
            this.gbOrderSummary.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbOrderSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.gbOrderSummary.Location = new System.Drawing.Point(908, 134);
            this.gbOrderSummary.Name = "gbOrderSummary";
            this.gbOrderSummary.Size = new System.Drawing.Size(269, 211);
            this.gbOrderSummary.TabIndex = 6;
            this.gbOrderSummary.TabStop = false;
            this.gbOrderSummary.Text = "Order Summary";
            // 
            // lblOrderWhereToEat
            // 
            this.lblOrderWhereToEat.AutoSize = true;
            this.lblOrderWhereToEat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.lblOrderWhereToEat.Location = new System.Drawing.Point(107, 176);
            this.lblOrderWhereToEat.Name = "lblOrderWhereToEat";
            this.lblOrderWhereToEat.Size = new System.Drawing.Size(98, 16);
            this.lblOrderWhereToEat.TabIndex = 7;
            this.lblOrderWhereToEat.Text = "Where To Eat ";
            // 
            // lblSummaryWhereToEat
            // 
            this.lblSummaryWhereToEat.AutoSize = true;
            this.lblSummaryWhereToEat.Location = new System.Drawing.Point(7, 176);
            this.lblSummaryWhereToEat.Name = "lblSummaryWhereToEat";
            this.lblSummaryWhereToEat.Size = new System.Drawing.Size(107, 16);
            this.lblSummaryWhereToEat.TabIndex = 6;
            this.lblSummaryWhereToEat.Text = "Where To Eat : ";
            // 
            // lblOrderCrustType
            // 
            this.lblOrderCrustType.AutoSize = true;
            this.lblOrderCrustType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.lblOrderCrustType.Location = new System.Drawing.Point(107, 138);
            this.lblOrderCrustType.Name = "lblOrderCrustType";
            this.lblOrderCrustType.Size = new System.Drawing.Size(77, 16);
            this.lblOrderCrustType.TabIndex = 5;
            this.lblOrderCrustType.Text = "Crust Type";
            // 
            // lblSummaryCrustType
            // 
            this.lblSummaryCrustType.AutoSize = true;
            this.lblSummaryCrustType.Location = new System.Drawing.Point(7, 138);
            this.lblSummaryCrustType.Name = "lblSummaryCrustType";
            this.lblSummaryCrustType.Size = new System.Drawing.Size(90, 16);
            this.lblSummaryCrustType.TabIndex = 4;
            this.lblSummaryCrustType.Text = "Crust Type : ";
            // 
            // lblOrderToppings
            // 
            this.lblOrderToppings.AutoSize = true;
            this.lblOrderToppings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.lblOrderToppings.Location = new System.Drawing.Point(6, 88);
            this.lblOrderToppings.Name = "lblOrderToppings";
            this.lblOrderToppings.Size = new System.Drawing.Size(68, 16);
            this.lblOrderToppings.TabIndex = 3;
            this.lblOrderToppings.Text = "Toppings ";
            // 
            // lblSummaryToppings
            // 
            this.lblSummaryToppings.AutoSize = true;
            this.lblSummaryToppings.Location = new System.Drawing.Point(7, 61);
            this.lblSummaryToppings.Name = "lblSummaryToppings";
            this.lblSummaryToppings.Size = new System.Drawing.Size(77, 16);
            this.lblSummaryToppings.TabIndex = 2;
            this.lblSummaryToppings.Text = "Toppings : ";
            // 
            // lblOrderSize
            // 
            this.lblOrderSize.AutoSize = true;
            this.lblOrderSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.lblOrderSize.Location = new System.Drawing.Point(107, 34);
            this.lblOrderSize.Name = "lblOrderSize";
            this.lblOrderSize.Size = new System.Drawing.Size(46, 16);
            this.lblOrderSize.TabIndex = 1;
            this.lblOrderSize.Text = "Size : ";
            // 
            // lblSummarySize
            // 
            this.lblSummarySize.AutoSize = true;
            this.lblSummarySize.Location = new System.Drawing.Point(7, 34);
            this.lblSummarySize.Name = "lblSummarySize";
            this.lblSummarySize.Size = new System.Drawing.Size(46, 16);
            this.lblSummarySize.TabIndex = 0;
            this.lblSummarySize.Text = "Size : ";
            // 
            // lblTotalP
            // 
            this.lblTotalP.AutoSize = true;
            this.lblTotalP.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lblTotalP.Location = new System.Drawing.Point(980, 591);
            this.lblTotalP.Name = "lblTotalP";
            this.lblTotalP.Size = new System.Drawing.Size(116, 16);
            this.lblTotalP.TabIndex = 7;
            this.lblTotalP.Text = "Price per piece : ";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.Location = new System.Drawing.Point(1070, 622);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(85, 34);
            this.lblPrice.TabIndex = 8;
            this.lblPrice.Text = "Price";
            // 
            // gbWhereToEat
            // 
            this.gbWhereToEat.Controls.Add(this.rbEatIn);
            this.gbWhereToEat.Controls.Add(this.rbTakeOut);
            this.gbWhereToEat.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbWhereToEat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.gbWhereToEat.Location = new System.Drawing.Point(278, 611);
            this.gbWhereToEat.Name = "gbWhereToEat";
            this.gbWhereToEat.Size = new System.Drawing.Size(200, 45);
            this.gbWhereToEat.TabIndex = 9;
            this.gbWhereToEat.TabStop = false;
            this.gbWhereToEat.Text = "WhereToEat";
            // 
            // rbEatIn
            // 
            this.rbEatIn.AutoSize = true;
            this.rbEatIn.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbEatIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.rbEatIn.Location = new System.Drawing.Point(6, 22);
            this.rbEatIn.Name = "rbEatIn";
            this.rbEatIn.Size = new System.Drawing.Size(66, 20);
            this.rbEatIn.TabIndex = 2;
            this.rbEatIn.TabStop = true;
            this.rbEatIn.Tag = "0";
            this.rbEatIn.Text = "Eat In";
            this.rbEatIn.UseVisualStyleBackColor = true;
            this.rbEatIn.CheckedChanged += new System.EventHandler(this.rbEatIn_CheckedChanged);
            // 
            // rbTakeOut
            // 
            this.rbTakeOut.AutoSize = true;
            this.rbTakeOut.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbTakeOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.rbTakeOut.Location = new System.Drawing.Point(115, 19);
            this.rbTakeOut.Name = "rbTakeOut";
            this.rbTakeOut.Size = new System.Drawing.Size(85, 20);
            this.rbTakeOut.TabIndex = 1;
            this.rbTakeOut.TabStop = true;
            this.rbTakeOut.Tag = "0";
            this.rbTakeOut.Text = "Take Out";
            this.rbTakeOut.UseVisualStyleBackColor = true;
            this.rbTakeOut.CheckedChanged += new System.EventHandler(this.rbTakeOut_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(905, 368);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(204, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "Specify the quantity needed : ";
            // 
            // lblPricePer
            // 
            this.lblPricePer.AutoSize = true;
            this.lblPricePer.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPricePer.Location = new System.Drawing.Point(915, 416);
            this.lblPricePer.Name = "lblPricePer";
            this.lblPricePer.Size = new System.Drawing.Size(137, 16);
            this.lblPricePer.TabIndex = 12;
            this.lblPricePer.Text = "Price per quantity : ";
            // 
            // lblquantity
            // 
            this.lblquantity.AutoSize = true;
            this.lblquantity.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblquantity.Location = new System.Drawing.Point(1049, 416);
            this.lblquantity.Name = "lblquantity";
            this.lblquantity.Size = new System.Drawing.Size(23, 16);
            this.lblquantity.TabIndex = 13;
            this.lblquantity.Text = "$0";
            // 
            // numquantity
            // 
            this.numquantity.ForeColor = System.Drawing.Color.Red;
            this.numquantity.Location = new System.Drawing.Point(1107, 368);
            this.numquantity.Name = "numquantity";
            this.numquantity.Size = new System.Drawing.Size(62, 24);
            this.numquantity.TabIndex = 14;
            this.numquantity.ValueChanged += new System.EventHandler(this.numquantity_ValueChanged);
            // 
            // frmPizza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Pizza_Project___.Properties.Resources.fff;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1181, 687);
            this.Controls.Add(this.numquantity);
            this.Controls.Add(this.lblquantity);
            this.Controls.Add(this.lblPricePer);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gbWhereToEat);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblTotalP);
            this.Controls.Add(this.gbOrderSummary);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnOrdrePizza);
            this.Controls.Add(this.gbCrustType);
            this.Controls.Add(this.gbToppings);
            this.Controls.Add(this.gbSize);
            this.Controls.Add(this.lblmakeyourpizza);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.Color.Red;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPizza";
            this.Text = "Pizza";
            this.Load += new System.EventHandler(this.frmPizza_Load);
            this.gbSize.ResumeLayout(false);
            this.gbSize.PerformLayout();
            this.gbToppings.ResumeLayout(false);
            this.gbToppings.PerformLayout();
            this.gbCrustType.ResumeLayout(false);
            this.gbCrustType.PerformLayout();
            this.gbOrderSummary.ResumeLayout(false);
            this.gbOrderSummary.PerformLayout();
            this.gbWhereToEat.ResumeLayout(false);
            this.gbWhereToEat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numquantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblmakeyourpizza;
        private System.Windows.Forms.GroupBox gbSize;
        private System.Windows.Forms.RadioButton rbLarg;
        private System.Windows.Forms.RadioButton rbMeduim;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.GroupBox gbToppings;
        private System.Windows.Forms.CheckBox chkMushrooms;
        private System.Windows.Forms.CheckBox chkTomatous;
        private System.Windows.Forms.CheckBox chkOnion;
        private System.Windows.Forms.CheckBox chkOlives;
        private System.Windows.Forms.CheckBox chkPeppers;
        private System.Windows.Forms.CheckBox chkExtraChess;
        private System.Windows.Forms.GroupBox gbCrustType;
        private System.Windows.Forms.RadioButton rbThinCrust;
        private System.Windows.Forms.RadioButton rbThickCrust;
        private System.Windows.Forms.Button btnOrdrePizza;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox gbOrderSummary;
        private System.Windows.Forms.Label lblOrderToppings;
        private System.Windows.Forms.Label lblSummaryToppings;
        private System.Windows.Forms.Label lblOrderSize;
        private System.Windows.Forms.Label lblSummarySize;
        private System.Windows.Forms.Label lblOrderWhereToEat;
        private System.Windows.Forms.Label lblSummaryWhereToEat;
        private System.Windows.Forms.Label lblOrderCrustType;
        private System.Windows.Forms.Label lblSummaryCrustType;
        private System.Windows.Forms.Label lblTotalP;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.GroupBox gbWhereToEat;
        private System.Windows.Forms.RadioButton rbEatIn;
        private System.Windows.Forms.RadioButton rbTakeOut;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPricePer;
        private System.Windows.Forms.Label lblquantity;
        private System.Windows.Forms.NumericUpDown numquantity;
    }
}

