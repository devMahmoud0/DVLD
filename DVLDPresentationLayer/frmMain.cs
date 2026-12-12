using DVLD.Applications;
using DVLD.Applications.Application_Types;
using DVLD.Applications.International_License;
using DVLD.Applications.Local_Driving_License;
using DVLD.Applications.Release_Detained_License;
using DVLD.Applications.Renew_Local_License;
using DVLD.Applications.ReplaceLostOrDamagedLicense;
using DVLD.Controls;
using DVLD.Drivers;
using DVLD.Global_Classes;
using DVLD.Licenses.Detain_Licenses;
using DVLD.People;
using DVLD.Tests;
using DVLD.Tests.Test_Types;
using DVLD.User;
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
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmMain : MaterialForm
    {

        private bool _isSigningOut = false;

        private frmLogin _frmLogin;

        private DataTable _dtDashboardStats;

        public frmMain(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
        }

        private BindingSource bs = new BindingSource();
        private DataTable CurrentPeopleTable => (DataTable)bs.DataSource;

        private void frmMain_Load(object sender, EventArgs e)
        {
            materialDrawer1.ShowIconsWhenHidden = true;
            materialDrawer1.Invalidate();

            InitializeAllTabs();

            // ------------ [User Menu / Avatar Dropdown] ------------
            if (clsGlobal.CurrentUser.PersonInfo.ImagePath != "")
            {
                try
                {
                    Bitmap newImage;
                    using (var fs = new FileStream(clsGlobal.CurrentUser.PersonInfo.ImagePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    using (var temp = Image.FromStream(fs))
                    {
                        newImage = new Bitmap(temp);
                        pbLoggedInUser.Image = newImage;
                        pbPersonPicture.Image = newImage;
                    }
                }
                catch (Exception ex) when (ex is OutOfMemoryException || ex is ArgumentException || ex is IOException || ex is UnauthorizedAccessException)
                {
                }
            }

            lblNameOfUser.Text = $"{clsGlobal.CurrentUser.PersonInfo.FirstName} {clsGlobal.CurrentUser.PersonInfo.SecondName}";
            lblUserName.Text = clsGlobal.CurrentUser.UserName;
            // ------------ [User Menu / Avatar Dropdown] ------------
        }

        private void frmMain_Shown(object sender, EventArgs e)
        {
            materialDrawer1.BaseTabControl = null;
            materialDrawer1.BaseTabControl = tcMain;

            materialDrawer1.UsePreProcessIcons = false;
            materialDrawer1.UsePreProcessIcons = true;

            //materialDrawer1.ShowIconsWhenHidden = true;
            materialDrawer1.IsOpen = false;
            materialDrawer1.Invalidate();

        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            var MaterialManager = MaterialSkinManager.Instance;

            MaterialManager.Theme = MaterialSkinManager.Themes.LIGHT;

            MaterialManager.ColorScheme = new MaterialColorScheme(
                Color.FromArgb(21, 101, 192),
                Color.FromArgb(13, 71, 161),
                Color.FromArgb(100, 181, 246),
                Color.FromArgb(255, 255, 255),
                Color.White
            );
        }

        // ------------------------------- [ Control Tab ] ------------------------------- //

        // ------------------------------------------------------------------------- //
        // ---------- [Applications Tab] ---------- //

        // ---------- [Stats Dashboard] ---------- //

        private void _LoadMainStats()
        {
            lblPeopleCount.Text = _dtDashboardStats.Rows[0]["PeopleCount"].ToString();
            lblUsersCount.Text = _dtDashboardStats.Rows[0]["UsersCount"].ToString();
            lblApplicationsCount.Text = _dtDashboardStats.Rows[0]["ApplicationsCount"].ToString();
            lblDriversCount.Text = _dtDashboardStats.Rows[0]["DriversCount"].ToString();
            lblActiveLicensesCount.Text = _dtDashboardStats.Rows[0]["ActiveLicenses"].ToString();
            lblDetainedLicensesCount.Text = _dtDashboardStats.Rows[0]["DetainedLicenses"].ToString();
        }

        private void _LoadTestPassRateStats()
        {
            pbarVision.Value = Convert.ToInt32(_dtDashboardStats.Rows[0]["VisionPassPercentage"]);
            pbarWritten.Value = Convert.ToInt32(_dtDashboardStats.Rows[0]["WrittenPassPercentage"]);
            pbarStreet.Value = Convert.ToInt32(_dtDashboardStats.Rows[0]["StreetPassPercentage"]);

            lblVisionPassRate.Text = Convert.ToInt32(_dtDashboardStats.Rows[0]["VisionPassPercentage"]).ToString() + "%";
            lblWrittenPassRate.Text = Convert.ToInt32(_dtDashboardStats.Rows[0]["WrittenPassPercentage"]).ToString() + "%";
            lblStreetPassRate.Text = Convert.ToInt32(_dtDashboardStats.Rows[0]["StreetPassPercentage"]).ToString() + "%";
        }

        private void _LoadApplicationsStatsByStatus()
        {
            int StatusNewApplicationsCount = Convert.ToInt32(_dtDashboardStats.Rows[0]["StatusNewApplications"]);
            int StatusCompletedApplicationsCount = Convert.ToInt32(_dtDashboardStats.Rows[0]["StatusCompletedApplications"]);
            int StatusCancelledApplicationsCount = Convert.ToInt32(_dtDashboardStats.Rows[0]["StatusCancelledApplications"]);

            int TotalValues = StatusNewApplicationsCount + StatusCompletedApplicationsCount + StatusCancelledApplicationsCount;

            if (TotalValues == 0)
                return;

            pbarStatusNewApplications.Value = (int)(((double)StatusNewApplicationsCount / TotalValues) * 100);
            pbarStatusCompletedApplications.Value = (int)(((double)StatusCompletedApplicationsCount / TotalValues) * 100);
            pbarStatusCancelledApplications.Value = (int)(((double)StatusCancelledApplicationsCount / TotalValues) * 100);

            lblStatusNewApplications.Text = Convert.ToInt32(_dtDashboardStats.Rows[0]["StatusNewApplications"]).ToString();
            lblStatusCompletedApplications.Text = Convert.ToInt32(_dtDashboardStats.Rows[0]["StatusCompletedApplications"]).ToString();
            lblStatusCancelledApplications.Text = Convert.ToInt32(_dtDashboardStats.Rows[0]["StatusCancelledApplications"]).ToString();
        }

        private void frmMain_Activated(object sender, EventArgs e)
        {
            _dtDashboardStats = clsDashboard.GetDashboardStats();

            if (_dtDashboardStats == null || _dtDashboardStats.Rows.Count == 0)
                return;

            _LoadMainStats();

            _LoadTestPassRateStats();

            _LoadApplicationsStatsByStatus();

        }

        // ---------- [Stats Dashboard] ---------- //

        // Manage Application Types
        private void tsmiManageApplicationTypes_Click(object sender, EventArgs e)
        {
            frmApplicationTypesList frm = new frmApplicationTypesList();
            frm.ShowDialog();
        }

        // Manage Test Types
        private void tsmiManageTestTypes_Click(object sender, EventArgs e)
        {
            frmTestTypesList frm = new frmTestTypesList();
            frm.ShowDialog();
        }

        // New Local License
        private void tsmiNewLocalLicense_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        //Manage Local Driving License Applications
        private void tsmiManageLDLApplications_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicesnseApplicationsList frm = new frmLocalDrivingLicesnseApplicationsList();
            frm.ShowDialog();
        }

        // New International License
        private void tsmiNewInternationalLicense_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
        }

        // International License Applications
        private void tsmiInternationalLicenseApplications_Click(object sender, EventArgs e)
        {
            frmInternationalLicenseApplicationsList frm = new frmInternationalLicenseApplicationsList();
            frm.ShowDialog();
        }

        // Renew Driving License
        private void tsmiRenewDrivingLicense_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicenseApplication frm = new frmRenewLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        // Replacement Lost Or Damaged License
        private void tsmiReplacementLicense_Click(object sender, EventArgs e)
        {
            frmReplaceLostOrDamagedLicenseApplication frm = new frmReplaceLostOrDamagedLicenseApplication();
            frm.ShowDialog();
        }

        // Release Detained Driving License
        private void tsmiReleaseDetainedDrivingLicense_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();
        }

        // Retake Test
        private void tsmiRetakeTest_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicesnseApplicationsList frm = new frmLocalDrivingLicesnseApplicationsList();
            frm.ShowDialog();
        }

        // ------- [Detain Licenses] ------- //

        // Manage Detained Licenses
        private void tsmiManageDetainedLicenses_Click(object sender, EventArgs e)
        {
            frmDetainedLicensesList frm = new frmDetainedLicensesList();
            frm.ShowDialog();
        }

        // Detain License
        private void tsmiDetainLicense_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.ShowDialog();
        }

        // Release Detained License
        private void tsmiReleaseDetainedLicense_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();
        }

        // ------- [Detain Licenses] ------- //

        // ---------- [Applications Tab] ---------- //
        // ------------------------------------------------------------------------- //



        // ------------------------------------------------------------------------- //

        // ------- [People & Users & Drivers Tab] ------- //

        private void ShowFormInTab(Form ChildForm, System.Windows.Forms.TabPage Tab)
        {
            ChildForm.TopLevel = false;
            ChildForm.FormBorderStyle = FormBorderStyle.None;
            ChildForm.Dock = DockStyle.Fill;

            Tab.Controls.Add(ChildForm);
            ChildForm.Show();
        }

        private void InitializeAllTabs()
        {
            // People Tab
            frmListPeople PeopleForm = new frmListPeople();
            ShowFormInTab(PeopleForm, PeopleTab) ;

            // Users Tab
            frmManageUsers UsersForm = new frmManageUsers();
            ShowFormInTab(UsersForm, UsersTab);

            // Drivers Tab
            frmManageDrivers DriversForm = new frmManageDrivers();
            ShowFormInTab(DriversForm, DriversTab);
        }

        // ------- [People And Users And Drivers Tab] ------- //

        // ------------------------------------------------------------------------- //



        // ------------------------------------------------------------------------- //

        // ------- [Account Settings Tab] ------- //
        private void tsmiChangePassword_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void tsmiCurrentUserInfo_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isSigningOut || e.CloseReason != CloseReason.UserClosing)
                return;

            if (MaterialMessageBox.Show("Are you sure you want to close the program?", "Close The Program",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2,
                        UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center) == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }

        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_isSigningOut)
                _frmLogin.Show();
            else
                _frmLogin.Close();
        }

        private void _SignOut()
        {
            if (MaterialMessageBox.Show("Are you sure you want to sign out?", "Sign Out",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2,
                        UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center) == DialogResult.No)
            {
                return;
            }
            clsGlobal.CurrentUser = null;
            _isSigningOut = true;
            this.Close();
        }

        private void tsmiSignOut_Click(object sender, EventArgs e)
        {
            _SignOut();
        }
        // ------- [Account Settings Tab] ------- //
        // ------------------------------------------------------------------------- //

        // ------------------------------- [ Control Tab ] ------------------------------- //


        // ---------------- [ User Menu / Avatar Dropdown ] ------------------ //

        private void pbLoggedInUser_Click(object sender, EventArgs e)
        {
            if (pUserMenu.Visible)
                pUserMenu.Visible = false;
            else
                pUserMenu.Visible = true;
        }

        private void lblAccountSettings_Click(object sender, EventArgs e)
        {
            tcMain.SelectedTab = AccountSettingsTab;
        }

        private void lblSignOut_Click(object sender, EventArgs e)
        {
            _SignOut();
        }

        // ---------------- [ User Menu / Avatar Dropdown ] ------------------ //

    }
}