using DVLD.Global_Classes;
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

namespace DVLD.Applications.Application_Types
{
    public partial class frmEditApplicationTypes : MaterialForm
    {
        private int _ApplicationTypeID = -1;
        private clsApplicationType _ApplicationType;

        public frmEditApplicationTypes(int ApplicationTypeID)
        {
            InitializeComponent();
            _ApplicationTypeID = ApplicationTypeID;
        }

        private void frmEditApplicationTypes_Load(object sender, EventArgs e)
        {
            lblTypeID.Text = _ApplicationTypeID.ToString();

            _ApplicationType = clsApplicationType.Find(_ApplicationTypeID);

            if (_ApplicationType != null)
            {
                txtTypeTitle.Text = _ApplicationType.Title;
                txtTypeFees.Text = _ApplicationType.Fees.ToString();
            }
        }

        private void ValidateEmptyTextBox()
        {
            if (string.IsNullOrWhiteSpace(txtTypeTitle.Text))
                clsUtil.ShowError(txtTypeTitle, true, "This field is required!");

            if (string.IsNullOrWhiteSpace(txtTypeFees.Text))
                clsUtil.ShowError(txtTypeFees, true, "This field is required!");
        }

        private bool ValidateFields()
        {
            return (!txtTypeTitle.GetErrorState() && !txtTypeFees.GetErrorState());
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            ValidateEmptyTextBox();

            if (!ValidateFields())
            {
                MaterialMessageBox.Show("Some fields are not valid!", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                return;
            }

            _ApplicationType.Title = txtTypeTitle.Text.Trim();
            _ApplicationType.Fees = Convert.ToSingle(txtTypeFees.Text.Trim());


            if (_ApplicationType.Save())
            {
                MaterialMessageBox.Show("Data Saved Successfully.", "Data Saved",
                            MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
            }
            else
                MaterialMessageBox.Show("Error: Data Is Not Saved Successfully.", "Save Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
        }

        private void txtTypeFees_Validating(object sender, CancelEventArgs e)
        {
            if (!clsValidation.IsNumber(txtTypeFees.Text))
            {
                e.Cancel = true;
                clsUtil.ShowError(txtTypeFees, true, "Invalid Number.");
            }
            else
            {
                clsUtil.ShowError(txtTypeFees, false, "");
            }
        }

        private void txtTypeTitle_TextChanged(object sender, EventArgs e)
        {
            clsUtil.ShowError(txtTypeTitle, false, "");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
