using BusinessLayer;
using PresentationLayer.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Applications.LocalDrivingLicense
{
    public partial class frmAddOrUpdateLDLApp : Form
    {
        private enum _enMode { AddNew = 1, Update = 2 };
        private _enMode _Mode;

        private clsLocalDrivingLicenseApplication _LDLApp;


        public frmAddOrUpdateLDLApp()
        {
            InitializeComponent();

            _Mode = _enMode.AddNew;
        }

        private void _FillLicensesClassesComboBox()
        {
            DataTable dtLicensesClasses = clsLicenseClass.GetAllLicensesClasses();

            foreach (DataRow Row in dtLicensesClasses.Rows)
            {
                cbLicensesClasses.Items.Add(Row["ClassName"]);
            }

        }

        private void _ResetDefualtValues()
        {
            if (_Mode == _enMode.AddNew)
                _LDLApp = new clsLocalDrivingLicenseApplication();

            lblApplicationDate.Text = _LDLApp.ApplicationDate.ToShortDateString().ToString();
            lblApplicationFees.Text = _LDLApp.ApplicationType.ApplicationFees.ToString();
            lblCreatedByUserID.Text = clsGlobal.CurrentUser.UserName;
        }

        private void frmAddOrUpdateLDLApp_Load(object sender, EventArgs e)
        {
            _FillLicensesClassesComboBox();

            if (_Mode == _enMode.AddNew)
            {
                _ResetDefualtValues();
            }

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (ctrlPersonCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show("Please select a person first.");
                return;
            }

            tabControl1.SelectedTab = tpApplicationInfo;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ctrlPersonCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show("Please select a person first.");
                return;
            }

            _LDLApp.ApplicationDate = DateTime.Now;
            _LDLApp.LicenseClassID = clsLicenseClass.Find(cbLicensesClasses.Text).LicenseClassID;
            _LDLApp.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            _LDLApp.ApplicantPersonID = ctrlPersonCardWithFilter1.PersonID;
            _LDLApp.LastStatusDate = DateTime.Now;
            _LDLApp.PaidFees = Convert.ToSingle(lblApplicationFees.Text);

            int PerviousLDLApp = clsLocalDrivingLicenseApplication.CheckIfThereIsPreviousApplicationNotCompletedOrCancelled(_LDLApp.ApplicantPersonID,_LDLApp.LicenseClassID);

            if (PerviousLDLApp != -1)
            {
                MessageBox.Show($"Choose Another License Class, The Selected Person Already Have An Active Application For The Selected Class With ID = {PerviousLDLApp}"
                    ,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }


            if (_LDLApp.Save() && _LDLApp.AddNewLocalDrivingLicenseApplication())
            {
                MessageBox.Show("Data Saved Succsfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblLDLAppID.Text = _LDLApp.LocalDrivingLicenseApplicationID.ToString();
            }
            else
                MessageBox.Show("Error Occourd while saving data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }
    }
}
