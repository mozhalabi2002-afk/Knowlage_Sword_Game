using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BussinessLayerGame;
using System.IO;
using Knowlage_Sword_Game.Properties;
using Microsoft.Win32;
using DVLD.Classes;

namespace Knowlage_Sword_Game
{
    public partial class AddPerson: UserControl
    {

        public delegate void FinshFromFillPersonDelegate();
        public FinshFromFillPersonDelegate FinshFromFillPerson;

        public ClsPerson Person=new ClsPerson();
        enum eMode { eAddNew = 1, eUpdate = 2 }
        eMode _Mode=eMode.eAddNew;

        public AddPerson()
        {
            InitializeComponent();
        }

        public void LoadInfo(int personID)
        {
            _Mode = eMode.eUpdate;

            Person = ClsPerson.FindPerson(personID);

            if (Person == null)
            {
                MessageBox.Show("No Person with ID = " + personID, "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return; 

            }
           
            panel1.Enabled = false;
            LabPersonID.Text = personID.ToString();
            TBFirstName.Text = Person.FirstName;
            TBLastName.Text = Person.LastName;
            TBEmail.Text=Person.Email;
            TBPhone.Text = Person.Phone;
            CBCountryName.Text = ClsCountry.GetCountryByID(Person.CountryID).CountryName;

            if (Person.Gendor == "Male")
            {
                RBMale.Checked = true;
                PbPersonImage.Image = Resources.Male_512;
            }
            else
            {
                RBFemale.Checked = true;
                PbPersonImage.Image = Resources.Female_512;
            }
            if (Person.ImagePath != "")
            {
                PbPersonImage.ImageLocation = Person.ImagePath;
            }

            LinkRemoveIm.Visible = Person.ImagePath != "";
       
        }
       
        public bool HandleImage()
        {

            if (Person.ImagePath != PbPersonImage.ImageLocation)
            {
                if (Person.ImagePath != ""&&Person.ImagePath!=null)
                {
                    try
                    {
                        File.Delete(Person.ImagePath);
                    }catch(IOException) { }
                }


                if (PbPersonImage.ImageLocation != ""&&PbPersonImage.ImageLocation!=null)
                {
                    string SourceImageFile = PbPersonImage.ImageLocation.ToString();

                    if(ClsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {

                        PbPersonImage.ImageLocation = SourceImageFile;

                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

            }
            return true;
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                return;
            }

            if (!HandleImage())
            {
                return;
            }


            Person.FirstName = TBFirstName.Text;
            Person.LastName = TBLastName.Text;
            Person.Email = TBEmail.Text;
            Person.Phone = TBPhone.Text;
            Person.CountryID = ClsCountry.GetCountryByName(CBCountryName.Text).CountryID;

            if (RBMale.Checked)
                Person.Gendor = "Male";
            else
                Person.Gendor = "Female";

            Person.ImagePath = PbPersonImage.ImageLocation;

            if (FinshFromFillPerson != null)
            {
                FinshFromFillPerson.Invoke();

            }

        }

        public void FillPersonID(int PersonID)
        {
            LabPersonID.Text = PersonID.ToString();
        }

        private void RBFemale_Click(object sender, EventArgs e)
        {
            if (PbPersonImage.ImageLocation != "")
                PbPersonImage.Image = Resources.Female_512;
        }

        private void RBMale_Click(object sender, EventArgs e)
        {
            if (PbPersonImage.ImageLocation != "")
                PbPersonImage.Image = Resources.Male_512;
        }

        private void FillAllCountry()
        {

            DataTable table = ClsCountry.GetAllCountries();
            
            foreach(DataRow row in table.Rows)
            {
                CBCountryName.Items.Add(row["CountryName"]);
            }

        }

        private void AddPerson_Load(object sender, EventArgs e)
        {
            
            LabPersonID.Text = "???";
            TBFirstName.Clear();
            TBLastName.Clear();
            TBEmail.Clear();
            TBPhone.Clear();
            RBMale.Checked = true;
            PbPersonImage.Image= Resources.Male_512;
            CBCountryName.SelectedIndex = CBCountryName.FindString("Jordan");
            _Mode = eMode.eAddNew;
        }

        private void LinkImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;
                PbPersonImage.Load(selectedFilePath);
                LinkRemoveIm.Visible = true;

            }
        }

        private void LinkRemoveIm_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PbPersonImage.ImageLocation = null;



            if (RBMale.Checked)
                PbPersonImage.Image = Resources.Male_512;
            else
                PbPersonImage.Image = Resources.Female_512;

            LinkRemoveIm.Visible = false;
        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox Temp = (TextBox)sender;

            if (string.IsNullOrEmpty(Temp.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This field is required!");

            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(Temp, null);

            }
        }

        private void TBEmail_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(TBEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TBEmail, "This field is required!");

            }
            else if (!clsValidatoin.ValidateEmail(TBEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TBEmail, "Invalid Email Address Format!");
            }
            else
            {
                errorProvider1.SetError(TBEmail, null);
            }
            

        }

        private void CBCountryName_Enter(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(TBFirstName.Text))
            {
                FillAllCountry();
            }
        }
    }
}
