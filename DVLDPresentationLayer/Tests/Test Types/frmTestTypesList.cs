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

namespace DVLD.Tests.Test_Types
{
    public partial class frmTestTypesList : MaterialForm
    {

        private DataTable _dtAllTestTypes;

        public frmTestTypesList()
        {
            InitializeComponent();
        }

        private void frmListTestTypes_Load(object sender, EventArgs e)
        {
            _dtAllTestTypes = clsTestType.GetAllTestTypes();
            dgvAllTestTypes.DataSource = _dtAllTestTypes;
            lblNumberOfRecords.Text = dgvAllTestTypes.Rows.Count.ToString();

            dgvAllTestTypes.Columns[0].HeaderText = "ID";
            dgvAllTestTypes.Columns[0].Width = 120;

            dgvAllTestTypes.Columns[1].HeaderText = "Title";
            dgvAllTestTypes.Columns[1].Width = 200;

            dgvAllTestTypes.Columns[2].HeaderText = "Description";
            dgvAllTestTypes.Columns[2].Width = 400;

            dgvAllTestTypes.Columns[3].HeaderText = "Fees";
            dgvAllTestTypes.Columns[3].Width = 100;
        }

        private void tsmiEdit_Click(object sender, EventArgs e)
        {
            frmEditTestType frm = new frmEditTestType((clsTestType.enTestType)dgvAllTestTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListTestTypes_Load(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
