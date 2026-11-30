using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReaLTaiizor.Colors;
using ReaLTaiizor.Controls;
using ReaLTaiizor.Extension;
using ReaLTaiizor.Forms;
using ReaLTaiizor.Manager;
using DVLDBusinessLayer;

namespace DVLD.Applications.Application_Types
{
    public partial class frmApplicationTypesList : MaterialForm
    {

        private DataTable _dtAllApplicationTypes;

        public frmApplicationTypesList()
        {
            InitializeComponent();
        }

        private void frmManageApplicationTypes_Load(object sender, EventArgs e)
        {
            _dtAllApplicationTypes = clsApplicationType.GetAllApplicationTypes();
            dgvAllApplicationTypes.DataSource = _dtAllApplicationTypes;
            lblNumberOfRecords.Text = dgvAllApplicationTypes.Rows.Count.ToString();

            dgvAllApplicationTypes.Columns[0].HeaderText = "ID";
            dgvAllApplicationTypes.Columns[0].Width = 110;
            dgvAllApplicationTypes.Columns[1].HeaderText = "Title";
            dgvAllApplicationTypes.Columns[1].Width = 400;
            dgvAllApplicationTypes.Columns[2].HeaderText = "Fees";
            dgvAllApplicationTypes.Columns[2].Width = 100;
        }

        private void tsmiEdit_Click(object sender, EventArgs e)
        {
            frmEditApplicationTypes frm = new frmEditApplicationTypes((int)dgvAllApplicationTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmManageApplicationTypes_Load(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
