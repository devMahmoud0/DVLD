using DVLD.Global_Classes;
using DVLD.User;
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
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class frmManageUsers : MaterialForm
    {

        private static DataTable _dtAllUsers = clsUser.GetAllUsers();

        public frmManageUsers()
        {
            InitializeComponent();
        }


        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            _dtAllUsers = clsUser.GetAllUsers();
            dgvUsers.DataSource = _dtAllUsers;
            cbFilterBy.SelectedIndex = 0;
            lblNumberOfRecords.Text = dgvUsers.Rows.Count.ToString();

            dgvUsers.Columns[0].HeaderText = "User ID";
            dgvUsers.Columns[0].Width = 110;

            dgvUsers.Columns[1].HeaderText = "Person ID";
            dgvUsers.Columns[1].Width = 120;

            dgvUsers.Columns[2].HeaderText = "Full Name";
            dgvUsers.Columns[2].Width = 350;

            dgvUsers.Columns[3].HeaderText = "UserName";
            dgvUsers.Columns[3].Width = 120;

            dgvUsers.Columns[4].HeaderText = "Is Active";
            dgvUsers.Columns[4].Width = 120;


        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "Is Active")
            {
                mtxtSearch.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex = 0;
            }
            else
            {

                mtxtSearch.Visible = (cbFilterBy.Text != "None");
                cbIsActive.Visible = false;

                if (cbFilterBy.Text == "None")
                {
                    mtxtSearch.Enabled = false;
                }
                else
                    mtxtSearch.Enabled = true;

                mtxtSearch.Text = "";
                mtxtSearch.Focus();
            }
        }

        private void mtxtSearch_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilterBy.Text)
            {
                case "User ID":
                    FilterColumn = "UserID";
                    break;
                case "UserName":
                    FilterColumn = "UserName";
                    break;

                case "Person ID":
                    FilterColumn = "PersonID";
                    break;


                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                default:
                    FilterColumn = "None";
                    break;

            }

            if (mtxtSearch.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
                lblNumberOfRecords.Text = dgvUsers.Rows.Count.ToString();
                return;
            }


            if (FilterColumn != "FullName" && FilterColumn != "UserName")
                //in this case we deal with numbers not string.
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, mtxtSearch.Text.Trim());
            else
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, mtxtSearch.Text.Trim());

            lblNumberOfRecords.Text = _dtAllUsers.Rows.Count.ToString();
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsActive";
            string FilterValue = cbIsActive.Text;

            switch (FilterValue)
            {
                case "All":
                    break;
                case "Yes":
                    FilterValue = "1";
                    break;
                case "No":
                    FilterValue = "0";
                    break;
            }


            if (FilterValue == "All")
                _dtAllUsers.DefaultView.RowFilter = "";
            else
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);

            lblNumberOfRecords.Text = _dtAllUsers.Rows.Count.ToString();
        }

        private void mtxtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Person ID" || cbFilterBy.Text == "User ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void _ShowAddNewUserForm()
        {
            frmAddUpdateUser Frm1 = new frmAddUpdateUser();
            Frm1.ShowDialog();
            frmManageUsers_Load(null, null);
        }

        private void _ShowUserInfoForm()
        {
            frmUserInfo Frm1 = new frmUserInfo((int)dgvUsers.CurrentRow.Cells[0].Value);
            Frm1.ShowDialog();
        }

        private void _ShowUpdateUserForm()
        {
            frmAddUpdateUser Frm1 = new frmAddUpdateUser((int)dgvUsers.CurrentRow.Cells[0].Value);
            Frm1.ShowDialog();
            frmManageUsers_Load(null, null);
        }

        private void _DeleteUser()
        {
            int UserID = (int)dgvUsers.CurrentRow.Cells[0].Value;

            if (MaterialMessageBox.Show($"Are you sure you want to delete this user with ID = {UserID}", "Confirm Deletion",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center) != DialogResult.Yes)
                return;

            
            if (clsUser.DeleteUser(UserID))
            {
                MaterialMessageBox.Show("User has been deleted successfully.", "Deletion successful",
                            MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
                frmManageUsers_Load(null, null);
            }
            else
                MaterialMessageBox.Show("User is not delted due to data connected to it.", "Deletion failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                            UseRichTextBox: false, buttonsPosition: MaterialFlexibleForm.ButtonsPosition.Center);
        }

        private void _ChangePassword()
        {
            MaterialForm frm = new User.frmChangePassword((int)dgvUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            _ShowAddNewUserForm();
        }

        private void tsmiShowDetails_Click(object sender, EventArgs e)
        {
            _ShowUserInfoForm();
        }

        private void tsmiEdit_Click(object sender, EventArgs e)
        {
            _ShowUpdateUserForm();
        }

        private void tsmiDelete_Click(object sender, EventArgs e)
        {
            _DeleteUser();
        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            _ShowUserInfoForm();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            _ShowUpdateUserForm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            _DeleteUser();
        }

        private void tsmiAddNewPerson_Click(object sender, EventArgs e)
        {
            _ShowAddNewUserForm();
        }

        private void dgvAllPeople_DoubleClick(object sender, EventArgs e)
        {
            _ShowUserInfoForm();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            _ChangePassword();
        }

        private void tsmiChangePassword_Click(object sender, EventArgs e)
        {
            _ChangePassword();
        }
    }
}
