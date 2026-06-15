using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Project___
{
    public partial class frmPizza : Form
    {
        public frmPizza()
        {
            InitializeComponent();
        }

        void Reset()
        {
            rbMeduim.Checked    = true;
            chkTomatous.Checked = true;
            rbThinCrust.Checked = true;
            rbEatIn.Checked     = true;
            numquantity.Value    = 1;

           
            gbSize.Enabled        = true;
            gbToppings.Enabled    = true;
            gbCrustType.Enabled   = true;
            gbWhereToEat.Enabled  = true;
            btnOrdrePizza.Enabled = true;
            numquantity.Enabled   = true;

            chkExtraChess.Checked = false;
            chkMushrooms.Checked  = false;
            chkOnion.Checked      = false;
            chkOlives.Checked     = false;
            chkPeppers.Checked    = false;
        }
        void DesabieldOrder()
        {
            gbSize.Enabled        = false;
            gbToppings.Enabled    = false;
            gbCrustType.Enabled   = false;
            gbWhereToEat.Enabled  = false;
            btnOrdrePizza.Enabled = false;
            numquantity.Enabled   = false;
        }
        byte UpdateSizePrice()
        {
          if (rbSmall.Checked)
            {
                return Convert.ToByte(rbSmall.Tag);
            }
            else if (rbMeduim.Checked)
            {
                return Convert.ToByte(rbMeduim.Tag);
            }
            else if (rbLarg.Checked)
            {
                return Convert.ToByte(rbLarg.Tag);
            }

            return 0;
        }
        byte UpdateToppingsPrice()
        {
            byte ToppingsPrice = 0;

            if (chkExtraChess.Checked) { ToppingsPrice += Convert.ToByte(chkExtraChess.Tag); }
            if (chkMushrooms.Checked)  { ToppingsPrice += Convert.ToByte(chkMushrooms.Tag);  }
            if (chkTomatous.Checked)   { ToppingsPrice += Convert.ToByte(chkTomatous.Tag);   }
            if (chkOnion.Checked)      { ToppingsPrice += Convert.ToByte(chkOnion.Tag);      }
            if (chkOlives.Checked)     { ToppingsPrice += Convert.ToByte(chkOlives.Tag);     }
            if (chkPeppers.Checked)    { ToppingsPrice += Convert.ToByte(chkPeppers.Tag);    }

            return ToppingsPrice;

        }
        byte UpdateCrustTypePrice()
        {
            if (rbThinCrust.Checked)  { return Convert.ToByte(rbThinCrust.Tag); } else { return Convert.ToByte(rbThickCrust.Tag); }
        }
        void UpdateQuantityPrice()
        {
           
            int Quantity = (int)numquantity.Value;

            if (Quantity > 0 && Quantity <= 100) 
            {
             
                int QuantityTotal = Convert.ToInt32(UpdatePrice()) * Quantity;

              
                lblquantity.Text = "$" + QuantityTotal.ToString();
            }
            else
            {
                MessageBox.Show("Please enter a valid quantity (1-100).","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }



        byte UpdatePrice()
        {
            return (byte) (UpdateSizePrice() + UpdateCrustTypePrice() + UpdateToppingsPrice());

        }
        void UpdateTotalPrice()
        {
            lblPrice.Text    = "$" + UpdatePrice().ToString();
            lblquantity.Text = "$" + UpdatePrice().ToString(); 
        }
        void UpdateTextSizeOrder()
        {
            UpdateTotalPrice();

            if (rbSmall.Checked)
            {
                lblOrderSize.Text = "Small";
            }
            else if (rbMeduim.Checked)
            {
                lblOrderSize.Text = "Meduim";
            }
            else if (rbLarg.Checked)
            {
                lblOrderSize.Text = "Larg";
            }
        }
        void UpdateTextToppingsOrder()
        {
            UpdateTotalPrice();

            StringBuilder ToppingsOrder = new StringBuilder(); // استخدام StringBuilder لتحسين الأداء
            byte Ingredients = 0;  // عداد للمكونات

            // إضافة المكونات
            if (chkExtraChess.Checked) { ToppingsOrder.Append("Extra Cheese, "); Ingredients++; }
            if (chkMushrooms.Checked)  { if (Ingredients > 0) ToppingsOrder.Append(", "); ToppingsOrder.Append("Mushrooms"); Ingredients++; }
            if (chkTomatous.Checked)   { if (Ingredients > 0) ToppingsOrder.Append(", "); ToppingsOrder.Append("Tomatoes"); Ingredients++; }

            // إضافة فاصل السطر بعد أول 3 مكونات
            if (Ingredients >= 3) { ToppingsOrder.Append("\n"); }

            // إضافة المكونات المتبقية
            if (chkOnion.Checked)   { if (Ingredients > 0) ToppingsOrder.Append(", "); ToppingsOrder.Append("Onion"); Ingredients++; }
            if (chkOlives.Checked)  { if (Ingredients > 0) ToppingsOrder.Append(", "); ToppingsOrder.Append("Olives"); Ingredients++; }
            if (chkPeppers.Checked) { if (Ingredients > 0) ToppingsOrder.Append(", "); ToppingsOrder.Append("Peppers"); Ingredients++; }

            // إزالة الفاصلة الأخيرة إذا كانت موجودة
            if (ToppingsOrder.Length > 0)
            {
                ToppingsOrder.Remove(ToppingsOrder.Length - 2, 2); // إزالة الفاصلة في النهاية
            }

            lblOrderToppings.Text = ToppingsOrder.ToString();
        }


        void UpdateCrustTypeOrder()
        {
            UpdateTotalPrice();

            if (rbThinCrust.Checked) { lblOrderCrustType.Text = "Thin Crust"; } else { lblOrderCrustType.Text = "Thick Crust"; }
        }
        void UpdateWhereToEat()
        {
            if (rbEatIn.Checked) { lblOrderWhereToEat.Text = "Eat In "; } else { lblOrderWhereToEat.Text = "Take Out"; }
        }
        
        private void frmPizza_Load(object sender, EventArgs e)
        {
            Reset();
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTextSizeOrder();
        }

        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTextSizeOrder();
        }

        private void rbLarg_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTextSizeOrder();
        }

        private void chkExtraChess_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTextToppingsOrder();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTextToppingsOrder();
        }

        private void chkTomatous_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTextToppingsOrder();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTextToppingsOrder();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTextToppingsOrder();
        }

        private void chkPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTextToppingsOrder();
        }

        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustTypeOrder();
        }

        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustTypeOrder();
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void btnOrdrePizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.OK) 
            {
                
                MessageBox.Show("Order Placed Successfuly", "Success",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            }

            DesabieldOrder();
        }

        private void mskQuantity_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            UpdateQuantityPrice();
        }

        private void numquantity_ValueChanged(object sender, EventArgs e)
        {
            UpdateQuantityPrice();
        }
    }
}
