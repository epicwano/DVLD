using BusinessLayer;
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
    public partial class frmListLocalDrivingLicesnseApplications : Form
    {

        public frmListLocalDrivingLicesnseApplications()
        {
            InitializeComponent();
        }

        private static DataTable _dtAllLocalDrivingLicensesApplications = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplication();

        private DataTable _dtLocalDrivingLicensesApplications = _dtAllLocalDrivingLicensesApplications.DefaultView.ToTable(false, "LocalDrivingLicenseApplicationID",
            "ClassName", "NationalNo", "FullName", "ApplicationDate", "PassedTestCount", "Status");

        private void frmListLocalDrivingLicesnseApplications_Load(object sender, EventArgs e)
        {
            _dtAllLocalDrivingLicensesApplications = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplication();
            _dtLocalDrivingLicensesApplications = _dtAllLocalDrivingLicensesApplications.DefaultView.ToTable(false, "LocalDrivingLicenseApplicationID",
            "ClassName", "NationalNo", "FullName", "ApplicationDate", "PassedTestCount", "Status");


            dgvListLDLApplication.DataSource = _dtLocalDrivingLicensesApplications;
            lblTotalRecords.Text = dgvListLDLApplication.RowCount.ToString();
            cbFilterBy.SelectedIndex = 0;

            if (dgvListLDLApplication.Rows.Count > 0)
            {
                dgvListLDLApplication.Columns[0].HeaderText = "L.D.L AppID";
                dgvListLDLApplication.Columns[0].Width = 130;

                dgvListLDLApplication.Columns[1].HeaderText = "Driving Class";
                dgvListLDLApplication.Columns[1].Width = 230;

                dgvListLDLApplication.Columns[2].HeaderText = "National No";
                dgvListLDLApplication.Columns[2].Width = 130;

                dgvListLDLApplication.Columns[3].HeaderText = "Full Name";
                dgvListLDLApplication.Columns[3].Width = 230;

                dgvListLDLApplication.Columns[4].HeaderText = "Application Date";
                dgvListLDLApplication.Columns[4].Width = 180;

                dgvListLDLApplication.Columns[5].HeaderText = "Passed Tests";
                dgvListLDLApplication.Columns[5].Width = 130;

                dgvListLDLApplication.Columns[6].HeaderText = "Status";
                dgvListLDLApplication.Columns[6].Width = 130;
            }


        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = cbFilterBy.SelectedIndex != 0;
            
            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

            string FilterColumn = "";

            switch (cbFilterBy.SelectedItem)
            {
                case "L.D.LAppID":
                    FilterColumn = "LocalDrivingLicenseApplicationID";
                    break;
                case "National No":
                    FilterColumn = "NationalNo";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "Status":
                    FilterColumn = "Status";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtLocalDrivingLicensesApplications.DefaultView.RowFilter = "";
                lblTotalRecords.Text = dgvListLDLApplication.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "LocalDrivingLicenseApplicationID")
                _dtLocalDrivingLicensesApplications.DefaultView.RowFilter = $"{FilterColumn} = {txtFilterValue.Text.Trim()}";
            else
                _dtLocalDrivingLicensesApplications.DefaultView.RowFilter = $"{FilterColumn} like '{txtFilterValue.Text.Trim()}%'";

            lblTotalRecords.Text = dgvListLDLApplication.Rows.Count.ToString();


        }

        private void btnAddNewLDLApp_Click(object sender, EventArgs e)
        {
            frmAddOrUpdateLDLApp frm = new frmAddOrUpdateLDLApp();
            frm.ShowDialog();
            frmListLocalDrivingLicesnseApplications_Load(null,null);
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "L.D.LAppID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
