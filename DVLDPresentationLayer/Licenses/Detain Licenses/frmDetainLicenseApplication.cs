using DVLD.Global_Classes;
using DVLD.Licenses.Local_Licenses;
using DVLD.Properties;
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

namespace DVLD.Licenses.Detain_Licenses
{
    public partial class frmDetainLicenseApplication : MaterialForm
    {
        private int _DetainID = -1;
        private int _SelectedLicenseID = -1;

        public frmDetainLicenseApplication()
        {
            InitializeComponent();
        }

        private void frmDetainLicenseApplication_Load(object sender, EventArgs e)
        {
            if (_DetainID == -1)
                lblDetainID.Text = "N/A";

            if (_SelectedLicenseID == -1)
                lblLicenseID.Text = "N/A";

            txtFineFees.Text = "";
            lblDetainDate.Text = clsFormat.DateToShort(DateTime.Now);
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserName;
            btnDetainLicense.Enabled = false;
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _SelectedLicenseID = obj;

            lblLicenseID.Text = _SelectedLicenseID.ToString();

            lblShowLicenseHistory.Enabled = (_SelectedLicenseID != -1);

            if (_SelectedLicenseID == -1)
            {
                frmDetainLicenseApplication_Load(null, null);
                return;
            }

            // ToDo: make sure the license is not detained already.
            if (ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained)
            {
                btnDetainLicense.Enabled = false;
                MaterialMessageBox.Show("Selected License is already detained, choose another one.", "Not Allowed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                return;
            }

            txtFineFees.Focus();
            btnDetainLicense.Enabled = true;
            btnDetainLicense.Icon = null;
            btnDetainLicense.Icon = Resources.save;

        }

        private void frmDetainLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.txtLicenseIDFocus();
        }

        private void lblShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm =
              new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void lblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_SelectedLicenseID);
            frm.ShowDialog();
        }

        private void ValidateEmptyTextBox()
        {
            if (string.IsNullOrWhiteSpace(txtFineFees.Text))
                clsUtil.ShowError(txtFineFees, true, "This field is required!");
        }

        private bool ValidateFields()
        {
            return (!txtFineFees.GetErrorState());
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            ValidateEmptyTextBox();

            if (!ValidateFields())
            {
                // Here we dont continue becuase the form is not valid
                MaterialMessageBox.Show("Some fields are not valid!", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                return;
            }

            if (MaterialMessageBox.Show("Are you sure you want to detain the license?", "Confirm",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center) == DialogResult.No)
            {
                return;
            }


            _DetainID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Detain(Convert.ToSingle(txtFineFees.Text), clsGlobal.CurrentUser.UserID);
            if (_DetainID == -1)
            {
                MaterialMessageBox.Show("Failed to Detain the License", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);

                return;
            }

            lblDetainID.Text = _DetainID.ToString();
            MaterialMessageBox.Show($"License Detained Successfully with ID = {_DetainID.ToString()}", "License Detained",
                            MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);

            btnDetainLicense.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            txtFineFees.Enabled = false;
            lblShowLicenseInfo.Enabled = true;

            // Refresh Driver License Info
            ctrlDriverLicenseInfoWithFilter1.LoadLicenseInfo(_SelectedLicenseID);
        }

        private void btnDetainLicense_Validating(object sender, CancelEventArgs e)
        {
            if (!clsValidation.IsNumber(txtFineFees.Text))
            {
                e.Cancel = true;
                clsUtil.ShowError(txtFineFees, true, "Invalid Number.");
            }
            else
            {
                clsUtil.ShowError(txtFineFees, false, "");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
