namespace DVLD.Tests.Test_Types
{
    partial class frmEditTestType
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
            this.btnSave = new ReaLTaiizor.Controls.MaterialButton();
            this.btnClose = new ReaLTaiizor.Controls.MaterialButton();
            this.txtTypeTitle = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTypeID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.bigLabel2 = new ReaLTaiizor.Controls.BigLabel();
            this.txtFees = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDescription = new ReaLTaiizor.Controls.MaterialMultiLineTextBoxEdit();
            this.SuspendLayout();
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
            this.btnSave.Location = new System.Drawing.Point(280, 456);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnSave.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnSave.Name = "btnSave";
            this.btnSave.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnSave.Size = new System.Drawing.Size(104, 36);
            this.btnSave.TabIndex = 64;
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
            this.btnClose.Location = new System.Drawing.Point(400, 456);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnClose.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnClose.Name = "btnClose";
            this.btnClose.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnClose.Size = new System.Drawing.Size(104, 36);
            this.btnClose.TabIndex = 63;
            this.btnClose.Text = "Close";
            this.btnClose.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnClose.UseAccentColor = false;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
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
            this.txtTypeTitle.Location = new System.Drawing.Point(168, 160);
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
            this.txtTypeTitle.Size = new System.Drawing.Size(336, 36);
            this.txtTypeTitle.SkipLiterals = true;
            this.txtTypeTitle.TabIndex = 61;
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
            this.label4.Location = new System.Drawing.Point(28, 232);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(115, 25);
            this.label4.TabIndex = 60;
            this.label4.Text = "Description:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.Control;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(89, 168);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 25);
            this.label3.TabIndex = 59;
            this.label3.Text = "Title:";
            // 
            // lblTypeID
            // 
            this.lblTypeID.AutoSize = true;
            this.lblTypeID.BackColor = System.Drawing.SystemColors.Control;
            this.lblTypeID.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblTypeID.ForeColor = System.Drawing.Color.Black;
            this.lblTypeID.Location = new System.Drawing.Point(168, 120);
            this.lblTypeID.Name = "lblTypeID";
            this.lblTypeID.Size = new System.Drawing.Size(45, 25);
            this.lblTypeID.TabIndex = 58;
            this.lblTypeID.Text = "N/A";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Control;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(106, 120);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 25);
            this.label1.TabIndex = 57;
            this.label1.Text = "ID:";
            // 
            // bigLabel2
            // 
            this.bigLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.bigLabel2.AutoSize = true;
            this.bigLabel2.BackColor = System.Drawing.Color.Transparent;
            this.bigLabel2.Font = new System.Drawing.Font("Segoe UI", 24.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bigLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.bigLabel2.Location = new System.Drawing.Point(122, 40);
            this.bigLabel2.Name = "bigLabel2";
            this.bigLabel2.Size = new System.Drawing.Size(287, 45);
            this.bigLabel2.TabIndex = 56;
            this.bigLabel2.Text = "Update Test Type";
            this.bigLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtFees
            // 
            this.txtFees.AllowPromptAsInput = true;
            this.txtFees.AnimateReadOnly = false;
            this.txtFees.AsciiOnly = false;
            this.txtFees.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtFees.BeepOnError = false;
            this.txtFees.CutCopyMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtFees.Depth = 0;
            this.txtFees.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtFees.HidePromptOnLeave = false;
            this.txtFees.HideSelection = true;
            this.txtFees.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Default;
            this.txtFees.LeadingIcon = null;
            this.txtFees.Location = new System.Drawing.Point(168, 384);
            this.txtFees.Mask = "";
            this.txtFees.MaxLength = 32767;
            this.txtFees.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.txtFees.Name = "txtFees";
            this.txtFees.PasswordChar = '\0';
            this.txtFees.PrefixSuffixText = null;
            this.txtFees.PromptChar = '_';
            this.txtFees.ReadOnly = false;
            this.txtFees.RejectInputOnFirstFailure = false;
            this.txtFees.ResetOnPrompt = true;
            this.txtFees.ResetOnSpace = true;
            this.txtFees.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtFees.SelectedText = "";
            this.txtFees.SelectionLength = 0;
            this.txtFees.SelectionStart = 0;
            this.txtFees.ShortcutsEnabled = true;
            this.txtFees.Size = new System.Drawing.Size(336, 36);
            this.txtFees.SkipLiterals = true;
            this.txtFees.TabIndex = 66;
            this.txtFees.TabStop = false;
            this.txtFees.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtFees.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtFees.TrailingIcon = null;
            this.txtFees.UseSystemPasswordChar = false;
            this.txtFees.UseTallSize = false;
            this.txtFees.ValidatingType = null;
            this.txtFees.Validating += new System.ComponentModel.CancelEventHandler(this.txtTypeFees_Validating);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Control;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(88, 392);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 25);
            this.label2.TabIndex = 65;
            this.label2.Text = "Fees:";
            // 
            // txtDescription
            // 
            this.txtDescription.AnimateReadOnly = false;
            this.txtDescription.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtDescription.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtDescription.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDescription.Depth = 0;
            this.txtDescription.HideSelection = true;
            this.txtDescription.Location = new System.Drawing.Point(168, 224);
            this.txtDescription.MaxLength = 32767;
            this.txtDescription.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.PasswordChar = '\0';
            this.txtDescription.ReadOnly = false;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.SelectedText = "";
            this.txtDescription.SelectionLength = 0;
            this.txtDescription.SelectionStart = 0;
            this.txtDescription.ShortcutsEnabled = true;
            this.txtDescription.Size = new System.Drawing.Size(336, 136);
            this.txtDescription.TabIndex = 67;
            this.txtDescription.TabStop = false;
            this.txtDescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtDescription.UseSystemPasswordChar = false;
            // 
            // frmEditTestType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(530, 510);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.txtFees);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtTypeTitle);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblTypeID);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bigLabel2);
            this.FormStyle = ReaLTaiizor.Enum.Material.FormStyles.ActionBar_None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEditTestType";
            this.Padding = new System.Windows.Forms.Padding(3, 24, 3, 3);
            this.ShowInTaskbar = false;
            this.Sizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Update Test Type";
            this.Load += new System.EventHandler(this.frmEditTestType_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ReaLTaiizor.Controls.MaterialButton btnSave;
        private ReaLTaiizor.Controls.MaterialButton btnClose;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtTypeTitle;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTypeID;
        private System.Windows.Forms.Label label1;
        private ReaLTaiizor.Controls.BigLabel bigLabel2;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtFees;
        private System.Windows.Forms.Label label2;
        private ReaLTaiizor.Controls.MaterialMultiLineTextBoxEdit txtDescription;
    }
}