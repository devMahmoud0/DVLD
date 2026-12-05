namespace DVLD.Tests.Controls
{
    partial class ctrlScheduleTest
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbScheduleTest = new ReaLTaiizor.Controls.ThunderGroupBox();
            this.lblUserMessage = new System.Windows.Forms.Label();
            this.lblTestType = new System.Windows.Forms.Label();
            this.pbTestType = new System.Windows.Forms.PictureBox();
            this.dtDate = new ReaLTaiizor.Controls.PoisonDateTime();
            this.lblFees = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label55 = new System.Windows.Forms.Label();
            this.lblTrial = new System.Windows.Forms.Label();
            this.label666 = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblDrivingClass = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDLApplicationID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gbRetakeTestInfo = new ReaLTaiizor.Controls.ThunderGroupBox();
            this.lblTotalFees = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblRTestAppID = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.lblRAppFees = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.btnSave = new ReaLTaiizor.Controls.MaterialButton();
            this.gbScheduleTest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTestType)).BeginInit();
            this.gbRetakeTestInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbScheduleTest
            // 
            this.gbScheduleTest.BackColor = System.Drawing.Color.Transparent;
            this.gbScheduleTest.BodyColorA = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.gbScheduleTest.BodyColorB = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.gbScheduleTest.BodyColorC = System.Drawing.Color.White;
            this.gbScheduleTest.BodyColorD = System.Drawing.Color.White;
            this.gbScheduleTest.Controls.Add(this.lblUserMessage);
            this.gbScheduleTest.Controls.Add(this.lblTestType);
            this.gbScheduleTest.Controls.Add(this.pbTestType);
            this.gbScheduleTest.Controls.Add(this.dtDate);
            this.gbScheduleTest.Controls.Add(this.lblFees);
            this.gbScheduleTest.Controls.Add(this.label7);
            this.gbScheduleTest.Controls.Add(this.label55);
            this.gbScheduleTest.Controls.Add(this.lblTrial);
            this.gbScheduleTest.Controls.Add(this.label666);
            this.gbScheduleTest.Controls.Add(this.lblName);
            this.gbScheduleTest.Controls.Add(this.label4);
            this.gbScheduleTest.Controls.Add(this.lblDrivingClass);
            this.gbScheduleTest.Controls.Add(this.label3);
            this.gbScheduleTest.Controls.Add(this.lblDLApplicationID);
            this.gbScheduleTest.Controls.Add(this.label1);
            this.gbScheduleTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.gbScheduleTest.ForeColor = System.Drawing.Color.White;
            this.gbScheduleTest.Location = new System.Drawing.Point(0, 0);
            this.gbScheduleTest.Name = "gbScheduleTest";
            this.gbScheduleTest.Size = new System.Drawing.Size(560, 296);
            this.gbScheduleTest.TabIndex = 3;
            this.gbScheduleTest.Text = "Schedule Test";
            // 
            // lblUserMessage
            // 
            this.lblUserMessage.BackColor = System.Drawing.Color.White;
            this.lblUserMessage.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserMessage.ForeColor = System.Drawing.Color.Red;
            this.lblUserMessage.Location = new System.Drawing.Point(24, 240);
            this.lblUserMessage.Name = "lblUserMessage";
            this.lblUserMessage.Size = new System.Drawing.Size(512, 48);
            this.lblUserMessage.TabIndex = 49;
            this.lblUserMessage.Text = "Person Already have an active appointment for this test";
            this.lblUserMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTestType
            // 
            this.lblTestType.BackColor = System.Drawing.Color.White;
            this.lblTestType.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblTestType.ForeColor = System.Drawing.Color.Black;
            this.lblTestType.Location = new System.Drawing.Point(376, 40);
            this.lblTestType.Name = "lblTestType";
            this.lblTestType.Size = new System.Drawing.Size(160, 21);
            this.lblTestType.TabIndex = 48;
            this.lblTestType.Text = "Vision Test";
            this.lblTestType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbTestType
            // 
            this.pbTestType.BackColor = System.Drawing.Color.White;
            this.pbTestType.Image = global::DVLD.Properties.Resources.vision;
            this.pbTestType.Location = new System.Drawing.Point(376, 72);
            this.pbTestType.Name = "pbTestType";
            this.pbTestType.Size = new System.Drawing.Size(156, 156);
            this.pbTestType.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbTestType.TabIndex = 47;
            this.pbTestType.TabStop = false;
            // 
            // dtDate
            // 
            this.dtDate.FontSize = ReaLTaiizor.Extension.Poison.PoisonDateTimeSize.Medium;
            this.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtDate.Location = new System.Drawing.Point(128, 174);
            this.dtDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtDate.Name = "dtDate";
            this.dtDate.Size = new System.Drawing.Size(160, 29);
            this.dtDate.TabIndex = 46;
            // 
            // lblFees
            // 
            this.lblFees.AutoSize = true;
            this.lblFees.BackColor = System.Drawing.Color.White;
            this.lblFees.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFees.ForeColor = System.Drawing.Color.Black;
            this.lblFees.Location = new System.Drawing.Point(128, 208);
            this.lblFees.Name = "lblFees";
            this.lblFees.Size = new System.Drawing.Size(38, 21);
            this.lblFees.TabIndex = 11;
            this.lblFees.Text = "N/A";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.White;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(68, 208);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 21);
            this.label7.TabIndex = 10;
            this.label7.Text = "Fees:";
            // 
            // label55
            // 
            this.label55.AutoSize = true;
            this.label55.BackColor = System.Drawing.Color.White;
            this.label55.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label55.ForeColor = System.Drawing.Color.Black;
            this.label55.Location = new System.Drawing.Point(67, 176);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(48, 21);
            this.label55.TabIndex = 8;
            this.label55.Text = "Date:";
            // 
            // lblTrial
            // 
            this.lblTrial.AutoSize = true;
            this.lblTrial.BackColor = System.Drawing.Color.White;
            this.lblTrial.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrial.ForeColor = System.Drawing.Color.Black;
            this.lblTrial.Location = new System.Drawing.Point(128, 144);
            this.lblTrial.Name = "lblTrial";
            this.lblTrial.Size = new System.Drawing.Size(38, 21);
            this.lblTrial.TabIndex = 7;
            this.lblTrial.Text = "N/A";
            // 
            // label666
            // 
            this.label666.AutoSize = true;
            this.label666.BackColor = System.Drawing.Color.White;
            this.label666.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label666.ForeColor = System.Drawing.Color.Black;
            this.label666.Location = new System.Drawing.Point(71, 144);
            this.label666.Name = "label666";
            this.label666.Size = new System.Drawing.Size(44, 21);
            this.label666.TabIndex = 6;
            this.label666.Text = "Trial:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.White;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.Black;
            this.lblName.Location = new System.Drawing.Point(128, 112);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(38, 21);
            this.lblName.TabIndex = 5;
            this.lblName.Text = "N/A";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(58, 112);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 21);
            this.label4.TabIndex = 4;
            this.label4.Text = "Name:";
            // 
            // lblDrivingClass
            // 
            this.lblDrivingClass.AutoSize = true;
            this.lblDrivingClass.BackColor = System.Drawing.Color.White;
            this.lblDrivingClass.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDrivingClass.ForeColor = System.Drawing.Color.Black;
            this.lblDrivingClass.Location = new System.Drawing.Point(128, 80);
            this.lblDrivingClass.Name = "lblDrivingClass";
            this.lblDrivingClass.Size = new System.Drawing.Size(38, 21);
            this.lblDrivingClass.TabIndex = 3;
            this.lblDrivingClass.Text = "N/A";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(47, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "D. Class:";
            // 
            // lblDLApplicationID
            // 
            this.lblDLApplicationID.AutoSize = true;
            this.lblDLApplicationID.BackColor = System.Drawing.Color.White;
            this.lblDLApplicationID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDLApplicationID.ForeColor = System.Drawing.Color.Black;
            this.lblDLApplicationID.Location = new System.Drawing.Point(128, 48);
            this.lblDLApplicationID.Name = "lblDLApplicationID";
            this.lblDLApplicationID.Size = new System.Drawing.Size(38, 21);
            this.lblDLApplicationID.TabIndex = 1;
            this.lblDLApplicationID.Text = "N/A";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(24, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "D.L.App.ID:";
            // 
            // gbRetakeTestInfo
            // 
            this.gbRetakeTestInfo.BackColor = System.Drawing.Color.Transparent;
            this.gbRetakeTestInfo.BodyColorA = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.gbRetakeTestInfo.BodyColorB = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.gbRetakeTestInfo.BodyColorC = System.Drawing.Color.White;
            this.gbRetakeTestInfo.BodyColorD = System.Drawing.Color.White;
            this.gbRetakeTestInfo.Controls.Add(this.lblTotalFees);
            this.gbRetakeTestInfo.Controls.Add(this.label12);
            this.gbRetakeTestInfo.Controls.Add(this.lblRTestAppID);
            this.gbRetakeTestInfo.Controls.Add(this.label14);
            this.gbRetakeTestInfo.Controls.Add(this.lblRAppFees);
            this.gbRetakeTestInfo.Controls.Add(this.label16);
            this.gbRetakeTestInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.gbRetakeTestInfo.ForeColor = System.Drawing.Color.White;
            this.gbRetakeTestInfo.Location = new System.Drawing.Point(0, 344);
            this.gbRetakeTestInfo.Name = "gbRetakeTestInfo";
            this.gbRetakeTestInfo.Size = new System.Drawing.Size(560, 160);
            this.gbRetakeTestInfo.TabIndex = 12;
            this.gbRetakeTestInfo.Text = "Retake Test Info";
            // 
            // lblTotalFees
            // 
            this.lblTotalFees.AutoSize = true;
            this.lblTotalFees.BackColor = System.Drawing.Color.White;
            this.lblTotalFees.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalFees.ForeColor = System.Drawing.Color.Black;
            this.lblTotalFees.Location = new System.Drawing.Point(128, 112);
            this.lblTotalFees.Name = "lblTotalFees";
            this.lblTotalFees.Size = new System.Drawing.Size(38, 21);
            this.lblTotalFees.TabIndex = 5;
            this.lblTotalFees.Text = "N/A";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.White;
            this.label12.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(34, 112);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(86, 21);
            this.label12.TabIndex = 4;
            this.label12.Text = "Total Fees:";
            // 
            // lblRTestAppID
            // 
            this.lblRTestAppID.AutoSize = true;
            this.lblRTestAppID.BackColor = System.Drawing.Color.White;
            this.lblRTestAppID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRTestAppID.ForeColor = System.Drawing.Color.Black;
            this.lblRTestAppID.Location = new System.Drawing.Point(128, 80);
            this.lblRTestAppID.Name = "lblRTestAppID";
            this.lblRTestAppID.Size = new System.Drawing.Size(38, 21);
            this.lblRTestAppID.TabIndex = 3;
            this.lblRTestAppID.Text = "N/A";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.White;
            this.label14.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(12, 80);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(108, 21);
            this.label14.TabIndex = 2;
            this.label14.Text = "R.Test.App.ID";
            // 
            // lblRAppFees
            // 
            this.lblRAppFees.AutoSize = true;
            this.lblRAppFees.BackColor = System.Drawing.Color.White;
            this.lblRAppFees.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRAppFees.ForeColor = System.Drawing.Color.Black;
            this.lblRAppFees.Location = new System.Drawing.Point(128, 48);
            this.lblRAppFees.Name = "lblRAppFees";
            this.lblRAppFees.Size = new System.Drawing.Size(38, 21);
            this.lblRAppFees.TabIndex = 1;
            this.lblRAppFees.Text = "N/A";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.White;
            this.label16.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.Black;
            this.label16.Location = new System.Drawing.Point(24, 48);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(96, 21);
            this.label16.TabIndex = 0;
            this.label16.Text = "R.App.Fees:";
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.AutoSize = false;
            this.btnSave.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnSave.Depth = 0;
            this.btnSave.HighEmphasis = true;
            this.btnSave.Icon = global::DVLD.Properties.Resources.save;
            this.btnSave.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btnSave.Location = new System.Drawing.Point(454, 520);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnSave.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnSave.Name = "btnSave";
            this.btnSave.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnSave.Size = new System.Drawing.Size(104, 36);
            this.btnSave.TabIndex = 55;
            this.btnSave.Text = "Save";
            this.btnSave.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnSave.UseAccentColor = false;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // ctrlScheduleTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.gbRetakeTestInfo);
            this.Controls.Add(this.gbScheduleTest);
            this.Name = "ctrlScheduleTest";
            this.Size = new System.Drawing.Size(560, 571);
            this.gbScheduleTest.ResumeLayout(false);
            this.gbScheduleTest.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbTestType)).EndInit();
            this.gbRetakeTestInfo.ResumeLayout(false);
            this.gbRetakeTestInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.ThunderGroupBox gbScheduleTest;
        private System.Windows.Forms.Label lblFees;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label55;
        private System.Windows.Forms.Label lblTrial;
        private System.Windows.Forms.Label label666;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblDrivingClass;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblDLApplicationID;
        private System.Windows.Forms.Label label1;
        private ReaLTaiizor.Controls.ThunderGroupBox gbRetakeTestInfo;
        private System.Windows.Forms.Label lblTotalFees;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblRTestAppID;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lblRAppFees;
        private System.Windows.Forms.Label label16;
        private ReaLTaiizor.Controls.PoisonDateTime dtDate;
        private ReaLTaiizor.Controls.MaterialButton btnSave;
        private System.Windows.Forms.Label lblTestType;
        private System.Windows.Forms.PictureBox pbTestType;
        private System.Windows.Forms.Label lblUserMessage;
    }
}
