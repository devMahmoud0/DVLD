namespace DVLD.Licenses.Local_Licenses.Controls
{
    partial class ctrlDriverLicenseInfoWithFilter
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
            this.ctrlDriverLicenseInfo1 = new DVLD.Licenses.Local_Licenses.Controls.ctrlDriverLicenseInfo();
            this.gbFind = new ReaLTaiizor.Controls.ThunderGroupBox();
            this.btnFind = new ReaLTaiizor.Controls.MaterialButton();
            this.txtLicenseID = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbFind.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctrlDriverLicenseInfo1
            // 
            this.ctrlDriverLicenseInfo1.Location = new System.Drawing.Point(0, 120);
            this.ctrlDriverLicenseInfo1.Name = "ctrlDriverLicenseInfo1";
            this.ctrlDriverLicenseInfo1.Size = new System.Drawing.Size(848, 320);
            this.ctrlDriverLicenseInfo1.TabIndex = 0;
            // 
            // gbFind
            // 
            this.gbFind.BackColor = System.Drawing.Color.Transparent;
            this.gbFind.BodyColorA = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.gbFind.BodyColorB = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.gbFind.BodyColorC = System.Drawing.Color.White;
            this.gbFind.BodyColorD = System.Drawing.Color.White;
            this.gbFind.Controls.Add(this.btnFind);
            this.gbFind.Controls.Add(this.txtLicenseID);
            this.gbFind.Controls.Add(this.label1);
            this.gbFind.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.gbFind.ForeColor = System.Drawing.SystemColors.Control;
            this.gbFind.Location = new System.Drawing.Point(0, 0);
            this.gbFind.Name = "gbFind";
            this.gbFind.Size = new System.Drawing.Size(848, 104);
            this.gbFind.TabIndex = 4;
            this.gbFind.Text = "Find License";
            // 
            // btnFind
            // 
            this.btnFind.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFind.AutoSize = false;
            this.btnFind.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnFind.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFind.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnFind.Depth = 0;
            this.btnFind.HighEmphasis = true;
            this.btnFind.Icon = global::DVLD.Properties.Resources.find;
            this.btnFind.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btnFind.Location = new System.Drawing.Point(704, 44);
            this.btnFind.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnFind.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnFind.Name = "btnFind";
            this.btnFind.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnFind.Size = new System.Drawing.Size(112, 36);
            this.btnFind.TabIndex = 12;
            this.btnFind.Text = "Find";
            this.btnFind.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnFind.UseAccentColor = false;
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // txtLicenseID
            // 
            this.txtLicenseID.AllowPromptAsInput = true;
            this.txtLicenseID.AnimateReadOnly = false;
            this.txtLicenseID.AsciiOnly = false;
            this.txtLicenseID.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtLicenseID.BeepOnError = false;
            this.txtLicenseID.CutCopyMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtLicenseID.Depth = 0;
            this.txtLicenseID.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtLicenseID.HidePromptOnLeave = false;
            this.txtLicenseID.HideSelection = true;
            this.txtLicenseID.Hint = "Type to search";
            this.txtLicenseID.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Default;
            this.txtLicenseID.LeadingIcon = null;
            this.txtLicenseID.Location = new System.Drawing.Point(120, 44);
            this.txtLicenseID.Mask = "";
            this.txtLicenseID.MaxLength = 32767;
            this.txtLicenseID.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.txtLicenseID.Name = "txtLicenseID";
            this.txtLicenseID.PasswordChar = '\0';
            this.txtLicenseID.PrefixSuffixText = null;
            this.txtLicenseID.PromptChar = '_';
            this.txtLicenseID.ReadOnly = false;
            this.txtLicenseID.RejectInputOnFirstFailure = false;
            this.txtLicenseID.ResetOnPrompt = true;
            this.txtLicenseID.ResetOnSpace = true;
            this.txtLicenseID.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtLicenseID.SelectedText = "";
            this.txtLicenseID.SelectionLength = 0;
            this.txtLicenseID.SelectionStart = 0;
            this.txtLicenseID.ShortcutsEnabled = true;
            this.txtLicenseID.ShowAssistiveText = true;
            this.txtLicenseID.Size = new System.Drawing.Size(568, 52);
            this.txtLicenseID.SkipLiterals = true;
            this.txtLicenseID.TabIndex = 9;
            this.txtLicenseID.TabStop = false;
            this.txtLicenseID.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtLicenseID.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtLicenseID.TrailingIcon = null;
            this.txtLicenseID.UseSystemPasswordChar = false;
            this.txtLicenseID.UseTallSize = false;
            this.txtLicenseID.ValidatingType = null;
            this.txtLicenseID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLicenseID_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(24, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "License ID:";
            // 
            // ctrlDriverLicenseInfoWithFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gbFind);
            this.Controls.Add(this.ctrlDriverLicenseInfo1);
            this.Name = "ctrlDriverLicenseInfoWithFilter";
            this.Size = new System.Drawing.Size(848, 440);
            this.gbFind.ResumeLayout(false);
            this.gbFind.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlDriverLicenseInfo ctrlDriverLicenseInfo1;
        private ReaLTaiizor.Controls.ThunderGroupBox gbFind;
        private ReaLTaiizor.Controls.MaterialButton btnFind;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtLicenseID;
        private System.Windows.Forms.Label label1;
    }
}
