using DVLD.Licenses;
using DVLD.Licenses.Local_Licenses;
using DVLD.Tests;
using DVLDBusinessLayer;
using Microsoft.VisualBasic.ApplicationServices;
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

namespace DVLD.Applications.Local_Driving_License
{
    public partial class frmLocalDrivingLicesnseApplicationsList : MaterialForm
    {
        private DataTable _dtAllLocalDrivingLicenseApplications;

        public frmLocalDrivingLicesnseApplicationsList()
        {
            InitializeComponent();
        }

        private void frmLocalDrivingLicesnseApplicationsList_Load(object sender, EventArgs e)
        {
            _dtAllLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();
            dgvLDLApplications.DataSource = _dtAllLocalDrivingLicenseApplications;

            lblNumberOfRecords.Text = dgvLDLApplications.Rows.Count.ToString();
            if (dgvLDLApplications.Rows.Count > 0)
            {

                dgvLDLApplications.Columns[0].HeaderText = "L.D.L.AppID";
                dgvLDLApplications.Columns[0].Width = 120;

                dgvLDLApplications.Columns[1].HeaderText = "Driving Class";
                dgvLDLApplications.Columns[1].Width = 300;

                dgvLDLApplications.Columns[2].HeaderText = "National No.";
                dgvLDLApplications.Columns[2].Width = 150;

                dgvLDLApplications.Columns[3].HeaderText = "Full Name";
                dgvLDLApplications.Columns[3].Width = 350;

                dgvLDLApplications.Columns[4].HeaderText = "Application Date";
                dgvLDLApplications.Columns[4].Width = 170;

                dgvLDLApplications.Columns[5].HeaderText = "Passed Tests";
                dgvLDLApplications.Columns[5].Width = 150;
            }

            cbFilterBy.SelectedIndex = 0;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            mtxtSearch.Visible = (cbFilterBy.Text != "None");

            if (mtxtSearch.Visible)
            {
                mtxtSearch.Text = "";
                mtxtSearch.Focus();
            }

            _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
            lblNumberOfRecords.Text = dgvLDLApplications.Rows.Count.ToString();
        }

