using System;
using System.Globalization;
using System.Windows.Forms;

namespace Employee_Management
{
    public partial class frmEditForm : Form
    {
        private ListViewItem SelectedItem;

        public frmEditForm(ListViewItem item)
        {
            InitializeComponent();
            CheckDate_Time(item);
        }
        void CheckDate_Time(ListViewItem Item)
        {
            SelectedItem = Item;

            mskname.Text  = Item.SubItems[2].Text;  
            mskphone.Text = Item.SubItems[3].Text; 
            mskemail.Text = Item.SubItems[4].Text;  


            DateTime BirthDate, ShiftFrom, ShiftTo;


            if (DateTime.TryParseExact(Item.SubItems[7].Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out BirthDate))
            {
                dateTimebirthday.Value = BirthDate;
            }
            else
            {
                MessageBox.Show("Invalid Birth Date Format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (DateTime.TryParseExact(Item.SubItems[6].Text.Split(' ')[0], "hh:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out ShiftFrom))
            {
                datetimefrom.Value = ShiftFrom;
            }
            else
            {
                MessageBox.Show("Invalid Shift 'From' Time Format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (DateTime.TryParseExact(Item.SubItems[6].Text.Split(' ')[2], "hh:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out ShiftTo))
            {
                datetimeto.Value = ShiftTo;
            }
            else
            {
                MessageBox.Show("Invalid Shift 'To' Time Format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private int CalculateAge()
        {
            DateTime BirthDate   = dateTimebirthday.Value;

            DateTime CurrentDate = DateTime.Now;

            int Age = CurrentDate.Year - BirthDate.Year;

            if (BirthDate.Date > CurrentDate.AddYears(-Age)) { Age--; }
            return Age;

        }
        private bool Validation()
        {
            if (dateTimebirthday.Value.Date == DateTime.Now.Date) { MessageBox.Show("Please select a valid birthdate.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }

            if (string.IsNullOrEmpty(mskname.Text)) { MessageBox.Show("Error , Please Enter Full Name !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }

            if (string.IsNullOrEmpty(mskphone.Text)) { MessageBox.Show("Error , Please Enter Phone !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }

            if (string.IsNullOrEmpty(mskemail.Text)) { MessageBox.Show("Error , Please Enter Email !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }

            if (datetimefrom.Value >= datetimeto.Value) { MessageBox.Show("End Time Cannot be Earlier Than or Equal to Start Time.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }

            return true;
        }
        void Edit()
        {
          if (!Validation()) { return; }

            SelectedItem.SubItems[2].Text = mskname.Text;
            SelectedItem.SubItems[3].Text = mskphone.Text;
            SelectedItem.SubItems[4].Text = mskemail.Text;
            SelectedItem.SubItems[5].Text = CalculateAge().ToString();
            SelectedItem.SubItems[6].Text = datetimefrom.Value.ToString("hh:mm") + " - " + datetimeto.Value.ToString("hh:mm");
            SelectedItem.SubItems[7].Text = dateTimebirthday.Value.ToString("yyyy-MM-dd");

            MessageBox.Show("Employee Data Updated Successfully !", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }
        private void btnedit_Click(object sender, EventArgs e)
        {
            Edit();
        }
    }
}
