namespace DVLD.Applications.ReplaceLostOrDamagedLicense
{
    partial class frmReplaceLostOrDamagedLicenseApplication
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
            this.btnIssueReplacement = new ReaLTaiizor.Controls.MaterialButton();
            this.btnCLose = new ReaLTaiizor.Controls.MaterialButton();
            this.lblShowNewLicensesInfo = new ReaLTaiizor.Controls.DungeonLinkLabel();
            this.thunderGroupBox1 = new ReaLTaiizor.Controls.ThunderGroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblCreatedByUser = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblOldLicenseID = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.lblReplacedLicenseID = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lblApplicationFees = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblApplicationDate = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblLRApplicationID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblShowLicenseHistory = new ReaLTaiizor.Controls.DungeonLinkLabel();
            this.lblTitle = new ReaLTaiizor.Controls.BigLabel();
            this.gbReplacementFor = new ReaLTaiizor.Controls.ThunderGroupBox();
            this.rbLostLicense = new ReaLTaiizor.Controls.MaterialRadioButton();
            this.rbDamagedLicense = new ReaLTaiizor.Controls.MaterialRadioButton();
            this.ctrlDriverLicenseInfoWithFilter1 = new DVLD.Licenses.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter();
            this.thunderGroupBox1.SuspendLayout();
            this.gbReplacementFor.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnIssueReplacement
            // 
            this.btnIssueReplacement.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIssueReplacement.AutoSize = false;
            this.btnIssueReplacement.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnIssueReplacement.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIssueReplacement.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnIssueReplacement.Depth = 0;
            this.btnIssueReplacement.Enabled = false;
            this.btnIssueReplacement.HighEmphasis = true;
            this.btnIssueReplacement.Icon = global::DVLD.Properties.Resources.save;
            this.btnIssueReplacement.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btnIssueReplacement.Location = new System.Drawing.Point(672, 832);
            this.btnIssueReplacement.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnIssueReplacement.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnIssueReplacement.Name = "btnIssueReplacement";
            this.btnIssueReplacement.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnIssueReplacement.Size = new System.Drawing.Size(198, 36);
            this.btnIssueReplacement.TabIndex = 38;
            this.btnIssueReplacement.Text = "Issue Replacement";
            this.btnIssueReplacement.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnIssueReplacement.UseAccentColor = false;
            this.btnIssueReplacement.UseVisualStyleBackColor = true;
            this.btnIssueReplacement.Click += new System.EventHandler(this.btnIssueReplacement_Click);
            // 
            // btnCLose
            // 
            this.btnCLose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCLose.AutoSize = false;
            this.btnCLose.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCLose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCLose.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCLose.Depth = 0;
            this.btnCLose.HighEmphasis = true;
            this.btnCLose.Icon = global::DVLD.Properties.Resources.circle_xmark;
            this.btnCLose.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btnCLose.Location = new System.Drawing.Point(552, 832);
            this.btnCLose.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCLose.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnCLose.Name = "btnCLose";
            this.btnCLose.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCLose.Size = new System.Drawing.Size(110, 36);
            this.btnCLose.TabIndex = 37;
            this.btnCLose.Text = "Close";
            this.btnCLose.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCLose.UseAccentColor = false;
            this.btnCLose.UseVisualStyleBackColor = true;
            this.btnCLose.Click += new System.EventHandler(this.btnCLose_Click);
            // 
            // lblShowNewLicensesInfo
            // 
            this.lblShowNewLicensesInfo.ActiveLinkColor = System.Drawing.SystemColors.MenuHighlight;
            this.lblShowNewLicensesInfo.AutoSize = true;
            this.lblShowNewLicensesInfo.BackColor = System.Drawing.SystemColors.Control;
            this.lblShowNewLicensesInfo.Enabled = false;
            this.lblShowNewLicensesInfo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblShowNewLicensesInfo.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.lblShowNewLicensesInfo.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblShowNewLicensesInfo.Location = new System.Drawing.Point(200, 832);
            this.lblShowNewLicensesInfo.Name = "lblShowNewLicensesInfo";
            this.lblShowNewLicensesInfo.Size = new System.Drawing.Size(167, 20);
            this.lblShowNewLicensesInfo.TabIndex = 36;
            this.lblShowNewLicensesInfo.TabStop = true;
            this.lblShowNewLicensesInfo.Text = "Show New Licenses Info";
            this.lblShowNewLicensesInfo.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblShowNewLicensesInfo.Click += new System.EventHandler(this.lblShowNewLicensesInfo_Click);
            // 
            // thunderGroupBox1
            // 
            this.thunderGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.thunderGroupBox1.BodyColorA = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.thunderGroupBox1.BodyColorB = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.thunderGroupBox1.BodyColorC = System.Drawing.Color.White;
            this.thunderGroupBox1.BodyColorD = System.Drawing.Color.White;
            this.thunderGroupBox1.Controls.Add(this.label2);
            this.thunderGroupBox1.Controls.Add(this.lblCreatedByUser);
            this.thunderGroupBox1.Controls.Add(this.label5);
            this.thunderGroupBox1.Controls.Add(this.lblOldLicenseID);
            this.thunderGroupBox1.Controls.Add(this.label13);
            this.thunderGroupBox1.Controls.Add(this.lblReplacedLicenseID);
            this.thunderGroupBox1.Controls.Add(this.label15);
            this.thunderGroupBox1.Controls.Add(this.lblApplicationFees);
            this.thunderGroupBox1.Controls.Add(this.label7);
            this.thunderGroupBox1.Controls.Add(this.lblApplicationDate);
            this.thunderGroupBox1.Controls.Add(this.label4);
            this.thunderGroupBox1.Controls.Add(this.lblLRApplicationID);
            this.thunderGroupBox1.Controls.Add(this.label1);
            this.thunderGroupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.thunderGroupBox1.ForeColor = System.Drawing.SystemColors.Control;
            this.thunderGroupBox1.Location = new System.Drawing.Point(24, 656);
            this.thunderGroupBox1.Name = "thunderGroupBox1";
            this.thunderGroupBox1.Size = new System.Drawing.Size(848, 160);
            this.thunderGroupBox1.TabIndex = 34;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(16, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(262, 17);
            this.label2.TabIndex = 44;
            this.label2.Text = "Application Info for License Replacement";
            // 
            // lblCreatedByUser
            // 
            this.lblCreatedByUser.AutoSize = true;
            this.lblCreatedByUser.BackColor = System.Drawing.Color.White;
            this.lblCreatedByUser.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreatedByUser.ForeColor = System.Drawing.Color.Black;
            this.lblCreatedByUser.Location = new System.Drawing.Point(616, 112);
            this.lblCreatedByUser.Name = "lblCreatedByUser";
            this.lblCreatedByUser.Size = new System.Drawing.Size(38, 21);
            this.lblCreatedByUser.TabIndex = 37;
            this.lblCreatedByUser.Text = "N/A";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(514, 112);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 21);
            this.label5.TabIndex = 36;
            this.label5.Text = "Created By:";
            // 
            // lblOldLicenseID
            // 
            this.lblOldLicenseID.AutoSize = true;
            this.lblOldLicenseID.BackColor = System.Drawing.Color.White;
            this.lblOldLicenseID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOldLicenseID.ForeColor = System.Drawing.Color.Black;
            this.lblOldLicenseID.Location = new System.Drawing.Point(616, 80);
            this.lblOldLicenseID.Name = "lblOldLicenseID";
            this.lblOldLicenseID.Size = new System.Drawing.Size(38, 21);
            this.lblOldLicenseID.TabIndex = 33;
            this.lblOldLicenseID.Text = "N/A";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.White;
            this.label13.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(490, 80);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(118, 21);
            this.label13.TabIndex = 32;
            this.label13.Text = "Old License ID:";
            // 
            // lblReplacedLicenseID
            // 
            this.lblReplacedLicenseID.AutoSize = true;
            this.lblReplacedLicenseID.BackColor = System.Drawing.Color.White;
            this.lblReplacedLicenseID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReplacedLicenseID.ForeColor = System.Drawing.Color.Black;
            this.lblReplacedLicenseID.Location = new System.Drawing.Point(616, 48);
            this.lblReplacedLicenseID.Name = "lblReplacedLicenseID";
            this.lblReplacedLicenseID.Size = new System.Drawing.Size(38, 21);
            this.lblReplacedLicenseID.TabIndex = 31;
            this.lblReplacedLicenseID.Text = "N/A";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.White;
            this.label15.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Location = new System.Drawing.Point(448, 48);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(160, 21);
            this.label15.TabIndex = 30;
            this.label15.Text = "Replaced License ID:";
            // 
            // lblApplicationFees
            // 
            this.lblApplicationFees.AutoSize = true;
            this.lblApplicationFees.BackColor = System.Drawing.Color.White;
            this.lblApplicationFees.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationFees.ForeColor = System.Drawing.Color.Black;
            this.lblApplicationFees.Location = new System.Drawing.Point(176, 112);
            this.lblApplicationFees.Name = "lblApplicationFees";
            this.lblApplicationFees.Size = new System.Drawing.Size(38, 21);
            this.lblApplicationFees.TabIndex = 29;
            this.lblApplicationFees.Text = "N/A";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.White;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(28, 112);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(135, 21);
            this.label7.TabIndex = 28;
            this.label7.Text = "Application Fees:";
            // 
            // lblApplicationDate
            // 
            this.lblApplicationDate.AutoSize = true;
            this.lblApplicationDate.BackColor = System.Drawing.Color.White;
            this.lblApplicationDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationDate.ForeColor = System.Drawing.Color.Black;
            this.lblApplicationDate.Location = new System.Drawing.Point(176, 80);
            this.lblApplicationDate.Name = "lblApplicationDate";
            this.lblApplicationDate.Size = new System.Drawing.Size(38, 21);
            this.lblApplicationDate.TabIndex = 25;
            this.lblApplicationDate.Text = "N/A";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(27, 80);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 21);
            this.label4.TabIndex = 24;
            this.label4.Text = "Application Date:";
            // 
            // lblLRApplicationID
            // 
            this.lblLRApplicationID.AutoSize = true;
            this.lblLRApplicationID.BackColor = System.Drawing.Color.White;
            this.lblLRApplicationID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLRApplicationID.ForeColor = System.Drawing.Color.Black;
            this.lblLRApplicationID.Location = new System.Drawing.Point(176, 48);
            this.lblLRApplicationID.Name = "lblLRApplicationID";
            this.lblLRApplicationID.Size = new System.Drawing.Size(38, 21);
            this.lblLRApplicationID.TabIndex = 1;
            this.lblLRApplicationID.Text = "N/A";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(24, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "L.R.Application ID:";
            // 
            // lblShowLicenseHistory
            // 
            this.lblShowLicenseHistory.ActiveLinkColor = System.Drawing.SystemColors.MenuHighlight;
            this.lblShowLicenseHistory.AutoSize = true;
            this.lblShowLicenseHistory.BackColor = System.Drawing.SystemColors.Control;
            this.lblShowLicenseHistory.Enabled = false;
            this.lblShowLicenseHistory.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblShowLicenseHistory.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.lblShowLicenseHistory.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblShowLicenseHistory.Location = new System.Drawing.Point(24, 832);
            this.lblShowLicenseHistory.Name = "lblShowLicenseHistory";
            this.lblShowLicenseHistory.Size = new System.Drawing.Size(154, 20);
            this.lblShowLicenseHistory.TabIndex = 35;
            this.lblShowLicenseHistory.TabStop = true;
            this.lblShowLicenseHistory.Text = "Show Licenses History";
            this.lblShowLicenseHistory.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblShowLicenseHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblShowLicenseHistory_LinkClicked);
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 24.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblTitle.Location = new System.Drawing.Point(43, 40);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(810, 48);
            this.lblTitle.TabIndex = 32;
            this.lblTitle.Text = "Replace Lost Or Damaged License Application";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbReplacementFor
            // 
            this.gbReplacementFor.BackColor = System.Drawing.Color.White;
            this.gbReplacementFor.BodyColorA = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.gbReplacementFor.BodyColorB = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.gbReplacementFor.BodyColorC = System.Drawing.Color.White;
            this.gbReplacementFor.BodyColorD = System.Drawing.Color.White;
            this.gbReplacementFor.Controls.Add(this.rbLostLicense);
            this.gbReplacementFor.Controls.Add(this.rbDamagedLicense);
            this.gbReplacementFor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.gbReplacementFor.ForeColor = System.Drawing.SystemColors.Control;
            this.gbReplacementFor.Location = new System.Drawing.Point(24, 560);
            this.gbReplacementFor.Name = "gbReplacementFor";
            this.gbReplacementFor.Size = new System.Drawing.Size(848, 80);
            this.gbReplacementFor.TabIndex = 44;
            this.gbReplacementFor.Text = "Replacement For";
            // 
            // rbLostLicense
            // 
            this.rbLostLicense.AutoSize = true;
            this.rbLostLicense.BackColor = System.Drawing.Color.White;
            this.rbLostLicense.Depth = 0;
            this.rbLostLicense.Location = new System.Drawing.Point(256, 32);
            this.rbLostLicense.Margin = new System.Windows.Forms.Padding(0);
            this.rbLostLicense.MouseLocation = new System.Drawing.Point(-1, -1);
            this.rbLostLicense.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.rbLostLicense.Name = "rbLostLicense";
            this.rbLostLicense.Ripple = true;
            this.rbLostLicense.Size = new System.Drawing.Size(124, 37);
            this.rbLostLicense.TabIndex = 33;
            this.rbLostLicense.TabStop = true;
            this.rbLostLicense.Text = "Lost License";
            this.rbLostLicense.UseAccentColor = false;
            this.rbLostLicense.UseVisualStyleBackColor = false;
            this.rbLostLicense.CheckedChanged += new System.EventHandler(this.rbLostLicense_CheckedChanged);
            // 
            // rbDamagedLicense
            // 
            this.rbDamagedLicense.AutoSize = true;
            this.rbDamagedLicense.BackColor = System.Drawing.Color.White;
            this.rbDamagedLicense.Depth = 0;
            this.rbDamagedLicense.Location = new System.Drawing.Point(24, 32);
            this.rbDamagedLicense.Margin = new System.Windows.Forms.Padding(0);
            this.rbDamagedLicense.MouseLocation = new System.Drawing.Point(-1, -1);
            this.rbDamagedLicense.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.rbDamagedLicense.Name = "rbDamagedLicense";
            this.rbDamagedLicense.Ripple = true;
            this.rbDamagedLicense.Size = new System.Drawing.Size(162, 37);
            this.rbDamagedLicense.TabIndex = 32;
            this.rbDamagedLicense.TabStop = true;
            this.rbDamagedLicense.Text = "Damaged License";
            this.rbDamagedLicense.UseAccentColor = false;
            this.rbDamagedLicense.UseVisualStyleBackColor = false;
            this.rbDamagedLicense.CheckedChanged += new System.EventHandler(this.rbDamagedLicense_CheckedChanged);
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            this.ctrlDriverLicenseInfoWithFilter1.FilterEnabled = true;
            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(24, 104);
            this.ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            this.ctrlDriverLicenseInfoWithFilter1.Size = new System.Drawing.Size(848, 440);
            this.ctrlDriverLicenseInfoWithFilter1.TabIndex = 33;
            this.ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += new System.Action<int>(this.ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected);
            // 
            // frmReplaceLostOrDamagedLicenseApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(896, 884);
            this.Controls.Add(this.gbReplacementFor);
            this.Controls.Add(this.btnIssueReplacement);
            this.Controls.Add(this.btnCLose);
            this.Controls.Add(this.lblShowNewLicensesInfo);
            this.Controls.Add(this.thunderGroupBox1);
            this.Controls.Add(this.ctrlDriverLicenseInfoWithFilter1);
            this.Controls.Add(this.lblShowLicenseHistory);
            this.Controls.Add(this.lblTitle);
            this.FormStyle = ReaLTaiizor.Enum.Material.FormStyles.ActionBar_None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReplaceLostOrDamagedLicenseApplication";
            this.Padding = new System.Windows.Forms.Padding(3, 24, 3, 3);
            this.ShowInTaskbar = false;
            this.Sizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Replace Lost Or Damaged License Application";
            this.Activated += new System.EventHandler(this.frmReplaceLostOrDamagedLicenseApplication_Activated);
            this.Load += new System.EventHandler(this.frmReplaceLostOrDamagedLicenseApplication_Load);
            this.thunderGroupBox1.ResumeLayout(false);
            this.thunderGroupBox1.PerformLayout();
            this.gbReplacementFor.ResumeLayout(false);
            this.gbReplacementFor.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ReaLTaiizor.Controls.MaterialButton btnIssueReplacement;
        private ReaLTaiizor.Controls.MaterialButton btnCLose;
        private ReaLTaiizor.Controls.DungeonLinkLabel lblShowNewLicensesInfo;
        private ReaLTaiizor.Controls.ThunderGroupBox thunderGroupBox1;
        private System.Windows.Forms.Label lblCreatedByUser;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblOldLicenseID;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblReplacedLicenseID;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lblApplicationFees;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblApplicationDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblLRApplicationID;
        private System.Windows.Forms.Label label1;
        private Licenses.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private ReaLTaiizor.Controls.DungeonLinkLabel lblShowLicenseHistory;
        private ReaLTaiizor.Controls.BigLabel lblTitle;
        private ReaLTaiizor.Controls.ThunderGroupBox gbReplacementFor;
        private ReaLTaiizor.Controls.MaterialRadioButton rbDamagedLicense;
        private ReaLTaiizor.Controls.MaterialRadioButton rbLostLicense;
        private System.Windows.Forms.Label label2;
    }
}