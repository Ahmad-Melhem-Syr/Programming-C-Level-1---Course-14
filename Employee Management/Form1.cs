using System;
using System.Drawing;
using System.Windows.Forms;

namespace Employee_Management
{
    public partial class frmEmployeeManagement : Form
    {
        private static int CurrentID = 0;

        public frmEmployeeManagement()
        {
            InitializeComponent();
        }
        private bool Validation()
        {
            if (dateTimePicker1.Value.Date == DateTime.Now.Date) { MessageBox.Show("Please select a valid birthdate.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }

            if (string.IsNullOrEmpty(mskfullname.Text))          { MessageBox.Show("Error , Please Enter Full Name !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }

            if (string.IsNullOrEmpty(mskphone.Text))             { MessageBox.Show("Error , Please Enter Phone !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }
  
            if (string.IsNullOrEmpty(mskemail.Text))             { MessageBox.Show("Error , Please Enter Email !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }

            if (!rbmale.Checked && !rbfemale.Checked)            { MessageBox.Show("Error , Please Enter Gender !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }
          
            if (timefrom.Value >= timeto.Value)                  { MessageBox.Show("End Time Cannot be Earlier Than or Equal to Start Time.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }
          
            return true;
        }
        private void Clear()
        {
            mskfullname           .Clear();
            mskphone              .Clear();
            mskemail              .Clear();
            timefrom.Value        = DateTime.Today;
            timeto.Value          = DateTime.Today;
            rbmale.Checked        = false;
            rbfemale.Checked      = false;
            dateTimePicker1.Value = dateTimePicker1.MaxDate;

            mskfullname.Focus();
        }
        private void ClearIDCard()
        {
            lblid.Text     = "";
            lblname.Text   = "";
            lblphone.Text  = "";
            lblemail.Text  = "";
            lblage.Text    = "";
            lblgender.Text = "";
            lblshift.Text  = "";
            pbimage.Image  = null;
        }
        public static string GenerateNewID()
        {
            CurrentID++; return $"{CurrentID:D4}";
        }
        private int CalculateAge()
        {
            DateTime BirthDate                 = dateTimePicker1.Value; 
            DateTime CurrentDate               = DateTime.Now;
            int Age                            = CurrentDate.Year - BirthDate.Year;
            if (BirthDate.Date > CurrentDate.AddYears(-Age)) { Age--; } return Age;
        }
        private void AddColumns()
        {
            listView1.View     = View.Tile;
            listView1.TileSize = new Size(400, 90);

            listView1.Columns.Add("ID", 100);
            listView1.Columns.Add("Full Name", 150);
            listView1.Columns.Add("Phone", 100);
            listView1.Columns.Add("Email", 200);
            listView1.Columns.Add("Gender", 80);
            listView1.Columns.Add("Age", 50);
            listView1.Columns.Add("Shift", 100);
        }
        void SelectedIndexChanged()
        {
            if (listView1.SelectedItems.Count == 0) return;

            ListViewItem Item = listView1.SelectedItems[0];
            string ID         = Item.Text;
            string Gender     = Item.SubItems[1].Text;
            string FullName   = Item.SubItems[2].Text;
            string Phone      = Item.SubItems[3].Text;
            string Email      = Item.SubItems[4].Text;
            string Age        = Item.SubItems[5].Text;
            string Shift      = Item.SubItems[6].Text;

            lblid.Text     = ID;
            lblname.Text   = FullName;
            lblphone.Text  = Phone;
            lblemail.Text  = Email;
            lblgender.Text = Gender;
            lblshift.Text  = Shift;
            lblage.Text    = Age;

            pbimage.Image    = listView1.LargeImageList.Images[Item.ImageIndex];
            pbimage.SizeMode = PictureBoxSizeMode.Zoom;
            pbimage.Image    = listView1.LargeImageList.Images[Item.ImageIndex];
        }
        void Add()
        {
            if (!Validation()) { return; }
          
            ListViewItem Item = new ListViewItem(GenerateNewID());

            if (rbmale.Checked)
            {
                Item.ImageIndex = 0;
                Item.SubItems.Add("Male");
            }
            else
            {
                Item.ImageIndex = 1;
                Item.SubItems.Add("Female");
            }

            Item.SubItems.Add(mskfullname.Text.Trim());
            Item.SubItems.Add(mskphone.Text.Trim());
            Item.SubItems.Add(mskemail.Text.Trim());
            Item.SubItems.Add(CalculateAge().ToString());
            Item.SubItems.Add(timefrom.Value.ToString("hh:mm") + " - " + timeto.Value.ToString("hh:mm"));
            Item.SubItems.Add(dateTimePicker1.Value.ToString("yyyy-MM-dd")); 

            listView1.Items.Add(Item);

            Clear();
        }
        private void Delete()
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem SelectedItem = listView1.SelectedItems[0];
                listView1.Items.Remove(SelectedItem);
                ClearIDCard();
                MessageBox.Show("Employee Has Been Successfully Deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please Select an Employee First to Delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AddRandomEmployees()
        {
            Random rand = new Random();

            for (int i = 0; i < 10; i++)
            {
                string EmployeeID  = GenerateNewID();
                string Name        = "Person" + (i + 1);
                string Phone       = "010123456" + (i + 1);
                string Email       = "person" + (i + 1) + "@gmail.com";
                int Age            = 25 + i;
                string Shift       = timefrom.Value.ToString("08:00") + " - " + timeto.Value.ToString("02:00");
                DateTime BirthDate = DateTime.Now.AddYears(-Age);  
                string Date        = BirthDate.ToString("yyyy-MM-dd");

                string Gender      = (i % 2 == 0) ? "Male" : "Female";

                ListViewItem item = new ListViewItem(EmployeeID);

                item.ImageIndex = (Gender == "Male") ? 0 : 1;
                item.SubItems.Add(Gender);
                item.SubItems.Add(Name);
                item.SubItems.Add(Phone);
                item.SubItems.Add(Email);
                item.SubItems.Add(Age.ToString());
                item.SubItems.Add(Shift);
                item.SubItems.Add(Date);
              

                listView1.Items.Add(item);
            }

            MessageBox.Show("10 Random Employees Have Been Added Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Edit()
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem SelectedItem = listView1.SelectedItems[0];
                frmEditForm EditForm      = new frmEditForm(SelectedItem);
                EditForm.ShowDialog(); 
            }
            else
            {
                MessageBox.Show("Please Select an Employee to Edit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void EmployeeInformation()
        {
            if (listView1.SelectedItems.Count == 0) return;

          
            ListViewItem Item = listView1.SelectedItems[0];

            string ID        = Item.Text;
            string FullName  = Item.SubItems[2].Text;
            string Phone     = Item.SubItems[3].Text;
            string Email     = Item.SubItems[4].Text;
            string Age       = Item.SubItems[5].Text;
            string Shift     = Item.SubItems[6].Text;
            string Gender    = Item.SubItems[1].Text;
            int ImageIndex   = Item.ImageIndex; 

           
            frmEmployeeInformation DisplayForm = new frmEmployeeInformation(ID, FullName, Phone, Email, Age, Shift, Gender, ImageIndex, listView1.LargeImageList);

            DisplayForm.ShowDialog();
        }
        private void frmEmployeeManagement_Load(object sender, EventArgs e)
        {
            AddColumns();
        }
        private void btnadd_Click(object sender, EventArgs e)
        {
            Add();
        }
        private void btnremove_Click(object sender, EventArgs e)
        {
            Delete();
        }
        private void btnrandom_Click(object sender, EventArgs e)
        {
            AddRandomEmployees();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Edit();
        }
        private void listView1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            SelectedIndexChanged();
        }
        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            EmployeeInformation();
        }
        private void rbsmall_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.SmallIcon;
        }
        private void rbLargIcon_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.LargeIcon;
        }
        private void rbDetalis_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Details;
        }
        private void rbList_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.List;
        }
        private void rbTitle_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Tile;
        }
    }
}

