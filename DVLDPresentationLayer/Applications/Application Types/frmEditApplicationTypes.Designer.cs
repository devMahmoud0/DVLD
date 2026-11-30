namespace DVLD.Applications.Application_Types
{
    partial class frmEditApplicationTypes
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
            this.bigLabel2 = new ReaLTaiizor.Controls.BigLabel();
            this.txtTypeFees = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            this.txtTypeTitle = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTypeID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSave = new ReaLTaiizor.Controls.MaterialButton();
            this.btnClose = new ReaLTaiizor.Controls.MaterialButton();
            this.SuspendLayout();
            // 
            // bigLabel2
            // 
            this.bigLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.bigLabel2.AutoSize = true;
            this.bigLabel2.BackColor = System.Drawing.Color.Transparent;
            this.bigLabel2.Font = new System.Drawing.Font("Segoe UI", 24.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bigLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.bigLabel2.Location = new System.Drawing.Point(64, 40);
            this.bigLabel2.Name = "bigLabel2";
            this.bigLabel2.Size = new System.Drawing.Size(402, 45);
            this.bigLabel2.TabIndex = 12;
            this.bigLabel2.Text = "Update Application Type";
            this.bigLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTypeFees
            // 
            this.txtTypeFees.AllowPromptAsInput = true;
            this.txtTypeFees.AnimateReadOnly = false;
            this.txtTypeFees.AsciiOnly = false;
            this.txtTypeFees.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtTypeFees.BeepOnError = false;
            this.txtTypeFees.CutCopyMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtTypeFees.Depth = 0;
            this.txtTypeFees.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtTypeFees.HidePromptOnLeave = false;
            this.txtTypeFees.HideSelection = true;
            this.txtTypeFees.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Default;
            this.txtTypeFees.LeadingIcon = null;
            this.txtTypeFees.Location = new System.Drawing.Point(112, 216);
            this.txtTypeFees.Mask = "";
            this.txtTypeFees.MaxLength = 32767;
            this.txtTypeFees.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.txtTypeFees.Name = "txtTypeFees";
            this.txtTypeFees.PasswordChar = '\0';
            this.txtTypeFees.PrefixSuffixText = null;
            this.txtTypeFees.PromptChar = '_';
            this.txtTypeFees.ReadOnly = false;
            this.txtTypeFees.RejectInputOnFirstFailure = false;
            this.txtTypeFees.ResetOnPrompt = true;
            this.txtTypeFees.ResetOnSpace = true;
            this.txtTypeFees.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTypeFees.SelectedText = "";
            this.txtTypeFees.SelectionLength = 0;
            this.txtTypeFees.SelectionStart = 0;
            this.txtTypeFees.ShortcutsEnabled = true;
            this.txtTypeFees.Size = new System.Drawing.Size(392, 36);
            this.txtTypeFees.SkipLiterals = true;
            this.txtTypeFees.TabIndex = 46;
            this.txtTypeFees.TabStop = false;
            this.txtTypeFees.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtTypeFees.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtTypeFees.TrailingIcon = null;
            this.txtTypeFees.UseSystemPasswordChar = false;
            this.txtTypeFees.UseTallSize = false;
            this.txtTypeFees.ValidatingType = null;
            this.txtTypeFees.Validating += new System.ComponentModel.CancelEventHandler(this.txtTypeFees_Validating);
            // 
            // txtTypeTitle
            // 
            this.txtTypeTitle.AllowPromptAsInput = true;
            this.txtTypeTitle.AnimateReadOnly = false;
            this.txtTypeTitle.AsciiOnly = false;
            this.txtTypeTitle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtTypeTitle.BeepOnError = false;
            this.txtTypeTitle.CutCopyMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtTypeTitle.Depth = 0;
            this.txtTypeTitle.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtTypeTitle.HidePromptOnLeave = false;
            this.txtTypeTitle.HideSelection = true;
            this.txtTypeTitle.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Default;
            this.txtTypeTitle.LeadingIcon = null;
            this.txtTypeTitle.Location = new System.Drawing.Point(112, 160);
            this.txtTypeTitle.Mask = "";
            this.txtTypeTitle.MaxLength = 32767;
            this.txtTypeTitle.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.txtTypeTitle.Name = "txtTypeTitle";
            this.txtTypeTitle.PasswordChar = '\0';
            this.txtTypeTitle.PrefixSuffixText = null;
            this.txtTypeTitle.PromptChar = '_';
            this.txtTypeTitle.ReadOnly = false;
            this.txtTypeTitle.RejectInputOnFirstFailure = false;
            this.txtTypeTitle.ResetOnPrompt = true;
            this.txtTypeTitle.ResetOnSpace = true;
            this.txtTypeTitle.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTypeTitle.SelectedText = "";
            this.txtTypeTitle.SelectionLength = 0;
            this.txtTypeTitle.SelectionStart = 0;
            this.txtTypeTitle.ShortcutsEnabled = true;
            this.txtTypeTitle.Size = new System.Drawing.Size(392, 36);
            this.txtTypeTitle.SkipLiterals = true;
            this.txtTypeTitle.TabIndex = 45;
            this.txtTypeTitle.TabStop = false;
            this.txtTypeTitle.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtTypeTitle.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtTypeTitle.TrailingIcon = null;
            this.txtTypeTitle.UseSystemPasswordChar = false;
            this.txtTypeTitle.UseTallSize = false;
            this.txtTypeTitle.ValidatingType = null;
            this.txtTypeTitle.TextChanged += new System.EventHandler(this.txtTypeTitle_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.Control;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(32, 224);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 25);
            this.label4.TabIndex = 44;
            this.label4.Text = "Fees:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.Control;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(32, 168);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 25);
            this.label3.TabIndex = 43;
            this.label3.Text = "Title:";
            // 
            // lblTypeID
            // 
            this.lblTypeID.AutoSize = true;
            this.lblTypeID.BackColor = System.Drawing.SystemColors.Control;
            this.lblTypeID.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblTypeID.ForeColor = System.Drawing.Color.Black;
            this.lblTypeID.Location = new System.Drawing.Point(112, 120);
            this.lblTypeID.Name = "lblTypeID";
            this.lblTypeID.Size = new System.Drawing.Size(45, 25);
            this.lblTypeID.TabIndex = 42;
            this.lblTypeID.Text = "N/A";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Control;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(32, 120);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 25);
            this.label1.TabIndex = 41;
            this.label1.Text = "ID:";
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
            this.btnSave.Location = new System.Drawing.Point(280, 280);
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
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.AutoSize = false;
            this.btnClose.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnClose.Depth = 0;
            this.btnClose.HighEmphasis = true;
            this.btnClose.Icon = global::DVLD.Properties.Resources.circle_xmark;
            this.btnClose.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btnClose.Location = new System.Drawing.Point(400, 280);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnClose.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnClose.Name = "btnClose";
            this.btnClose.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnClose.Size = new System.Drawing.Size(104, 36);
            this.btnClose.TabIndex = 54;
            this.btnClose.Text = "Close";
            this.btnClose.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnClose.UseAccentColor = false;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmEditApplicationTypes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(530, 336);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtTypeFees);
            this.Controls.Add(this.txtTypeTitle);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblTypeID);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bigLabel2);
            this.FormStyle = ReaLTaiizor.Enum.Material.FormStyles.ActionBar_None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEditApplicationTypes";
            this.Padding = new System.Windows.Forms.Padding(3, 24, 3, 3);
            this.ShowInTaskbar = false;
            this.Sizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Update Application Type";
            this.Load += new System.EventHandler(this.frmEditApplicationTypes_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ReaLTaiizor.Controls.BigLabel bigLabel2;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtTypeFees;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtTypeTitle;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTypeID;
        private System.Windows.Forms.Label label1;
        private ReaLTaiizor.Controls.MaterialButton btnSave;
        private ReaLTaiizor.Controls.MaterialButton btnClose;
    }
}