using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Employee_Management
{
    public partial class frmEmployeeInformation : Form
    {
        private string _ID, _FullName, _Phone, _Email, _Age, _Shift, _Gender; int _ImageIndex; private ImageList _imageList;


        public frmEmployeeInformation(string ID, string FullName, string Phone, string Email, string Age, string Shift, string Gender, int ImageIndex, ImageList ImageList)
        {
            InitializeComponent();

            _ID        = ID;
            _FullName  = FullName;
            _Phone     = Phone;
            _Email     = Email;
            _Age       = Age;
            _Shift     = Shift;
            _Gender    = Gender;
          _ImageIndex  = ImageIndex;
            _imageList = ImageList; 
            

            lblid.Text       = _ID;
            lblfullname.Text = _FullName;
            lblphone.Text    = _Phone;
            lblemail.Text    = _Email;
            lblage.Text      = _Age;
            lblshift.Text    = _Shift;
            lblgender.Text   = _Gender;


            pbImage.Image    = _imageList.Images[_ImageIndex]; 
            pbImage.SizeMode = PictureBoxSizeMode.Zoom;
        }
    }
}
