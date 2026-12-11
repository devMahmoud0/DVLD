namespace DVLD.User
{
    partial class frmChangePassword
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
            this.txtNewPassword = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCurrentPassword = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSave = new ReaLTaiizor.Controls.MaterialButton();
            this.btnClose = new ReaLTaiizor.Controls.MaterialButton();
            this.ctrlUserCard1 = new DVLD.User.Controls.ctrlUserCard();
            this.SuspendLayout();
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.AllowPromptAsInput = true;
            this.txtNewPassword.AnimateReadOnly = false;
            this.txtNewPassword.AsciiOnly = false;
            this.txtNewPassword.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtNewPassword.BeepOnError = false;
            this.txtNewPassword.CutCopyMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtNewPassword.Depth = 0;
            this.txtNewPassword.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtNewPassword.HidePromptOnLeave = false;
            this.txtNewPassword.HideSelection = true;
            this.txtNewPassword.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Default;
            this.txtNewPassword.LeadingIcon = null;
            this.txtNewPassword.Location = new System.Drawing.Point(240, 496);
            this.txtNewPassword.Mask = "";
            this.txtNewPassword.MaxLength = 32767;
            this.txtNewPassword.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PasswordChar = '●';
            this.txtNewPassword.PrefixSuffixText = null;
            this.txtNewPassword.PromptChar = '_';
            this.txtNewPassword.ReadOnly = false;
            this.txtNewPassword.RejectInputOnFirstFailure = false;
            this.txtNewPassword.ResetOnPrompt = true;
            this.txtNewPassword.ResetOnSpace = true;
            this.txtNewPassword.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtNewPassword.SelectedText = "";
            this.txtNewPassword.SelectionLength = 0;
            this.txtNewPassword.SelectionStart = 0;
            this.txtNewPassword.ShortcutsEnabled = true;
            this.txtNewPassword.Size = new System.Drawing.Size(208, 36);
            this.txtNewPassword.SkipLiterals = true;
            this.txtNewPassword.TabIndex = 52;
            this.txtNewPassword.TabStop = false;
            this.txtNewPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNewPassword.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtNewPassword.TrailingIcon = null;
            this.txtNewPassword.UseSystemPasswordChar = true;
            this.txtNewPassword.UseTallSize = false;
            this.txtNewPassword.ValidatingType = null;
            this.txtNewPassword.Validating += new System.ComponentModel.CancelEventHandler(this.ClearErrorMessage_Validating);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.Control;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(40, 504);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(176, 25);
            this.label2.TabIndex = 51;
            this.label2.Text = "New Password:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCurrentPassword
            // 
            this.txtCurrentPassword.AllowPromptAsInput = true;
            this.txtCurrentPassword.AnimateReadOnly = false;
            this.txtCurrentPassword.AsciiOnly = false;
            this.txtCurrentPassword.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtCurrentPassword.BeepOnError = false;
            this.txtCurrentPassword.CutCopyMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtCurrentPassword.Depth = 0;
            this.txtCurrentPassword.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtCurrentPassword.HidePromptOnLeave = false;
            this.txtCurrentPassword.HideSelection = true;
            this.txtCurrentPassword.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Default;
            this.txtCurrentPassword.LeadingIcon = null;
            this.txtCurrentPassword.Location = new System.Drawing.Point(240, 440);
            this.txtCurrentPassword.Mask = "";
            this.txtCurrentPassword.MaxLength = 32767;
            this.txtCurrentPassword.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.PasswordChar = '●';
            this.txtCurrentPassword.PrefixSuffixText = null;
            this.txtCurrentPassword.PromptChar = '_';
            this.txtCurrentPassword.ReadOnly = false;
            this.txtCurrentPassword.RejectInputOnFirstFailure = false;
            this.txtCurrentPassword.ResetOnPrompt = true;
            this.txtCurrentPassword.ResetOnSpace = true;
            this.txtCurrentPassword.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtCurrentPassword.SelectedText = "";
            this.txtCurrentPassword.SelectionLength = 0;
            this.txtCurrentPassword.SelectionStart = 0;
            this.txtCurrentPassword.ShortcutsEnabled = true;
            this.txtCurrentPassword.Size = new System.Drawing.Size(208, 36);
            this.txtCurrentPassword.SkipLiterals = true;
            this.txtCurrentPassword.TabIndex = 50;
            this.txtCurrentPassword.TabStop = false;
            this.txtCurrentPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtCurrentPassword.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtCurrentPassword.TrailingIcon = null;
            this.txtCurrentPassword.UseSystemPasswordChar = true;
            this.txtCurrentPassword.UseTallSize = false;
            this.txtCurrentPassword.ValidatingType = null;
            this.txtCurrentPassword.Validating += new System.ComponentModel.CancelEventHandler(this.ClearErrorMessage_Validating);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.SystemColors.Control;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(40, 448);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(176, 25);
            this.label4.TabIndex = 49;
            this.label4.Text = "Current Password:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.AllowPromptAsInput = true;
            this.txtConfirmPassword.AnimateReadOnly = false;
            this.txtConfirmPassword.AsciiOnly = false;
            this.txtConfirmPassword.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtConfirmPassword.BeepOnError = false;
            this.txtConfirmPassword.CutCopyMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtConfirmPassword.Depth = 0;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtConfirmPassword.HidePromptOnLeave = false;
            this.txtConfirmPassword.HideSelection = true;
            this.txtConfirmPassword.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Default;
            this.txtConfirmPassword.LeadingIcon = null;
            this.txtConfirmPassword.Location = new System.Drawing.Point(240, 552);
            this.txtConfirmPassword.Mask = "";
            this.txtConfirmPassword.MaxLength = 32767;
            this.txtConfirmPassword.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '●';
            this.txtConfirmPassword.PrefixSuffixText = null;
            this.txtConfirmPassword.PromptChar = '_';
            this.txtConfirmPassword.ReadOnly = false;
            this.txtConfirmPassword.RejectInputOnFirstFailure = false;
            this.txtConfirmPassword.ResetOnPrompt = true;
            this.txtConfirmPassword.ResetOnSpace = true;
            this.txtConfirmPassword.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtConfirmPassword.SelectedText = "";
            this.txtConfirmPassword.SelectionLength = 0;
            this.txtConfirmPassword.SelectionStart = 0;
            this.txtConfirmPassword.ShortcutsEnabled = true;
            this.txtConfirmPassword.Size = new System.Drawing.Size(208, 36);
            this.txtConfirmPassword.SkipLiterals = true;
            this.txtConfirmPassword.TabIndex = 54;
            this.txtConfirmPassword.TabStop = false;
            this.txtConfirmPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtConfirmPassword.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.txtConfirmPassword.TrailingIcon = null;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.UseTallSize = false;
            this.txtConfirmPassword.ValidatingType = null;
            this.txtConfirmPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtConfirmPassword_Validating);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.Control;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(40, 560);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 25);
            this.label1.TabIndex = 53;
            this.label1.Text = "Confirm Password:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
            this.btnSave.Location = new System.Drawing.Point(752, 608);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnSave.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnSave.Name = "btnSave";
            this.btnSave.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnSave.Size = new System.Drawing.Size(110, 36);
            this.btnSave.TabIndex = 56;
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
            this.btnClose.Location = new System.Drawing.Point(624, 608);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnClose.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnClose.Name = "btnClose";
            this.btnClose.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnClose.Size = new System.Drawing.Size(110, 36);
            this.btnClose.TabIndex = 55;
            this.btnClose.Text = "Close";
            this.btnClose.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnClose.UseAccentColor = false;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ctrlUserCard1
            // 
            this.ctrlUserCard1.Location = new System.Drawing.Point(15, 40);
            this.ctrlUserCard1.Name = "ctrlUserCard1";
            this.ctrlUserCard1.Size = new System.Drawing.Size(848, 376);
            this.ctrlUserCard1.TabIndex = 0;
            // 
            // frmChangePassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(878, 658);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtConfirmPassword);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtNewPassword);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtCurrentPassword);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.ctrlUserCard1);
            this.FormStyle = ReaLTaiizor.Enum.Material.FormStyles.ActionBar_None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmChangePassword";
            this.Padding = new System.Windows.Forms.Padding(3, 24, 3, 3);
            this.ShowInTaskbar = false;
            this.Sizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Change Password";
            this.Load += new System.EventHandler(this.frmChangePassword_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.ctrlUserCard ctrlUserCard1;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtNewPassword;
        private System.Windows.Forms.Label label2;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtCurrentPassword;
        private System.Windows.Forms.Label label4;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox txtConfirmPassword;
        private System.Windows.Forms.Label label1;
        private ReaLTaiizor.Controls.MaterialButton btnSave;
        private ReaLTaiizor.Controls.MaterialButton btnClose;
    }
}