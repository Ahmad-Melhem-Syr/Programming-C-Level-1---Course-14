namespace Pizza_Project
{
    partial class Form1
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
            this.labMakeYourPizza = new System.Windows.Forms.Label();
            this.gpSize = new System.Windows.Forms.GroupBox();
            this.rpLarg = new System.Windows.Forms.RadioButton();
            this.rpSmall = new System.Windows.Forms.RadioButton();
            this.rpMeduim = new System.Windows.Forms.RadioButton();
            this.grpToppings = new System.Windows.Forms.GroupBox();
            this.chkOnion = new System.Windows.Forms.CheckBox();
            this.chkOlives = new System.Windows.Forms.CheckBox();
            this.chkPeppers = new System.Windows.Forms.CheckBox();
            this.chkMushrooms = new System.Windows.Forms.CheckBox();
            this.chkTomatoes = new System.Windows.Forms.CheckBox();
            this.chkExtraChess = new System.Windows.Forms.CheckBox();
            this.gpOrder = new System.Windows.Forms.GroupBox();
            this.gpToppings = new System.Windows.Forms.GroupBox();
            this.lapToppingsPeppers = new System.Windows.Forms.Label();
            this.lapToppingsOlives = new System.Windows.Forms.Label();
            this.lapToppinsOnion = new System.Windows.Forms.Label();
            this.lapToppingsTomatoes = new System.Windows.Forms.Label();
            this.lapToppingsMushrooms = new System.Windows.Forms.Label();
            this.lapToppingsExtraChess = new System.Windows.Forms.Label();
            this.labNoToppings = new System.Windows.Forms.Label();
            this.labToppings = new System.Windows.Forms.Label();
            this.lapSML = new System.Windows.Forms.Label();
            this.labSize = new System.Windows.Forms.Label();
            this.grCrustType = new System.Windows.Forms.GroupBox();
            this.rpThinkCrust = new System.Windows.Forms.RadioButton();
            this.rpThinCrust = new System.Windows.Forms.RadioButton();
            this.gpWhereToEat = new System.Windows.Forms.GroupBox();
            this.rbTakeOut = new System.Windows.Forms.RadioButton();
            this.rpEatIn = new System.Windows.Forms.RadioButton();
            this.labTotalPnice = new System.Windows.Forms.Label();
            this.btnOrderPizza = new System.Windows.Forms.Button();
            this.btnResetForm = new System.Windows.Forms.Button();
            this.labCrust = new System.Windows.Forms.Label();
            this.lapCrustThin_Think = new System.Windows.Forms.Label();
            this.lapWhereToEat = new System.Windows.Forms.Label();
            this.labWhereToEat = new System.Windows.Forms.Label();
            this.labPnice = new System.Windows.Forms.Label();
            this.labCharacter = new System.Windows.Forms.Label();
            this.gpSize.SuspendLayout();
            this.grpToppings.SuspendLayout();
            this.gpOrder.SuspendLayout();
            this.gpToppings.SuspendLayout();
            this.grCrustType.SuspendLayout();
            this.gpWhereToEat.SuspendLayout();
            this.SuspendLayout();
            // 
            // labMakeYourPizza
            // 
            this.labMakeYourPizza.AutoSize = true;
            this.labMakeYourPizza.Font = new System.Drawing.Font("Segoe Print", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labMakeYourPizza.ForeColor = System.Drawing.Color.Red;
            this.labMakeYourPizza.Location = new System.Drawing.Point(210, 21);
            this.labMakeYourPizza.Name = "labMakeYourPizza";
            this.labMakeYourPizza.Size = new System.Drawing.Size(545, 105);
            this.labMakeYourPizza.TabIndex = 0;
            this.labMakeYourPizza.Text = "Make Your Pizza";
            // 
            // gpSize
            // 
            this.gpSize.Controls.Add(this.rpLarg);
            this.gpSize.Controls.Add(this.rpSmall);
            this.gpSize.Controls.Add(this.rpMeduim);
            this.gpSize.Location = new System.Drawing.Point(38, 163);
            this.gpSize.Name = "gpSize";
            this.gpSize.Size = new System.Drawing.Size(160, 156);
            this.gpSize.TabIndex = 1;
            this.gpSize.TabStop = false;
            this.gpSize.Text = "Size";
            // 
            // rpLarg
            // 
            this.rpLarg.AutoSize = true;
            this.rpLarg.Location = new System.Drawing.Point(6, 116);
            this.rpLarg.Name = "rpLarg";
            this.rpLarg.Size = new System.Drawing.Size(56, 21);
            this.rpLarg.TabIndex = 4;
            this.rpLarg.Tag = "15";
            this.rpLarg.Text = "Larg";
            this.rpLarg.UseVisualStyleBackColor = true;
            this.rpLarg.CheckedChanged += new System.EventHandler(this.rpLarg_CheckedChanged);
            this.rpLarg.MouseClick += new System.Windows.Forms.MouseEventHandler(this.rpLargClickPnice);
            // 
            // rpSmall
            // 
            this.rpSmall.AutoSize = true;
            this.rpSmall.Location = new System.Drawing.Point(6, 34);
            this.rpSmall.Name = "rpSmall";
            this.rpSmall.Size = new System.Drawing.Size(60, 21);
            this.rpSmall.TabIndex = 2;
            this.rpSmall.Tag = "5";
            this.rpSmall.Text = "Small";
            this.rpSmall.UseVisualStyleBackColor = true;
            this.rpSmall.CheckedChanged += new System.EventHandler(this.rpSmall_CheckedChanged);
            this.rpSmall.MouseClick += new System.Windows.Forms.MouseEventHandler(this.rpSmallClickPnice);
            // 
            // rpMeduim
            // 
            this.rpMeduim.AutoSize = true;
            this.rpMeduim.Location = new System.Drawing.Point(6, 75);
            this.rpMeduim.Name = "rpMeduim";
            this.rpMeduim.Size = new System.Drawing.Size(76, 21);
            this.rpMeduim.TabIndex = 3;
            this.rpMeduim.Tag = "10";
            this.rpMeduim.Text = "Meduim";
            this.rpMeduim.UseVisualStyleBackColor = true;
            this.rpMeduim.CheckedChanged += new System.EventHandler(this.rpMeduim_CheckedChanged);
            this.rpMeduim.MouseClick += new System.Windows.Forms.MouseEventHandler(this.rpMeduimClickPnice);
            // 
            // grpToppings
            // 
            this.grpToppings.Controls.Add(this.chkOnion);
            this.grpToppings.Controls.Add(this.chkOlives);
            this.grpToppings.Controls.Add(this.chkPeppers);
            this.grpToppings.Controls.Add(this.chkMushrooms);
            this.grpToppings.Controls.Add(this.chkTomatoes);
            this.grpToppings.Controls.Add(this.chkExtraChess);
            this.grpToppings.Location = new System.Drawing.Point(336, 163);
            this.grpToppings.Name = "grpToppings";
            this.grpToppings.Size = new System.Drawing.Size(243, 156);
            this.grpToppings.TabIndex = 5;
            this.grpToppings.TabStop = false;
            this.grpToppings.Text = "Toppings";
            // 
            // chkOnion
            // 
            this.chkOnion.AutoSize = true;
            this.chkOnion.Location = new System.Drawing.Point(134, 34);
            this.chkOnion.Name = "chkOnion";
            this.chkOnion.Size = new System.Drawing.Size(66, 21);
            this.chkOnion.TabIndex = 9;
            this.chkOnion.Tag = "5";
            this.chkOnion.Text = "Onion";
            this.chkOnion.UseVisualStyleBackColor = true;
            this.chkOnion.CheckedChanged += new System.EventHandler(this.chkOnion_CheckedChanged);
            this.chkOnion.MouseClick += new System.Windows.Forms.MouseEventHandler(this.chkOnionClick);
            // 
            // chkOlives
            // 
            this.chkOlives.AutoSize = true;
            this.chkOlives.Location = new System.Drawing.Point(134, 75);
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Size = new System.Drawing.Size(65, 21);
            this.chkOlives.TabIndex = 10;
            this.chkOlives.Tag = "5";
            this.chkOlives.Text = "Olives";
            this.chkOlives.UseVisualStyleBackColor = true;
            this.chkOlives.CheckedChanged += new System.EventHandler(this.chkOlives_CheckedChanged);
            this.chkOlives.MouseClick += new System.Windows.Forms.MouseEventHandler(this.chkOlivesClick);
            // 
            // chkPeppers
            // 
            this.chkPeppers.AutoSize = true;
            this.chkPeppers.Location = new System.Drawing.Point(134, 117);
            this.chkPeppers.Name = "chkPeppers";
            this.chkPeppers.Size = new System.Drawing.Size(79, 21);
            this.chkPeppers.TabIndex = 11;
            this.chkPeppers.Tag = "5";
            this.chkPeppers.Text = "Peppers";
            this.chkPeppers.UseVisualStyleBackColor = true;
            this.chkPeppers.CheckedChanged += new System.EventHandler(this.chkPeppers_CheckedChanged);
            this.chkPeppers.MouseClick += new System.Windows.Forms.MouseEventHandler(this.chkPeppersClick);
            // 
            // chkMushrooms
            // 
            this.chkMushrooms.AutoSize = true;
            this.chkMushrooms.Location = new System.Drawing.Point(6, 75);
            this.chkMushrooms.Name = "chkMushrooms";
            this.chkMushrooms.Size = new System.Drawing.Size(101, 21);
            this.chkMushrooms.TabIndex = 7;
            this.chkMushrooms.Tag = "5";
            this.chkMushrooms.Text = "Mushrooms";
            this.chkMushrooms.UseVisualStyleBackColor = true;
            this.chkMushrooms.CheckedChanged += new System.EventHandler(this.chkMushrooms_CheckedChanged);
            this.chkMushrooms.MouseClick += new System.Windows.Forms.MouseEventHandler(this.chkMushroomsClick);
            // 
            // chkTomatoes
            // 
            this.chkTomatoes.AutoSize = true;
            this.chkTomatoes.Location = new System.Drawing.Point(6, 116);
            this.chkTomatoes.Name = "chkTomatoes";
            this.chkTomatoes.Size = new System.Drawing.Size(91, 21);
            this.chkTomatoes.TabIndex = 8;
            this.chkTomatoes.Tag = "5";
            this.chkTomatoes.Text = "Tomatoes";
            this.chkTomatoes.UseVisualStyleBackColor = true;
            this.chkTomatoes.CheckedChanged += new System.EventHandler(this.chkTomatoes_CheckedChanged);
            this.chkTomatoes.MouseClick += new System.Windows.Forms.MouseEventHandler(this.chkTomatoesClick);
            // 
            // chkExtraChess
            // 
            this.chkExtraChess.AutoSize = true;
            this.chkExtraChess.Location = new System.Drawing.Point(6, 34);
            this.chkExtraChess.Name = "chkExtraChess";
            this.chkExtraChess.Size = new System.Drawing.Size(103, 21);
            this.chkExtraChess.TabIndex = 6;
            this.chkExtraChess.Tag = "5";
            this.chkExtraChess.Text = "Extra Chess";
            this.chkExtraChess.UseVisualStyleBackColor = true;
            this.chkExtraChess.CheckedChanged += new System.EventHandler(this.chkExtraChess_CheckedChanged_1);
            this.chkExtraChess.MouseClick += new System.Windows.Forms.MouseEventHandler(this.chkExtraChessClick);
            // 
            // gpOrder
            // 
            this.gpOrder.Controls.Add(this.gpToppings);
            this.gpOrder.Controls.Add(this.labToppings);
            this.gpOrder.Controls.Add(this.lapSML);
            this.gpOrder.Controls.Add(this.labSize);
            this.gpOrder.Location = new System.Drawing.Point(698, 163);
            this.gpOrder.Name = "gpOrder";
            this.gpOrder.Size = new System.Drawing.Size(242, 228);
            this.gpOrder.TabIndex = 20;
            this.gpOrder.TabStop = false;
            this.gpOrder.Text = "Order Summary";
            // 
            // gpToppings
            // 
            this.gpToppings.Controls.Add(this.lapToppingsPeppers);
            this.gpToppings.Controls.Add(this.lapToppingsOlives);
            this.gpToppings.Controls.Add(this.lapToppinsOnion);
            this.gpToppings.Controls.Add(this.lapToppingsTomatoes);
            this.gpToppings.Controls.Add(this.lapToppingsMushrooms);
            this.gpToppings.Controls.Add(this.lapToppingsExtraChess);
            this.gpToppings.Controls.Add(this.labNoToppings);
            this.gpToppings.Location = new System.Drawing.Point(0, 94);
            this.gpToppings.Name = "gpToppings";
            this.gpToppings.Size = new System.Drawing.Size(242, 134);
            this.gpToppings.TabIndex = 23;
            this.gpToppings.TabStop = false;
            // 
            // lapToppingsPeppers
            // 
            this.lapToppingsPeppers.AutoSize = true;
            this.lapToppingsPeppers.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lapToppingsPeppers.Location = new System.Drawing.Point(186, 71);
            this.lapToppingsPeppers.Name = "lapToppingsPeppers";
            this.lapToppingsPeppers.Size = new System.Drawing.Size(0, 16);
            this.lapToppingsPeppers.TabIndex = 19;
            // 
            // lapToppingsOlives
            // 
            this.lapToppingsOlives.AutoSize = true;
            this.lapToppingsOlives.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lapToppingsOlives.Location = new System.Drawing.Point(186, 46);
            this.lapToppingsOlives.Name = "lapToppingsOlives";
            this.lapToppingsOlives.Size = new System.Drawing.Size(0, 16);
            this.lapToppingsOlives.TabIndex = 18;
            // 
            // lapToppinsOnion
            // 
            this.lapToppinsOnion.AutoSize = true;
            this.lapToppinsOnion.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lapToppinsOnion.Location = new System.Drawing.Point(186, 20);
            this.lapToppinsOnion.Name = "lapToppinsOnion";
            this.lapToppinsOnion.Size = new System.Drawing.Size(0, 16);
            this.lapToppinsOnion.TabIndex = 17;
            // 
            // lapToppingsTomatoes
            // 
            this.lapToppingsTomatoes.AutoSize = true;
            this.lapToppingsTomatoes.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lapToppingsTomatoes.Location = new System.Drawing.Point(98, 71);
            this.lapToppingsTomatoes.Name = "lapToppingsTomatoes";
            this.lapToppingsTomatoes.Size = new System.Drawing.Size(0, 16);
            this.lapToppingsTomatoes.TabIndex = 16;
            // 
            // lapToppingsMushrooms
            // 
            this.lapToppingsMushrooms.AutoSize = true;
            this.lapToppingsMushrooms.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lapToppingsMushrooms.Location = new System.Drawing.Point(98, 46);
            this.lapToppingsMushrooms.Name = "lapToppingsMushrooms";
            this.lapToppingsMushrooms.Size = new System.Drawing.Size(0, 16);
            this.lapToppingsMushrooms.TabIndex = 15;
            // 
            // lapToppingsExtraChess
            // 
            this.lapToppingsExtraChess.AutoSize = true;
            this.lapToppingsExtraChess.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lapToppingsExtraChess.Location = new System.Drawing.Point(98, 20);
            this.lapToppingsExtraChess.Name = "lapToppingsExtraChess";
            this.lapToppingsExtraChess.Size = new System.Drawing.Size(0, 16);
            this.lapToppingsExtraChess.TabIndex = 14;
            // 
            // labNoToppings
            // 
            this.labNoToppings.AutoSize = true;
            this.labNoToppings.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labNoToppings.Location = new System.Drawing.Point(6, 20);
            this.labNoToppings.Name = "labNoToppings";
            this.labNoToppings.Size = new System.Drawing.Size(84, 16);
            this.labNoToppings.TabIndex = 24;
            this.labNoToppings.Text = "No Toppings";
            // 
            // labToppings
            // 
            this.labToppings.AutoSize = true;
            this.labToppings.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labToppings.Location = new System.Drawing.Point(7, 75);
            this.labToppings.Name = "labToppings";
            this.labToppings.Size = new System.Drawing.Size(77, 16);
            this.labToppings.TabIndex = 22;
            this.labToppings.Text = "Toppings : ";
            // 
            // lapSML
            // 
            this.lapSML.AutoSize = true;
            this.lapSML.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lapSML.Location = new System.Drawing.Point(57, 36);
            this.lapSML.Name = "lapSML";
            this.lapSML.Size = new System.Drawing.Size(0, 16);
            this.lapSML.TabIndex = 10;
            // 
            // labSize
            // 
            this.labSize.AutoSize = true;
            this.labSize.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labSize.Location = new System.Drawing.Point(7, 34);
            this.labSize.Name = "labSize";
            this.labSize.Size = new System.Drawing.Size(46, 16);
            this.labSize.TabIndex = 21;
            this.labSize.Text = "Size : ";
            // 
            // grCrustType
            // 
            this.grCrustType.Controls.Add(this.rpThinkCrust);
            this.grCrustType.Controls.Add(this.rpThinCrust);
            this.grCrustType.Location = new System.Drawing.Point(38, 440);
            this.grCrustType.Name = "grCrustType";
            this.grCrustType.Size = new System.Drawing.Size(200, 100);
            this.grCrustType.TabIndex = 12;
            this.grCrustType.TabStop = false;
            this.grCrustType.Text = "Crust Type";
            // 
            // rpThinkCrust
            // 
            this.rpThinkCrust.AutoSize = true;
            this.rpThinkCrust.Location = new System.Drawing.Point(6, 73);
            this.rpThinkCrust.Name = "rpThinkCrust";
            this.rpThinkCrust.Size = new System.Drawing.Size(99, 21);
            this.rpThinkCrust.TabIndex = 14;
            this.rpThinkCrust.TabStop = true;
            this.rpThinkCrust.Tag = "5";
            this.rpThinkCrust.Text = "Think Crust";
            this.rpThinkCrust.UseVisualStyleBackColor = true;
            this.rpThinkCrust.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lapThinkCrustClick);
            // 
            // rpThinCrust
            // 
            this.rpThinCrust.AutoSize = true;
            this.rpThinCrust.Location = new System.Drawing.Point(7, 37);
            this.rpThinCrust.Name = "rpThinCrust";
            this.rpThinCrust.Size = new System.Drawing.Size(92, 21);
            this.rpThinCrust.TabIndex = 13;
            this.rpThinCrust.TabStop = true;
            this.rpThinCrust.Tag = "3";
            this.rpThinCrust.Text = "Thin Curst";
            this.rpThinCrust.UseVisualStyleBackColor = true;
            this.rpThinCrust.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lapThinCrustClick);
            // 
            // gpWhereToEat
            // 
            this.gpWhereToEat.Controls.Add(this.rbTakeOut);
            this.gpWhereToEat.Controls.Add(this.rpEatIn);
            this.gpWhereToEat.Location = new System.Drawing.Point(336, 440);
            this.gpWhereToEat.Name = "gpWhereToEat";
            this.gpWhereToEat.Size = new System.Drawing.Size(200, 100);
            this.gpWhereToEat.TabIndex = 15;
            this.gpWhereToEat.TabStop = false;
            this.gpWhereToEat.Text = "Where To Eat";
            // 
            // rbTakeOut
            // 
            this.rbTakeOut.AutoSize = true;
            this.rbTakeOut.Location = new System.Drawing.Point(19, 73);
            this.rbTakeOut.Name = "rbTakeOut";
            this.rbTakeOut.Size = new System.Drawing.Size(85, 21);
            this.rbTakeOut.TabIndex = 17;
            this.rbTakeOut.TabStop = true;
            this.rbTakeOut.Text = "Take Out";
            this.rbTakeOut.UseVisualStyleBackColor = true;
            this.rbTakeOut.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lapTakeOutClick);
            // 
            // rpEatIn
            // 
            this.rpEatIn.AutoSize = true;
            this.rpEatIn.Location = new System.Drawing.Point(19, 37);
            this.rpEatIn.Name = "rpEatIn";
            this.rpEatIn.Size = new System.Drawing.Size(65, 21);
            this.rpEatIn.TabIndex = 16;
            this.rpEatIn.TabStop = true;
            this.rpEatIn.Text = "Eat In";
            this.rpEatIn.UseVisualStyleBackColor = true;
            this.rpEatIn.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lapEatInClick);
            // 
            // labTotalPnice
            // 
            this.labTotalPnice.AutoSize = true;
            this.labTotalPnice.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labTotalPnice.Location = new System.Drawing.Point(760, 591);
            this.labTotalPnice.Name = "labTotalPnice";
            this.labTotalPnice.Size = new System.Drawing.Size(86, 16);
            this.labTotalPnice.TabIndex = 27;
            this.labTotalPnice.Text = "Total Pnice :";
            // 
            // btnOrderPizza
            // 
            this.btnOrderPizza.Location = new System.Drawing.Point(336, 579);
            this.btnOrderPizza.Name = "btnOrderPizza";
            this.btnOrderPizza.Size = new System.Drawing.Size(122, 40);
            this.btnOrderPizza.TabIndex = 18;
            this.btnOrderPizza.Text = "Order Pizza";
            this.btnOrderPizza.UseVisualStyleBackColor = true;
            this.btnOrderPizza.Click += new System.EventHandler(this.btnOrderPizza_Click);
            // 
            // btnResetForm
            // 
            this.btnResetForm.Location = new System.Drawing.Point(541, 579);
            this.btnResetForm.Name = "btnResetForm";
            this.btnResetForm.Size = new System.Drawing.Size(122, 40);
            this.btnResetForm.TabIndex = 19;
            this.btnResetForm.Text = "Reset Form";
            this.btnResetForm.UseVisualStyleBackColor = true;
            this.btnResetForm.Click += new System.EventHandler(this.btnResetForm_Click);
            // 
            // labCrust
            // 
            this.labCrust.AutoSize = true;
            this.labCrust.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labCrust.Location = new System.Drawing.Point(707, 409);
            this.labCrust.Name = "labCrust";
            this.labCrust.Size = new System.Drawing.Size(86, 16);
            this.labCrust.TabIndex = 25;
            this.labCrust.Text = "CrustType : ";
            // 
            // lapCrustThin_Think
            // 
            this.lapCrustThin_Think.AutoSize = true;
            this.lapCrustThin_Think.Location = new System.Drawing.Point(800, 409);
            this.lapCrustThin_Think.Name = "lapCrustThin_Think";
            this.lapCrustThin_Think.Size = new System.Drawing.Size(0, 17);
            this.lapCrustThin_Think.TabIndex = 18;
            // 
            // lapWhereToEat
            // 
            this.lapWhereToEat.AutoSize = true;
            this.lapWhereToEat.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lapWhereToEat.Location = new System.Drawing.Point(818, 440);
            this.lapWhereToEat.Name = "lapWhereToEat";
            this.lapWhereToEat.Size = new System.Drawing.Size(0, 16);
            this.lapWhereToEat.TabIndex = 19;
            // 
            // labWhereToEat
            // 
            this.labWhereToEat.AutoSize = true;
            this.labWhereToEat.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labWhereToEat.Location = new System.Drawing.Point(705, 440);
            this.labWhereToEat.Name = "labWhereToEat";
            this.labWhereToEat.Size = new System.Drawing.Size(107, 16);
            this.labWhereToEat.TabIndex = 26;
            this.labWhereToEat.Text = "Where To Eat : ";
            // 
            // labPnice
            // 
            this.labPnice.AutoSize = true;
            this.labPnice.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labPnice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.labPnice.Location = new System.Drawing.Point(897, 602);
            this.labPnice.Name = "labPnice";
            this.labPnice.Size = new System.Drawing.Size(34, 36);
            this.labPnice.TabIndex = 28;
            this.labPnice.Text = "0";
            // 
            // labCharacter
            // 
            this.labCharacter.AutoSize = true;
            this.labCharacter.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labCharacter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.labCharacter.Location = new System.Drawing.Point(868, 602);
            this.labCharacter.Name = "labCharacter";
            this.labCharacter.Size = new System.Drawing.Size(34, 36);
            this.labCharacter.TabIndex = 29;
            this.labCharacter.Text = "$";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(975, 663);
            this.Controls.Add(this.labCharacter);
            this.Controls.Add(this.labPnice);
            this.Controls.Add(this.labWhereToEat);
            this.Controls.Add(this.lapWhereToEat);
            this.Controls.Add(this.lapCrustThin_Think);
            this.Controls.Add(this.labCrust);
            this.Controls.Add(this.btnResetForm);
            this.Controls.Add(this.btnOrderPizza);
            this.Controls.Add(this.labTotalPnice);
            this.Controls.Add(this.gpWhereToEat);
            this.Controls.Add(this.grCrustType);
            this.Controls.Add(this.gpOrder);
            this.Controls.Add(this.grpToppings);
            this.Controls.Add(this.gpSize);
            this.Controls.Add(this.labMakeYourPizza);
            this.Name = "Form1";
            this.Text = "Pizza Order";
            this.gpSize.ResumeLayout(false);
            this.gpSize.PerformLayout();
            this.grpToppings.ResumeLayout(false);
            this.grpToppings.PerformLayout();
            this.gpOrder.ResumeLayout(false);
            this.gpOrder.PerformLayout();
            this.gpToppings.ResumeLayout(false);
            this.gpToppings.PerformLayout();
            this.grCrustType.ResumeLayout(false);
            this.grCrustType.PerformLayout();
            this.gpWhereToEat.ResumeLayout(false);
            this.gpWhereToEat.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labMakeYourPizza;
        private System.Windows.Forms.GroupBox gpSize;
        private System.Windows.Forms.RadioButton rpSmall;
        private System.Windows.Forms.RadioButton rpMeduim;
        private System.Windows.Forms.RadioButton rpLarg;
        private System.Windows.Forms.GroupBox grpToppings;
        private System.Windows.Forms.CheckBox chkOnion;
        private System.Windows.Forms.CheckBox chkOlives;
        private System.Windows.Forms.CheckBox chkPeppers;
        private System.Windows.Forms.CheckBox chkMushrooms;
        private System.Windows.Forms.CheckBox chkTomatoes;
        private System.Windows.Forms.CheckBox chkExtraChess;
        private System.Windows.Forms.GroupBox gpOrder;
        private System.Windows.Forms.Label labSize;
        private System.Windows.Forms.GroupBox gpToppings;
        private System.Windows.Forms.Label labToppings;
        private System.Windows.Forms.Label lapSML;
        private System.Windows.Forms.Label labNoToppings;
        private System.Windows.Forms.Label lapToppingsOlives;
        private System.Windows.Forms.Label lapToppinsOnion;
        private System.Windows.Forms.Label lapToppingsTomatoes;
        private System.Windows.Forms.Label lapToppingsMushrooms;
        private System.Windows.Forms.Label lapToppingsExtraChess;
        private System.Windows.Forms.Label lapToppingsPeppers;
        private System.Windows.Forms.GroupBox grCrustType;
        private System.Windows.Forms.RadioButton rpThinkCrust;
        private System.Windows.Forms.RadioButton rpThinCrust;
        private System.Windows.Forms.GroupBox gpWhereToEat;
        private System.Windows.Forms.RadioButton rbTakeOut;
        private System.Windows.Forms.RadioButton rpEatIn;
        private System.Windows.Forms.Label labTotalPnice;
        private System.Windows.Forms.Button btnOrderPizza;
        private System.Windows.Forms.Button btnResetForm;
        private System.Windows.Forms.Label labCrust;
        private System.Windows.Forms.Label lapCrustThin_Think;
        private System.Windows.Forms.Label lapWhereToEat;
        private System.Windows.Forms.Label labWhereToEat;
        private System.Windows.Forms.Label labPnice;
        private System.Windows.Forms.Label labCharacter;
    }
}

