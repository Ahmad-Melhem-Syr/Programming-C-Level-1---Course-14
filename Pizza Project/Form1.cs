using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void rpSmall_CheckedChanged(object sender, EventArgs e)
        {
            lapSML.Text = rpSmall.Text;
        }
        private void rpMeduim_CheckedChanged(object sender, EventArgs e)
        {
            lapSML.Text = rpMeduim.Text;
        }

        private void rpLarg_CheckedChanged(object sender, EventArgs e)
        {
            lapSML.Text = rpLarg.Text;
        }
        private void chkExtraChess_CheckedChanged(object sender, EventArgs e)
        {
            if (chkExtraChess.Checked)
            {
                lapToppingsExtraChess.Text = chkExtraChess.Text;

            }
            else
            {
                lapToppingsExtraChess.Text = "";
            }
        }
        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            labPnice.Text = Convert.ToString(TotalPini());

            if (chkMushrooms.Checked)
            {
                 lapToppingsMushrooms.Text = chkMushrooms.Text;

            }
            else
            {
                lapToppingsMushrooms.Text = "";
            }
        }
        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            labPnice.Text = Convert.ToString(TotalPini());

            if (chkTomatoes.Checked)
            {
                lapToppingsTomatoes.Text = chkTomatoes.Text;

            }
            else
            {
                lapToppingsTomatoes.Text = "";
            }
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            labPnice.Text = Convert.ToString(TotalPini());

            if (chkOnion.Checked)
            {
                lapToppinsOnion.Text = chkOnion.Text;

            }
            else
            {
                lapToppinsOnion.Text = "";
            }
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            labPnice.Text = Convert.ToString(TotalPini());

            if (chkOlives.Checked)
            {
                lapToppingsOlives.Text = chkOlives.Text;

            }
            else
            {
                lapToppingsOlives.Text = "";
            }
        }

        private void chkPeppers_CheckedChanged(object sender, EventArgs e)
        {
            labPnice.Text = "$ " +  Convert.ToString(TotalPini());

            if (chkPeppers.Checked)
            {
                lapToppingsPeppers.Text = chkPeppers.Text;

            }
            else
            {
                lapToppingsPeppers.Text = "";
            }
        }
        private void rpSmallClickPnice(object sender, MouseEventArgs e)
        {
            labPnice.Text = Convert.ToString(TotalPini());
        }

        private void rpMeduimClickPnice(object sender, MouseEventArgs e)
        {
            labPnice.Text = Convert.ToString(TotalPini());
        }

        private void rpLargClickPnice(object sender, MouseEventArgs e)
        {
            labPnice.Text = Convert.ToString(TotalPini());
        }

        private void chkExtraChessClick(object sender, MouseEventArgs e)
        {
            if (chkExtraChess.Checked)
            {
                labNoToppings.Text = "";
            }
            else
            {
                labNoToppings.Text = "No Toppings";
            }
        }
        private void chkExtraChess_CheckedChanged_1(object sender, EventArgs e)
        {
            labPnice.Text = Convert.ToString(TotalPini());

            if (chkExtraChess.Checked)
            {
                lapToppingsExtraChess.Text = chkExtraChess.Text;

            }
            else
            {
                lapToppingsExtraChess.Text = "";
            }
        }

        private void chkMushroomsClick(object sender, MouseEventArgs e)
        {
            if (chkMushrooms.Checked)
            {
                labNoToppings.Text = "";
            }
            else
            {
                labNoToppings.Text = "No Toppings";

            }
        }

        private void chkTomatoesClick(object sender, MouseEventArgs e)
        {
            if (chkTomatoes.Checked)
            {
                labNoToppings.Text = "";
            }
            else
            {
                labNoToppings.Text = "No Toppings";

            }
        }

        private void chkOnionClick(object sender, MouseEventArgs e)
        {
            if (chkOnion.Checked)
            {
                labNoToppings.Text = "";
            }
            else
            {
                labNoToppings.Text = "No Toppings";

            }
        }

        private void chkOlivesClick(object sender, MouseEventArgs e)
        {
            if (chkOlives.Checked)
            {
                labNoToppings.Text = "";
            }
            else
            {
                labNoToppings.Text = "No Toppings";

            }
        }

        private void chkPeppersClick(object sender, MouseEventArgs e)
        {
            if (chkPeppers.Checked)
            {
                labNoToppings.Text = "";
            }
            else
            {
                labNoToppings.Text = "No Toppings";

            }
        }

        private void lapThinCrustClick(object sender, MouseEventArgs e)
        {
            labPnice.Text = Convert.ToString(TotalPini());
            lapCrustThin_Think.Text = "Thin Crust";
        }

        private void lapThinkCrustClick(object sender, MouseEventArgs e)
        {
            labPnice.Text = Convert.ToString(TotalPini());
            lapCrustThin_Think.Text = "Think Crust";
        }

        private void lapEatInClick(object sender, MouseEventArgs e)
        {
            lapWhereToEat.Text = "Eat In";
        }

        private void lapTakeOutClick(object sender, MouseEventArgs e)
        {
            lapWhereToEat.Text = "Take Out";
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfuly","Success");

                rpSmall.Enabled       = false ;
                rpMeduim.Enabled      = false ;
                rpLarg.Enabled        = false ;

                chkExtraChess.Enabled = false ;
                chkMushrooms.Enabled  = false ;
                chkTomatoes.Enabled   = false ;
                chkOnion.Enabled      = false;
                chkOlives.Enabled     = false ;
                chkPeppers.Enabled    = false ;    

                rpThinCrust.Enabled   = false ;   
                rpThinkCrust.Enabled  = false ;  

                rpEatIn.Enabled       = false ;
                rbTakeOut.Enabled     = false ;

                btnOrderPizza.Enabled = false ;
            }
            ;
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            rpSmall.Enabled       = true;
            rpMeduim.Enabled      = true;
            rpLarg.Enabled        = true;

            chkExtraChess.Enabled = true;
            chkMushrooms.Enabled  = true;
            chkTomatoes.Enabled   = true;
            chkOnion.Enabled      = true;
            chkOlives.Enabled     = true;
            chkPeppers.Enabled    = true;

            rpThinCrust.Enabled   = true;
            rpThinkCrust.Enabled  = true;

            rpEatIn.Enabled       = true;
            rbTakeOut.Enabled     = true;

            btnOrderPizza.Enabled = true;
        }

        private short SMLPini()
        {

            short SMLPini = 0;

            if (rpSmall.Checked)
            {
                SMLPini += Convert.ToInt16(rpSmall.Tag);
            }

            if (rpMeduim.Checked)
            {
                SMLPini += Convert.ToInt16(rpMeduim.Tag);
            }

            if (rpLarg.Checked)
            {
                SMLPini += Convert.ToInt16(rpLarg.Tag);
            }

            return SMLPini;
        }

        private short ToppingsPini()
        {
            short ToppingsPini = 0;

            if (chkExtraChess.Checked)
            {
                ToppingsPini += Convert.ToInt16(chkExtraChess.Tag);
            }

            if (chkMushrooms.Checked)
            {
                ToppingsPini += Convert.ToInt16(chkMushrooms.Tag);
            }


            if (chkTomatoes.Checked)
            {
                ToppingsPini += Convert.ToInt16(chkTomatoes.Tag);
            }

            if (chkOnion.Checked)
            {
                ToppingsPini += Convert.ToInt16(chkOnion.Tag);
            }

            if (chkOlives.Checked)
            {
                ToppingsPini += Convert.ToInt16(chkOlives.Tag);
            }

            if (chkPeppers.Checked)
            {
                ToppingsPini += Convert.ToInt16(chkPeppers.Tag);
            }

            return ToppingsPini;
        }

        private short CrustTypePini()
        {
            short CrustTypePini = 0;

            if (rpThinCrust.Checked)
            {
                CrustTypePini += Convert.ToInt16(rpThinCrust.Tag);
            }

            if (rpThinkCrust.Checked)
            {
                CrustTypePini += Convert.ToInt16(rpThinkCrust.Tag);
            }

            return CrustTypePini;
        }
            
        private short TotalPini()
        {

            short TotalPini = 0;

            TotalPini += SMLPini();
            TotalPini += ToppingsPini();
            TotalPini += CrustTypePini();

            return TotalPini;
        }
    }


    }