        private void mtxtSearch_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilterBy.Text)
            {
                case "L.D.L.AppID":
                    FilterColumn = "LocalDrivingLicenseApplicationID";
                    break;
                case "National No.":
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

            if (mtxtSearch.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
                lblNumberOfRecords.Text = dgvLDLApplications.Rows.Count.ToString();
                return;
            }


            if (FilterColumn == "LocalDrivingLicenseApplicationID")
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, mtxtSearch.Text.Trim());
            else
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, mtxtSearch.Text.Trim());

            lblNumberOfRecords.Text = dgvLDLApplications.Rows.Count.ToString();
        }

        private void mtxtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "L.D.L.AppID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void _ShowAddNewApplicationForm()
        {
            MaterialForm frm = new frmAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();

            //refresh
            frmLocalDrivingLicesnseApplicationsList_Load(null, null);
        }

        private void _ShowUpdateApplicationForm()
        {
            MaterialForm frm = new frmAddUpdateLocalDrivingLicenseApplication((int)dgvLDLApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            //refresh
            frmLocalDrivingLicesnseApplicationsList_Load(null, null);
        }

        private void _ShowApplicationDetailsForm()
        {
            MaterialForm frm = new frmLocalDrivingLicenseApplicationInfo((int)dgvLDLApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            //refresh
            frmLocalDrivingLicesnseApplicationsList_Load(null, null);
        }

        private void _CancelApplication()
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication =
                clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(LocalDrivingLicenseApplicationID);

            bool IsApplicationStatusNew = (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            if (!IsApplicationStatusNew)
            {
                MaterialMessageBox.Show("You can only cancel an application if its status is \"New.\"", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                return;
            }

            if (MaterialMessageBox.Show($"Are you sure do want to cancel this application?", "Confirm Cancellation",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center) == DialogResult.No)
                return;

            if (LocalDrivingLicenseApplication != null)
            {
                if (LocalDrivingLicenseApplication.Cancel())
                {
                    MaterialMessageBox.Show($"Application Cancelled Successfully.", "Cancelled",
                            MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                    frmLocalDrivingLicesnseApplicationsList_Load(null, null);
                }
                else
                {
                    MaterialMessageBox.Show("Could not cancel applicatoin.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                }
            }
        }

        private void _DeleteApplication()
        {

            int LocalDrivingLicenseApplicationID = (int)dgvLDLApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication =
                clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(LocalDrivingLicenseApplicationID);

            bool IsApplicationStatusNew = (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            if (!IsApplicationStatusNew)
            {
                MaterialMessageBox.Show("You can only delete an application if its status is \"New.\"", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                return;
            }

            if (MaterialMessageBox.Show($"Are you sure do want to delete this application?", "Confirm Deletion",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center) == DialogResult.No)
                return;


            if (LocalDrivingLicenseApplication != null)
            {
                if (LocalDrivingLicenseApplication.Delete())
                {
                    MaterialMessageBox.Show($"Application Deleted Successfully.", "Deleted",
                            MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                    //refresh the form again.
                    frmLocalDrivingLicesnseApplicationsList_Load(null, null);
                }
                else
                {
                    MaterialMessageBox.Show("Could not delete applicatoin, other data depends on it.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                }
            }
        }

        private void btnAddNewApplication_Click(object sender, EventArgs e)
        {
            _ShowAddNewApplicationForm();
        }

        private void btnShowApplicationDetails_Click(object sender, EventArgs e)
        {
            _ShowApplicationDetailsForm();
        }

        private void btnCancelApplication_Click(object sender, EventArgs e)
        {
            _CancelApplication();
        }

        private void btnEditApplication_Click(object sender, EventArgs e)
        {
            _ShowUpdateApplicationForm();
        }

        private void btnDeleteApplication_Click(object sender, EventArgs e)
        {
            _DeleteApplication();
        }

        private void tsmiShowApplicationDetails_Click(object sender, EventArgs e)
        {
            _ShowApplicationDetailsForm();
        }

        private void tsmiEditApplication_Click(object sender, EventArgs e)
        {
            _ShowUpdateApplicationForm();
        }

        private void tsmiDeleteApplication_Click(object sender, EventArgs e)
        {
            _DeleteApplication();
        }

        private void tsmiCancelApplication_Click(object sender, EventArgs e)
        {
            _CancelApplication();
        }

        private void AddNewApplication_Click(object sender, EventArgs e)
        {
            _ShowAddNewApplicationForm();
        }

        private void _ScheduleTest(clsTestType.enTestType TestType)
        {

            int LocalDrivingLicenseApplicationID = (int)dgvLDLApplications.CurrentRow.Cells[0].Value;
            frmTestAppointmentsList frm = new frmTestAppointmentsList(LocalDrivingLicenseApplicationID, TestType);
            frm.ShowDialog();
            //refresh
            frmLocalDrivingLicesnseApplicationsList_Load(null, null);

        }

        private void tsmiScheduleVisionTest_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.VisionTest);
        }

        private void tsmiScheduleWrittenTest_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.WrittenTest);
        }

        private void tsmiScheduleStreetTest_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.StreetTest);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmsLDLApplications_Opening(object sender, CancelEventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLApplications.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication =
                    clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(LocalDrivingLicenseApplicationID);

            int TotalPassedTests = (int)dgvLDLApplications.CurrentRow.Cells[5].Value;

            bool LicenseExists = LocalDrivingLicenseApplication.IsLicenseIssued();

            // Enabled only if person passed all tests and Does not have license. 
            tsmiIssueDrivingLicenseFirstTime.Enabled = (TotalPassedTests == 3) && !LicenseExists;

            tsmiShowLicense.Enabled = LicenseExists;
            tsmiEditApplication.Enabled = !LicenseExists && (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);
            tsmiScheduleTests.Enabled = !LicenseExists;

            // Enable/Disable Cancel Menue Item
            // We only cancel the applications with status = new.
            tsmiCancelApplication.Enabled = (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            // Enable/Disable Delete Menue Item
            // We only allow delete incase the application status is new not complete or Cancelled.
            tsmiDeleteApplication.Enabled =
                (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);


            // Enable Disable Schedule menue and it's sub menue
            bool PassedVisionTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.VisionTest);
            bool PassedWrittenTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.WrittenTest);
            bool PassedStreetTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.StreetTest);

            tsmiScheduleTests.Enabled = (!PassedVisionTest || !PassedWrittenTest || !PassedStreetTest) && (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            if (tsmiScheduleTests.Enabled)
            {
                //To Allow Schdule vision test, Person must not passed the same test before.
                tsmiScheduleVisionTest.Enabled = !PassedVisionTest;

                //To Allow Schdule written test, Person must pass the vision test and must not passed the same test before.
                tsmiScheduleWrittenTest.Enabled = PassedVisionTest && !PassedWrittenTest;

                //To Allow Schdule steet test, Person must pass the vision * written tests, and must not passed the same test before.
                tsmiScheduleStreetTest.Enabled = PassedVisionTest && PassedWrittenTest && !PassedStreetTest;
            }
        }

        private void tsmiIssueDrivingLicenseFirstTime_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLApplications.CurrentRow.Cells[0].Value;
            frmIssueDriverLicenseFirstTime frm = new frmIssueDriverLicenseFirstTime(LocalDrivingLicenseApplicationID);
            frm.ShowDialog();
            //refresh
            frmLocalDrivingLicesnseApplicationsList_Load(null, null);
        }

        private void tsmiShowLicense_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLApplications.CurrentRow.Cells[0].Value;

            int LicenseID = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(
               LocalDrivingLicenseApplicationID).GetActiveLicenseID();

            if (LicenseID != -1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
                frm.ShowDialog();
            }
            else
            {
                MaterialMessageBox.Show("No License Found", "No License",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                return;
            }
        }

        private void tsmiShowPersonLicenseHistory_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLApplications.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(LocalDrivingLicenseApplicationID);

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(localDrivingLicenseApplication.ApplicantPersonID);
            frm.ShowDialog();
        }
    }
}
