using DVLD.Global_Classes;
using DVLDBusinessLayer;
using ReaLTaiizor.Colors;
using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;
using ReaLTaiizor.Manager;
using ReaLTaiizor.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DVLD
{
    public partial class frmLogin : Form
    {

        public frmLogin()
        {
            InitializeComponent();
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
                Color.FromArgb(63, 81, 181),
                Color.FromArgb(48, 63, 159),
                Color.FromArgb(197, 202, 233),
                Color.FromArgb(63, 81, 181),
                Color.White
            );
        }

        private void ClearError_Enter(object sender, EventArgs e)
        {
            Control control = (Control)sender;

            if (control is ReaLTaiizor.Child.Material.MaterialBaseMaskedTextBox)
                control = control.Parent;

            if (control is MaterialMaskedTextBox masked)
            {
                if (masked.GetErrorState())
                    clsUtil.ShowError(masked, false, "");
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUser user = clsUser.FindByUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());

            if (user != null)
            {

                if (cbRememberMe.Checked)
                {
                    clsGlobal.RememberUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());

                }
                else
                {
                    clsGlobal.RememberUsernameAndPassword("", "");

                }

                //incase the user is not active
                if (!user.IsActive)
                {

                    txtUserName.Focus();
                    MaterialMessageBox.Show("Your accound is not Active, Contact Admin.", "Inactive Account",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                    return;
                }

                clsGlobal.CurrentUser = user;
                this.Hide();
                frmMain frm = new frmMain(this);
                frm.ShowDialog();
            }
            else
            {
                txtUserName.Focus();
                clsUtil.ShowError(txtUserName, true, "Invalid Username or Password.");
                clsUtil.ShowError(txtPassword, true, "Invalid Username or Password.");
            }

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            string UserName = "", Password = "";

            if (clsGlobal.GetStoredCredential(ref UserName, ref Password))
            {
                txtUserName.Text = UserName;
                txtPassword.Text = Password;
                cbRememberMe.Checked = true;
            }
            else
                cbRememberMe.Checked = false;
        }

        private void txtPassword_TrailingIconClick(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar != '\0')
            {
                txtPassword.TrailingIcon = DVLD.Properties.Resources.view;
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.TrailingIcon = DVLD.Properties.Resources.hide;
                txtPassword.PasswordChar = '●';
            }
        }

        private void ClearErrorForAllTextBox_TextChanged(object sender, EventArgs e)
        {
            clsUtil.ShowError(txtUserName, false, "");
            clsUtil.ShowError(txtPassword, false, "");
        }
    }
}
