using DVLD.Global_Classes;
using DVLDBusinessLayer;
using Microsoft.VisualBasic.ApplicationServices;
using ReaLTaiizor.Child.Material;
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

namespace DVLD.User
{
    public partial class frmChangePassword : MaterialForm
    {

        private int _UserID;
        private clsUser _User;

        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }

        private void _ResetDefualtValues()
        {
            txtCurrentPassword.Text = "";
            txtNewPassword.Text = "";
            txtNewPassword.Text = "";
            txtCurrentPassword.Focus();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            _User = clsUser.FindByUserID(_UserID);

            if (_User == null)
            {
                MaterialMessageBox.Show($"Could not Find User with id = {_UserID}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                return;

            }
            ctrlUserCard1.LoadUserInfo(_UserID);
        }

        private void ClearErrorMessage_Validating(object sender, CancelEventArgs e)
        {

            Control control = (Control)sender;

            if (control is ReaLTaiizor.Child.Material.MaterialBaseMaskedTextBox)
                control = control.Parent;

            if (control is MaterialMaskedTextBox masked)
            {
                if (masked.Text.Trim() == "" || masked.GetErrorState())
                    clsUtil.ShowError(masked, false, "");
            }
            else if (control is MaterialTextBoxEdit edit)
            {
                if (edit.Text.Trim() == "" || edit.GetErrorState())
                    clsUtil.ShowError(edit, false, "");
            }
        }

        private void ValidateEmptyTextBox()
        {

            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text))
                clsUtil.ShowError(txtCurrentPassword, true, "This field is required!");

            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
                clsUtil.ShowError(txtNewPassword, true, "This field is required!");

            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
                clsUtil.ShowError(txtConfirmPassword, true, "This field is required!");
        }

        private bool ValidateFields()
        {
            return (!txtCurrentPassword.GetErrorState() && !txtNewPassword.GetErrorState() && !txtConfirmPassword.GetErrorState());
        }

        private bool IsValidCurrentPassword()
        {
            if (_User.Password != txtCurrentPassword.Text.Trim())
            {
                clsUtil.ShowError(txtCurrentPassword, true, "Current password is wrong!");
                return false;
            }
            else
            {
                clsUtil.ShowError(txtCurrentPassword, false, "");
                return true;
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtConfirmPassword.Text.Trim() != txtNewPassword.Text.Trim())
            {
                clsUtil.ShowError(txtConfirmPassword, true, "Confirmation Pass Does Not Match");
            }
            else
            {
                clsUtil.ShowError(txtConfirmPassword, false, "");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            ValidateEmptyTextBox();

            IsValidCurrentPassword();

            if (!ValidateFields())
            {
                MaterialMessageBox.Show("Some fields are not valid!", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                return;
            }

            _User.Password = txtNewPassword.Text;

            if (_User.Save())
            {
                MaterialMessageBox.Show("Password Changed Successfully.", "Saved",
                            MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
            }
            else
            {
                MaterialMessageBox.Show("An Erro Occured, Password did not change.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
            }
        }

        private void btnCLose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
