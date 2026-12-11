using DVLD.Applications.International_License;
using DVLD.Licenses;
using DVLD.People;
using DVLDBusinessLayer;
using ReaLTaiizor.Colors;
using ReaLTaiizor.Controls;
using ReaLTaiizor.Extension;
using ReaLTaiizor.Forms;
using ReaLTaiizor.Manager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Drivers
{
    public partial class frmManageDrivers : MaterialForm
    {

        private DataTable _dtAllDrivers;

        public frmManageDrivers()
        {
            InitializeComponent();
        }

        private void frmManageDrivers_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _dtAllDrivers = clsDriver.GetAllDrivers();
            dgvDrivers.DataSource = _dtAllDrivers;
            lblNumberOfRecords.Text = dgvDrivers.Rows.Count.ToString();
            if (dgvDrivers.Rows.Count > 0)
            {
                dgvDrivers.Columns[0].HeaderText = "Driver ID";
                dgvDrivers.Columns[0].Width = 120;

                dgvDrivers.Columns[1].HeaderText = "Person ID";
                dgvDrivers.Columns[1].Width = 120;

                dgvDrivers.Columns[2].HeaderText = "National No.";
                dgvDrivers.Columns[2].Width = 140;

                dgvDrivers.Columns[3].HeaderText = "Full Name";
                dgvDrivers.Columns[3].Width = 320;

                dgvDrivers.Columns[4].HeaderText = "Date";
                dgvDrivers.Columns[4].Width = 170;

                dgvDrivers.Columns[5].HeaderText = "Active Licenses";
                dgvDrivers.Columns[5].Width = 150;
            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            mtxtSearch.Visible = (cbFilterBy.Text != "None");


            if (cbFilterBy.Text == "None")
            {
                mtxtSearch.Enabled = false;
            }
            else
                mtxtSearch.Enabled = true;

            mtxtSearch.Text = "";
            mtxtSearch.Focus();
        }

        private void mtxtSearch_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {
                case "Driver ID":
                    FilterColumn = "DriverID";
                    break;

                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "National No.":
                    FilterColumn = "NationalNo";
                    break;


                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                default:
                    FilterColumn = "None";
                    break;

            }

            //Reset the filters in case nothing selected or filter value contains nothing.
            if (mtxtSearch.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllDrivers.DefaultView.RowFilter = "";
                lblNumberOfRecords.Text = dgvDrivers.Rows.Count.ToString();
                return;
            }


            if (FilterColumn != "FullName" && FilterColumn != "NationalNo")
                //in this case we deal with numbers not string.
                _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, mtxtSearch.Text.Trim());
            else
                _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, mtxtSearch.Text.Trim());

            lblNumberOfRecords.Text = _dtAllDrivers.Rows.Count.ToString();
        }

        private void mtxtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Driver ID" || cbFilterBy.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void _ShowPersonInfoForm()
        {
            if (dgvDrivers.Rows.Count == 0)
                return;

            int PersonID = (int)dgvDrivers.CurrentRow.Cells[1].Value;
            frmShowPersonInfo frm = new frmShowPersonInfo(PersonID);
            frm.ShowDialog();
            //refresh
            frmManageDrivers_Load(null, null);
        }

        private void _ShowPersonLicenseHistoryForm()
        {
            if (dgvDrivers.Rows.Count == 0)
                return;

            int PersonID = (int)dgvDrivers.CurrentRow.Cells[1].Value;
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
            //refresh
            frmManageDrivers_Load(null, null);
        }

        private void _ShowIssueInternationalLicenseForm()
        {
            if (dgvDrivers.Rows.Count == 0)
                return;

            int PersonID = (int)dgvDrivers.CurrentRow.Cells[1].Value;
            int LicenseID = clsLicense.GetActiveLicenseIDByPersonID(PersonID, 3);

            if (LicenseID == -1)
            {
                MaterialMessageBox.Show("Selected Driver should have License Class 3.", "Not Allowed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                return;
            }

            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication(LicenseID);
            frm.ShowDialog();
            //refresh
            frmManageDrivers_Load(null, null);
        }

        private void btnPersonLicenseHistory_Click(object sender, EventArgs e)
        {
            _ShowPersonLicenseHistoryForm();
        }

        private void btnPersonInfo_Click(object sender, EventArgs e)
        {
            _ShowPersonInfoForm();
        }

        private void btnIssueInternationalLicense_Click(object sender, EventArgs e)
        {
            _ShowIssueInternationalLicenseForm();
        }

        private void tsmiShowPersonInfo_Click(object sender, EventArgs e)
        {
            _ShowPersonInfoForm();
        }

        private void tsmiPersonLicenseHistory_Click(object sender, EventArgs e)
        {
            _ShowPersonLicenseHistoryForm();
        }

        private void tsmiIssueInternationalLicense_Click(object sender, EventArgs e)
        {
            _ShowIssueInternationalLicenseForm();
        }
    }
}
