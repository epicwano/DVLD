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

namespace PresentationLayer.ApplicationTypes
{
    public partial class frmEditapplicationType : Form
    {

        private int _ApplicationTypeID;

        private clsApplicationType _ApplicationType;

        public frmEditapplicationType(int ApplicationTypeID)
        {
            InitializeComponent();

            _ApplicationTypeID = ApplicationTypeID;

        }

        private void frmEditapplicationType_Load(object sender, EventArgs e)
        {
            _ApplicationType = clsApplicationType.Find(_ApplicationTypeID);

            if (_ApplicationType != null)
            {
                lblID.Text = _ApplicationType.ApplicationTypeID.ToString();

                txtTitle.Text = _ApplicationType.ApplicationTypeTitle;
                txtFees.Text = _ApplicationType.ApplicationFees.ToString();
            }

        }

        private void txtFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text) || string.IsNullOrEmpty(txtFees.Text))
            {
                MessageBox.Show("There are Empty Required Filed","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            _ApplicationType.ApplicationTypeTitle = txtTitle.Text;
            _ApplicationType.ApplicationFees = Decimal.Parse(txtFees.Text);


            if (_ApplicationType.Update())
                MessageBox.Show("Data Updated Succssefully.", "Confirmtion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Error Occured While Updating Data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
