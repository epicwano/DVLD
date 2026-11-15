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
    public partial class frmListApplicationTypes : Form
    {

        public static DataTable dtAllApplicationTypes;

        public frmListApplicationTypes()
        {
            InitializeComponent();
        }

        private void frmListApplicationTypes_Load(object sender, EventArgs e)
        {

            dtAllApplicationTypes = clsApplicationType.GetAllApplicationTypes();

            dgvListAllApplicationTypes.DataSource = dtAllApplicationTypes;
            lblTotalRecords.Text = dgvListAllApplicationTypes.Rows.Count.ToString();

            if (dgvListAllApplicationTypes.Rows.Count > 0)
            {
                dgvListAllApplicationTypes.Columns[0].HeaderText = "ID";
                dgvListAllApplicationTypes.Columns[0].Width = 130;

                dgvListAllApplicationTypes.Columns[1].HeaderText = "Title";
                dgvListAllApplicationTypes.Columns[1].Width = 290;

                dgvListAllApplicationTypes.Columns[2].HeaderText = "Fees";
                dgvListAllApplicationTypes.Columns[2].Width = 180;
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditapplicationType frm = new frmEditapplicationType((int)dgvListAllApplicationTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListApplicationTypes_Load(null, null);
        }
    }
}
