namespace DVLD
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.materialDrawer1 = new ReaLTaiizor.Controls.MaterialDrawer();
            this.tcMain = new ReaLTaiizor.Controls.MaterialTabControl();
            this.ApplicationsTab = new System.Windows.Forms.TabPage();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tsmiDrivingLicenseServices = new System.Windows.Forms.ToolStripMenuItem();
            this.tEs55ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsd55ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.teestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.renewDrivingLicenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.replacementForLostOrDamagedLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.releaseDetainedDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.retakeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiManageApplications = new System.Windows.Forms.ToolStripMenuItem();
            this.localDrivingLicenseApplicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.internationalLicenseApplicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDetainLicenses = new System.Windows.Forms.ToolStripMenuItem();
            this.test5ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.test5ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.releaseDetainedLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiManageApplicationTypes = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiManageTestTypes = new System.Windows.Forms.ToolStripMenuItem();
            this.PeopleTab = new System.Windows.Forms.TabPage();
            this.DriversTab = new System.Windows.Forms.TabPage();
            this.UsersTab = new System.Windows.Forms.TabPage();
            this.AccountSettingsTab = new System.Windows.Forms.TabPage();
            this.parrotFlatMenuStrip1 = new ReaLTaiizor.Controls.ParrotFlatMenuStrip();
            this.tsmiCurrentUserInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSignOut = new System.Windows.Forms.ToolStripMenuItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.ilAccountSettingsTab = new System.Windows.Forms.ImageList(this.components);
            this.controlBox = new ReaLTaiizor.Controls.MetroControlBox();
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852 = new System.Windows.Forms.TableLayoutPanel();
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6 = new System.Windows.Forms.TableLayoutPanel();
            this.miniToolStrip = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.pUserMenu = new ReaLTaiizor.Controls.MetroPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblSignOut = new System.Windows.Forms.Label();
            this.lblAccountSettings = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblNameOfUser = new System.Windows.Forms.Label();
            this.pbPersonPicture = new ReaLTaiizor.Controls.ParrotPictureBox();
            this.pbLoggedInUser = new ReaLTaiizor.Controls.ParrotPictureBox();
            this.tcMain.SuspendLayout();
            this.ApplicationsTab.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.AccountSettingsTab.SuspendLayout();
            this.parrotFlatMenuStrip1.SuspendLayout();
            this.pUserMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // materialDrawer1
            // 
            this.materialDrawer1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.materialDrawer1.AutoHide = true;
            this.materialDrawer1.AutoShow = true;
            this.materialDrawer1.BackgroundWithAccent = false;
            this.materialDrawer1.BaseTabControl = this.tcMain;
            this.materialDrawer1.Depth = 0;
            this.materialDrawer1.DrawerHideTabName = new string[0];
            this.materialDrawer1.DrawerNonClickTabPage = new System.Windows.Forms.TabPage[0];
            this.materialDrawer1.HighlightWithAccent = true;
            this.materialDrawer1.IndicatorWidth = 4;
            this.materialDrawer1.IsOpen = false;
            this.materialDrawer1.Location = new System.Drawing.Point(-250, 0);
            this.materialDrawer1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.materialDrawer1.Name = "materialDrawer1";
            this.materialDrawer1.ShowIconsWhenHidden = false;
            this.materialDrawer1.ShowTabControl = this.tcMain;
            this.materialDrawer1.Size = new System.Drawing.Size(250, 798);
            this.materialDrawer1.TabIndex = 0;
            this.materialDrawer1.Text = "materialDrawer1";
            this.materialDrawer1.UseColors = true;
            this.materialDrawer1.UsePreProcessIcons = false;
            // 
            // tcMain
            // 
            this.tcMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tcMain.Controls.Add(this.ApplicationsTab);
            this.tcMain.Controls.Add(this.PeopleTab);
            this.tcMain.Controls.Add(this.DriversTab);
            this.tcMain.Controls.Add(this.UsersTab);
            this.tcMain.Controls.Add(this.AccountSettingsTab);
            this.tcMain.Depth = 0;
            this.tcMain.ImageList = this.imageList1;
            this.tcMain.Location = new System.Drawing.Point(64, 0);
            this.tcMain.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.tcMain.Multiline = true;
            this.tcMain.Name = "tcMain";
            this.tcMain.SelectedIndex = 0;
            this.tcMain.Size = new System.Drawing.Size(1443, 798);
            this.tcMain.TabIndex = 1;
            this.tcMain.SelectedIndexChanged += new System.EventHandler(this.tcMain_SelectedIndexChanged);
            // 
            // ApplicationsTab
            // 
            this.ApplicationsTab.BackColor = System.Drawing.SystemColors.Control;
            this.ApplicationsTab.Controls.Add(this.menuStrip1);
            this.ApplicationsTab.ImageKey = "Applications.png";
            this.ApplicationsTab.Location = new System.Drawing.Point(4, 39);
            this.ApplicationsTab.Name = "ApplicationsTab";
            this.ApplicationsTab.Padding = new System.Windows.Forms.Padding(3);
            this.ApplicationsTab.Size = new System.Drawing.Size(1435, 755);
            this.ApplicationsTab.TabIndex = 0;
            this.ApplicationsTab.Text = "Applications";
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiDrivingLicenseServices,
            this.tsmiManageApplications,
            this.tsmiDetainLicenses,
            this.tsmiManageApplicationTypes,
            this.tsmiManageTestTypes});
            this.menuStrip1.Location = new System.Drawing.Point(3, 3);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1429, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tsmiDrivingLicenseServices
            // 
            this.tsmiDrivingLicenseServices.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tEs55ToolStripMenuItem,
            this.renewDrivingLicenceToolStripMenuItem,
            this.toolStripSeparator1,
            this.replacementForLostOrDamagedLicenseToolStripMenuItem,
            this.toolStripSeparator2,
            this.releaseDetainedDrivingLicenseToolStripMenuItem,
            this.retakeTestToolStripMenuItem});
            this.tsmiDrivingLicenseServices.Name = "tsmiDrivingLicenseServices";
            this.tsmiDrivingLicenseServices.Size = new System.Drawing.Size(144, 20);
            this.tsmiDrivingLicenseServices.Text = "Driving License Services";
            // 
            // tEs55ToolStripMenuItem
            // 
            this.tEs55ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsd55ToolStripMenuItem,
            this.teestToolStripMenuItem});
            this.tEs55ToolStripMenuItem.Name = "tEs55ToolStripMenuItem";
            this.tEs55ToolStripMenuItem.Size = new System.Drawing.Size(296, 22);
            this.tEs55ToolStripMenuItem.Text = "New Driving Licence";
            // 
            // tsd55ToolStripMenuItem
            // 
            this.tsd55ToolStripMenuItem.Name = "tsd55ToolStripMenuItem";
            this.tsd55ToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.tsd55ToolStripMenuItem.Text = "Local License";
            // 
            // teestToolStripMenuItem
            // 
            this.teestToolStripMenuItem.Name = "teestToolStripMenuItem";
            this.teestToolStripMenuItem.Size = new System.Drawing.Size(183, 22);
            this.teestToolStripMenuItem.Text = "International License";
            // 
            // renewDrivingLicenceToolStripMenuItem
            // 
            this.renewDrivingLicenceToolStripMenuItem.Name = "renewDrivingLicenceToolStripMenuItem";
            this.renewDrivingLicenceToolStripMenuItem.Size = new System.Drawing.Size(296, 22);
            this.renewDrivingLicenceToolStripMenuItem.Text = "Renew Driving Licence";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(293, 6);
            // 
            // replacementForLostOrDamagedLicenseToolStripMenuItem
            // 
            this.replacementForLostOrDamagedLicenseToolStripMenuItem.Name = "replacementForLostOrDamagedLicenseToolStripMenuItem";
            this.replacementForLostOrDamagedLicenseToolStripMenuItem.Size = new System.Drawing.Size(296, 22);
            this.replacementForLostOrDamagedLicenseToolStripMenuItem.Text = "Replacement for Lost or Damaged License";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(293, 6);
            // 
            // releaseDetainedDrivingLicenseToolStripMenuItem
            // 
            this.releaseDetainedDrivingLicenseToolStripMenuItem.Name = "releaseDetainedDrivingLicenseToolStripMenuItem";
            this.releaseDetainedDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(296, 22);
            this.releaseDetainedDrivingLicenseToolStripMenuItem.Text = "Release Detained Driving License";
            // 
            // retakeTestToolStripMenuItem
            // 
            this.retakeTestToolStripMenuItem.Name = "retakeTestToolStripMenuItem";
            this.retakeTestToolStripMenuItem.Size = new System.Drawing.Size(296, 22);
            this.retakeTestToolStripMenuItem.Text = "Retake Test";
            // 
            // tsmiManageApplications
            // 
            this.tsmiManageApplications.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localDrivingLicenseApplicationsToolStripMenuItem,
            this.internationalLicenseApplicationsToolStripMenuItem});
            this.tsmiManageApplications.Name = "tsmiManageApplications";
            this.tsmiManageApplications.Size = new System.Drawing.Size(131, 20);
            this.tsmiManageApplications.Text = "Manage Applications";
            // 
            // localDrivingLicenseApplicationsToolStripMenuItem
            // 
            this.localDrivingLicenseApplicationsToolStripMenuItem.Name = "localDrivingLicenseApplicationsToolStripMenuItem";
            this.localDrivingLicenseApplicationsToolStripMenuItem.Size = new System.Drawing.Size(254, 22);
            this.localDrivingLicenseApplicationsToolStripMenuItem.Text = "Local Driving License Applications";
            // 
            // internationalLicenseApplicationsToolStripMenuItem
            // 
            this.internationalLicenseApplicationsToolStripMenuItem.Name = "internationalLicenseApplicationsToolStripMenuItem";
            this.internationalLicenseApplicationsToolStripMenuItem.Size = new System.Drawing.Size(254, 22);
            this.internationalLicenseApplicationsToolStripMenuItem.Text = "International License Applications";
            // 
            // tsmiDetainLicenses
            // 
            this.tsmiDetainLicenses.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.test5ToolStripMenuItem,
            this.test5ToolStripMenuItem1,
            this.releaseDetainedLicenseToolStripMenuItem});
            this.tsmiDetainLicenses.Name = "tsmiDetainLicenses";
            this.tsmiDetainLicenses.Size = new System.Drawing.Size(100, 20);
            this.tsmiDetainLicenses.Text = "Detain Licenses";
            // 
            // test5ToolStripMenuItem
            // 
            this.test5ToolStripMenuItem.Name = "test5ToolStripMenuItem";
            this.test5ToolStripMenuItem.Size = new System.Drawing.Size(214, 22);
            this.test5ToolStripMenuItem.Text = "Manage Detained Licenses";
            // 
            // test5ToolStripMenuItem1
            // 
            this.test5ToolStripMenuItem1.Name = "test5ToolStripMenuItem1";
            this.test5ToolStripMenuItem1.Size = new System.Drawing.Size(214, 22);
            this.test5ToolStripMenuItem1.Text = "Detain License";
            // 
            // releaseDetainedLicenseToolStripMenuItem
            // 
            this.releaseDetainedLicenseToolStripMenuItem.Name = "releaseDetainedLicenseToolStripMenuItem";
            this.releaseDetainedLicenseToolStripMenuItem.Size = new System.Drawing.Size(214, 22);
            this.releaseDetainedLicenseToolStripMenuItem.Text = "Release Detained License";
            // 
            // tsmiManageApplicationTypes
            // 
            this.tsmiManageApplicationTypes.Name = "tsmiManageApplicationTypes";
            this.tsmiManageApplicationTypes.Size = new System.Drawing.Size(158, 20);
            this.tsmiManageApplicationTypes.Text = "Manage Application Types";
            this.tsmiManageApplicationTypes.Click += new System.EventHandler(this.tsmiManageApplicationTypes_Click);
            // 
            // tsmiManageTestTypes
            // 
            this.tsmiManageTestTypes.Name = "tsmiManageTestTypes";
            this.tsmiManageTestTypes.Size = new System.Drawing.Size(117, 20);
            this.tsmiManageTestTypes.Text = "Manage Test Types";
            this.tsmiManageTestTypes.Click += new System.EventHandler(this.tsmiManageTestTypes_Click);
            // 
            // PeopleTab
            // 
            this.PeopleTab.BackColor = System.Drawing.SystemColors.Control;
            this.PeopleTab.ImageKey = "People.png";
            this.PeopleTab.Location = new System.Drawing.Point(4, 39);
            this.PeopleTab.Name = "PeopleTab";
            this.PeopleTab.Padding = new System.Windows.Forms.Padding(3);
            this.PeopleTab.Size = new System.Drawing.Size(1435, 755);
            this.PeopleTab.TabIndex = 1;
            this.PeopleTab.Text = "People";
            // 
            // DriversTab
            // 
            this.DriversTab.BackColor = System.Drawing.SystemColors.Control;
            this.DriversTab.ImageKey = "Drivers.png";
            this.DriversTab.Location = new System.Drawing.Point(4, 39);
            this.DriversTab.Name = "DriversTab";
            this.DriversTab.Size = new System.Drawing.Size(1435, 755);
            this.DriversTab.TabIndex = 2;
            this.DriversTab.Text = "Drivers";
            // 
            // UsersTab
            // 
            this.UsersTab.BackColor = System.Drawing.SystemColors.Control;
            this.UsersTab.ImageKey = "Users.png";
            this.UsersTab.Location = new System.Drawing.Point(4, 39);
            this.UsersTab.Name = "UsersTab";
            this.UsersTab.Size = new System.Drawing.Size(1435, 755);
            this.UsersTab.TabIndex = 3;
            this.UsersTab.Text = "Users";
            // 
            // AccountSettingsTab
            // 
            this.AccountSettingsTab.BackColor = System.Drawing.SystemColors.Control;
            this.AccountSettingsTab.Controls.Add(this.parrotFlatMenuStrip1);
            this.AccountSettingsTab.ImageKey = "AccountSettings.png";
            this.AccountSettingsTab.Location = new System.Drawing.Point(4, 39);
            this.AccountSettingsTab.Name = "AccountSettingsTab";
            this.AccountSettingsTab.Size = new System.Drawing.Size(1435, 755);
            this.AccountSettingsTab.TabIndex = 4;
            this.AccountSettingsTab.Text = "Account Settings";
            // 
            // parrotFlatMenuStrip1
            // 
            this.parrotFlatMenuStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.parrotFlatMenuStrip1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.parrotFlatMenuStrip1.HoverBackColor = System.Drawing.Color.LightGray;
            this.parrotFlatMenuStrip1.HoverTextColor = System.Drawing.Color.Black;
            this.parrotFlatMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.parrotFlatMenuStrip1.ItemBackColor = System.Drawing.SystemColors.Control;
            this.parrotFlatMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiCurrentUserInfo,
            this.tsmiChangePassword,
            this.tsmiSignOut});
            this.parrotFlatMenuStrip1.Location = new System.Drawing.Point(0, 0);
            this.parrotFlatMenuStrip1.Name = "parrotFlatMenuStrip1";
            this.parrotFlatMenuStrip1.SelectedBackColor = System.Drawing.SystemColors.Control;
            this.parrotFlatMenuStrip1.SelectedTextColor = System.Drawing.SystemColors.Control;
            this.parrotFlatMenuStrip1.SeparatorColor = System.Drawing.SystemColors.Control;
            this.parrotFlatMenuStrip1.Size = new System.Drawing.Size(1435, 32);
            this.parrotFlatMenuStrip1.TabIndex = 4;
            this.parrotFlatMenuStrip1.Text = "parrotFlatMenuStrip1";
            this.parrotFlatMenuStrip1.TextColor = System.Drawing.Color.Black;
            // 
            // tsmiCurrentUserInfo
            // 
            this.tsmiCurrentUserInfo.ForeColor = System.Drawing.Color.Black;
            this.tsmiCurrentUserInfo.Image = global::DVLD.Properties.Resources.CurrentUserInfo;
            this.tsmiCurrentUserInfo.Name = "tsmiCurrentUserInfo";
            this.tsmiCurrentUserInfo.Size = new System.Drawing.Size(172, 28);
            this.tsmiCurrentUserInfo.Text = "Current User Info";
            this.tsmiCurrentUserInfo.Click += new System.EventHandler(this.tsmiCurrentUserInfo_Click);
            // 
            // tsmiChangePassword
            // 
            this.tsmiChangePassword.ForeColor = System.Drawing.Color.Black;
            this.tsmiChangePassword.Image = global::DVLD.Properties.Resources.password_lock;
            this.tsmiChangePassword.Name = "tsmiChangePassword";
            this.tsmiChangePassword.Size = new System.Drawing.Size(174, 28);
            this.tsmiChangePassword.Text = "Change Password";
            this.tsmiChangePassword.Click += new System.EventHandler(this.tsmiChangePassword_Click);
            // 
            // tsmiSignOut
            // 
            this.tsmiSignOut.ForeColor = System.Drawing.Color.Black;
            this.tsmiSignOut.Image = global::DVLD.Properties.Resources.SignOut;
            this.tsmiSignOut.Name = "tsmiSignOut";
            this.tsmiSignOut.Size = new System.Drawing.Size(109, 28);
            this.tsmiSignOut.Text = "Sign Out";
            this.tsmiSignOut.Click += new System.EventHandler(this.tsmiSignOut_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Applications.png");
            this.imageList1.Images.SetKeyName(1, "People.png");
            this.imageList1.Images.SetKeyName(2, "Drivers.png");
            this.imageList1.Images.SetKeyName(3, "AccountSettings.png");
            this.imageList1.Images.SetKeyName(4, "Users.png");
            // 
            // ilAccountSettingsTab
            // 
            this.ilAccountSettingsTab.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ilAccountSettingsTab.ImageStream")));
            this.ilAccountSettingsTab.TransparentColor = System.Drawing.Color.Transparent;
            this.ilAccountSettingsTab.Images.SetKeyName(0, "password-lock.png");
            this.ilAccountSettingsTab.Images.SetKeyName(1, "SignOut.png");
            this.ilAccountSettingsTab.Images.SetKeyName(2, "CurrentUserInfo.png");
            // 
            // controlBox
            // 
            this.controlBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.controlBox.CloseHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.controlBox.CloseHoverForeColor = System.Drawing.Color.White;
            this.controlBox.CloseNormalForeColor = System.Drawing.Color.Gray;
            this.controlBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.controlBox.DefaultLocation = ReaLTaiizor.Enum.Metro.LocationType.Normal;
            this.controlBox.DisabledForeColor = System.Drawing.Color.DimGray;
            this.controlBox.IsDerivedStyle = true;
            this.controlBox.Location = new System.Drawing.Point(1403, 4);
            this.controlBox.MaximizeBox = true;
            this.controlBox.MaximizeHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.controlBox.MaximizeHoverForeColor = System.Drawing.Color.Gray;
            this.controlBox.MaximizeNormalForeColor = System.Drawing.Color.Gray;
            this.controlBox.MinimizeBox = true;
            this.controlBox.MinimizeHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.controlBox.MinimizeHoverForeColor = System.Drawing.Color.Gray;
            this.controlBox.MinimizeNormalForeColor = System.Drawing.Color.Gray;
            this.controlBox.Name = "controlBox";
            this.controlBox.Size = new System.Drawing.Size(100, 25);
            this.controlBox.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            this.controlBox.StyleManager = null;
            this.controlBox.TabIndex = 2;
            this.controlBox.Text = "metroControlBox1";
            this.controlBox.ThemeAuthor = "Taiizor";
            this.controlBox.ThemeName = "MetroLight";
            // 
            // object_9c903ea1_ff20_477d_91c1_aed3109bc852
            // 
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.ColumnCount = 3;
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 39.67742F));
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.32258F));
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 1034F));
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.Location = new System.Drawing.Point(0, 200);
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.Name = "object_9c903ea1_ff20_477d_91c1_aed3109bc852";
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.RowCount = 1;
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.Size = new System.Drawing.Size(1345, 38);
            this.object_9c903ea1_ff20_477d_91c1_aed3109bc852.TabIndex = 6;
            // 
            // object_677e585d_e430_4a33_8b39_3bf3dd50f4a6
            // 
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.ColumnCount = 3;
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 39.67742F));
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.32258F));
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 1034F));
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.Location = new System.Drawing.Point(0, 200);
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.Name = "object_677e585d_e430_4a33_8b39_3bf3dd50f4a6";
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.RowCount = 1;
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.Size = new System.Drawing.Size(1345, 38);
            this.object_677e585d_e430_4a33_8b39_3bf3dd50f4a6.TabIndex = 6;
            // 
            // miniToolStrip
            // 
            this.miniToolStrip.AccessibleName = "New item selection";
            this.miniToolStrip.AccessibleRole = System.Windows.Forms.AccessibleRole.ComboBox;
            this.miniToolStrip.AutoSize = false;
            this.miniToolStrip.BackColor = System.Drawing.SystemColors.Control;
            this.miniToolStrip.Dock = System.Windows.Forms.DockStyle.None;
            this.miniToolStrip.Location = new System.Drawing.Point(656, 2);
            this.miniToolStrip.Name = "miniToolStrip";
            this.miniToolStrip.Size = new System.Drawing.Size(1429, 24);
            this.miniToolStrip.TabIndex = 1;
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.ForeColor = System.Drawing.Color.White;
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(122, 20);
            // 
            // pUserMenu
            // 
            this.pUserMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pUserMenu.BackgroundColor = System.Drawing.Color.White;
            this.pUserMenu.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.pUserMenu.BorderThickness = 1;
            this.pUserMenu.Controls.Add(this.panel1);
            this.pUserMenu.Controls.Add(this.lblSignOut);
            this.pUserMenu.Controls.Add(this.lblAccountSettings);
            this.pUserMenu.Controls.Add(this.lblUserName);
            this.pUserMenu.Controls.Add(this.lblNameOfUser);
            this.pUserMenu.Controls.Add(this.pbPersonPicture);
            this.pUserMenu.IsDerivedStyle = false;
            this.pUserMenu.Location = new System.Drawing.Point(1080, 40);
            this.pUserMenu.Name = "pUserMenu";
            this.pUserMenu.Size = new System.Drawing.Size(304, 192);
            this.pUserMenu.Style = ReaLTaiizor.Enum.Metro.Style.Custom;
            this.pUserMenu.StyleManager = null;
            this.pUserMenu.TabIndex = 2;
            this.pUserMenu.ThemeAuthor = "Taiizor";
            this.pUserMenu.ThemeName = "MetroLight";
            this.pUserMenu.Visible = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.panel1.Location = new System.Drawing.Point(0, 160);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(304, 32);
            this.panel1.TabIndex = 9;
            // 
            // lblSignOut
            // 
            this.lblSignOut.AutoSize = true;
            this.lblSignOut.BackColor = System.Drawing.Color.Transparent;
            this.lblSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblSignOut.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSignOut.ForeColor = System.Drawing.Color.Black;
            this.lblSignOut.Location = new System.Drawing.Point(232, 128);
            this.lblSignOut.Name = "lblSignOut";
            this.lblSignOut.Size = new System.Drawing.Size(58, 17);
            this.lblSignOut.TabIndex = 8;
            this.lblSignOut.Text = "Sign Out";
            this.lblSignOut.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSignOut.Click += new System.EventHandler(this.lblSignOut_Click);
            // 
            // lblAccountSettings
            // 
            this.lblAccountSettings.AutoSize = true;
            this.lblAccountSettings.BackColor = System.Drawing.Color.Transparent;
            this.lblAccountSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblAccountSettings.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccountSettings.ForeColor = System.Drawing.Color.Black;
            this.lblAccountSettings.Location = new System.Drawing.Point(16, 128);
            this.lblAccountSettings.Name = "lblAccountSettings";
            this.lblAccountSettings.Size = new System.Drawing.Size(104, 17);
            this.lblAccountSettings.TabIndex = 7;
            this.lblAccountSettings.Text = "Account Settings";
            this.lblAccountSettings.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAccountSettings.Click += new System.EventHandler(this.lblAccountSettings_Click);
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.BackColor = System.Drawing.Color.Transparent;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.Color.Black;
            this.lblUserName.Location = new System.Drawing.Point(120, 48);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(31, 17);
            this.lblUserName.TabIndex = 6;
            this.lblUserName.Text = "N/A";
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNameOfUser
            // 
            this.lblNameOfUser.AutoSize = true;
            this.lblNameOfUser.BackColor = System.Drawing.Color.Transparent;
            this.lblNameOfUser.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameOfUser.ForeColor = System.Drawing.Color.Black;
            this.lblNameOfUser.Location = new System.Drawing.Point(120, 24);
            this.lblNameOfUser.Name = "lblNameOfUser";
            this.lblNameOfUser.Size = new System.Drawing.Size(32, 17);
            this.lblNameOfUser.TabIndex = 5;
            this.lblNameOfUser.Text = "N/A";
            this.lblNameOfUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbPersonPicture
            // 
            this.pbPersonPicture.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbPersonPicture.ColorLeft = System.Drawing.Color.DodgerBlue;
            this.pbPersonPicture.ColorRight = System.Drawing.Color.DodgerBlue;
            this.pbPersonPicture.CompositingQualityType = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            this.pbPersonPicture.FilterAlpha = 200;
            this.pbPersonPicture.FilterEnabled = false;
            this.pbPersonPicture.Image = global::DVLD.Properties.Resources.currentUser;
            this.pbPersonPicture.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
            this.pbPersonPicture.IsElipse = true;
            this.pbPersonPicture.IsParallax = false;
            this.pbPersonPicture.Location = new System.Drawing.Point(16, 16);
            this.pbPersonPicture.Name = "pbPersonPicture";
            this.pbPersonPicture.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.pbPersonPicture.Size = new System.Drawing.Size(96, 96);
            this.pbPersonPicture.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.pbPersonPicture.TabIndex = 4;
            this.pbPersonPicture.Text = "parrotPictureBox2";
            this.pbPersonPicture.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // pbLoggedInUser
            // 
            this.pbLoggedInUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbLoggedInUser.ColorLeft = System.Drawing.Color.DodgerBlue;
            this.pbLoggedInUser.ColorRight = System.Drawing.Color.DodgerBlue;
            this.pbLoggedInUser.CompositingQualityType = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            this.pbLoggedInUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbLoggedInUser.FilterAlpha = 200;
            this.pbLoggedInUser.FilterEnabled = false;
            this.pbLoggedInUser.Image = global::DVLD.Properties.Resources.currentUser;
            this.pbLoggedInUser.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
            this.pbLoggedInUser.IsElipse = true;
            this.pbLoggedInUser.IsParallax = false;
            this.pbLoggedInUser.Location = new System.Drawing.Point(1360, 6);
            this.pbLoggedInUser.Name = "pbLoggedInUser";
            this.pbLoggedInUser.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.pbLoggedInUser.Size = new System.Drawing.Size(24, 24);
            this.pbLoggedInUser.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.pbLoggedInUser.TabIndex = 3;
            this.pbLoggedInUser.Text = "parrotPictureBox1";
            this.pbLoggedInUser.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            this.pbLoggedInUser.Click += new System.EventHandler(this.pbLoggedInUser_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1509, 797);
            this.ControlBox = false;
            this.Controls.Add(this.pbLoggedInUser);
            this.Controls.Add(this.pUserMenu);
            this.Controls.Add(this.materialDrawer1);
            this.Controls.Add(this.controlBox);
            this.Controls.Add(this.tcMain);
            this.DrawerIsOpen = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.miniToolStrip;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Driving Vehicle License Department";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMain_FormClosed);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.Shown += new System.EventHandler(this.frmMain_Shown);
            this.tcMain.ResumeLayout(false);
            this.ApplicationsTab.ResumeLayout(false);
            this.ApplicationsTab.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.AccountSettingsTab.ResumeLayout(false);
            this.AccountSettingsTab.PerformLayout();
            this.parrotFlatMenuStrip1.ResumeLayout(false);
            this.parrotFlatMenuStrip1.PerformLayout();
            this.pUserMenu.ResumeLayout(false);
            this.pUserMenu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.MaterialDrawer materialDrawer1;
        private System.Windows.Forms.ImageList imageList1;
        private ReaLTaiizor.Controls.MetroControlBox controlBox;
        private System.Windows.Forms.TableLayoutPanel object_9c903ea1_ff20_477d_91c1_aed3109bc852;
        private System.Windows.Forms.TableLayoutPanel object_677e585d_e430_4a33_8b39_3bf3dd50f4a6;
        private System.Windows.Forms.ImageList ilAccountSettingsTab;
        private ReaLTaiizor.Controls.MaterialTabControl tcMain;
        private System.Windows.Forms.TabPage ApplicationsTab;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tsmiDrivingLicenseServices;
        private System.Windows.Forms.ToolStripMenuItem tEs55ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsd55ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem teestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem renewDrivingLicenceToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem replacementForLostOrDamagedLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem releaseDetainedDrivingLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem retakeTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiManageApplications;
        private System.Windows.Forms.ToolStripMenuItem localDrivingLicenseApplicationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem internationalLicenseApplicationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiDetainLicenses;
        private System.Windows.Forms.ToolStripMenuItem test5ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem test5ToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem releaseDetainedLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiManageApplicationTypes;
        private System.Windows.Forms.ToolStripMenuItem tsmiManageTestTypes;
        private System.Windows.Forms.TabPage PeopleTab;
        private System.Windows.Forms.TabPage DriversTab;
        private System.Windows.Forms.TabPage UsersTab;
        private System.Windows.Forms.TabPage AccountSettingsTab;
        private System.Windows.Forms.MenuStrip miniToolStrip;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private ReaLTaiizor.Controls.ParrotFlatMenuStrip parrotFlatMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tsmiCurrentUserInfo;
        private System.Windows.Forms.ToolStripMenuItem tsmiChangePassword;
        private System.Windows.Forms.ToolStripMenuItem tsmiSignOut;
        private ReaLTaiizor.Controls.MetroPanel pUserMenu;
        private ReaLTaiizor.Controls.ParrotPictureBox pbLoggedInUser;
        private ReaLTaiizor.Controls.ParrotPictureBox pbPersonPicture;
        private System.Windows.Forms.Label lblNameOfUser;
        private System.Windows.Forms.Label lblAccountSettings;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblSignOut;
        private System.Windows.Forms.Panel panel1;
    }
}