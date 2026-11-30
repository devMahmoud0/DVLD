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

namespace DVLD.Tests.Test_Types
{
    public partial class frmEditTestType : MaterialForm
    {
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        private clsTestType _TestType;

        public frmEditTestType(clsTestType.enTestType TestTypeID)
        {
            InitializeComponent();
            _TestTypeID = TestTypeID;
        }

        private void frmEditTestType_Load(object sender, EventArgs e)
        {
            _TestType = clsTestType.Find(_TestTypeID);

            if (_TestType != null)
            {
                lblTypeID.Text = ((int)_TestTypeID).ToString();
                txtTypeTitle.Text = _TestType.Title;
                txtDescription.Text = _TestType.Description;
                txtFees.Text = _TestType.Fees.ToString();
            }
            else
            {
                MaterialMessageBox.Show("Could not find Test Type with id = ", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                this.Close();
            }
        }

        private void ValidateEmptyTextBox()
        {
            if (string.IsNullOrWhiteSpace(txtTypeTitle.Text))
                clsUtil.ShowError(txtTypeTitle, true, "This field is required!");

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
                txtDescription.Hint = "This field is required!";
            else
                txtDescription.Hint = "";


            if (string.IsNullOrWhiteSpace(txtFees.Text))
                clsUtil.ShowError(txtFees, true, "This field is required!");
        }

        private bool ValidateFields()
        {
            return (!txtTypeTitle.GetErrorState() && !txtFees.GetErrorState() && txtDescription.Hint == "");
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

            _TestType.Title = txtTypeTitle.Text.Trim();
            _TestType.Description = txtDescription.Text.Trim();
            _TestType.Fees = Convert.ToSingle(txtFees.Text.Trim());


            if (_TestType.Save())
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
            if (!clsValidation.IsNumber(txtFees.Text))
            {
                e.Cancel = true;
                clsUtil.ShowError(txtFees, true, "Invalid Number.");
            }
            else
            {
                clsUtil.ShowError(txtFees, false, "");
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
