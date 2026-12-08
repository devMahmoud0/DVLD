namespace DVLD.Applications.International_License
{
    partial class frmInternationalLicenseApplicationsList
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            ReaLTaiizor.ControlRenderer controlRenderer1 = new ReaLTaiizor.ControlRenderer();
            ReaLTaiizor.MSColorTable msColorTable1 = new ReaLTaiizor.MSColorTable();
            this.btnClose = new ReaLTaiizor.Controls.MaterialButton();
            this.bigLabel1 = new ReaLTaiizor.Controls.BigLabel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.btnShowPersonDetails = new ReaLTaiizor.Controls.MaterialButton();
            this.label1 = new System.Windows.Forms.Label();
            this.mtxtSearch = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            this.cbFilterBy = new ReaLTaiizor.Controls.MaterialComboBox();
            this.btnPersonLicenseHistory = new ReaLTaiizor.Controls.MaterialButton();
            this.btnLicenseDetails = new ReaLTaiizor.Controls.MaterialButton();
            this.btnAddNewApplication = new ReaLTaiizor.Controls.MaterialButton();
            this.dgvInternationalLicenses = new ReaLTaiizor.Controls.PoisonDataGridView();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.lblNumberOfRecords = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbIsReleased = new ReaLTaiizor.Controls.MaterialComboBox();
            this.cmsIlicenseApplications = new ReaLTaiizor.Controls.FormContextMenuStrip();
            this.tsmiShowPersonDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiAddNewApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiShowLicenseDetatils = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiShowPersonLicenseHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenses)).BeginInit();
            this.tableLayoutPanel4.SuspendLayout();
            this.cmsIlicenseApplications.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.AutoSize = false;
            this.btnClose.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnClose.Depth = 0;
            this.btnClose.HighEmphasis = true;
            this.btnClose.Icon = global::DVLD.Properties.Resources.circle_xmark;
            this.btnClose.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btnClose.Location = new System.Drawing.Point(1274, 568);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnClose.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnClose.Name = "btnClose";
            this.btnClose.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnClose.Size = new System.Drawing.Size(104, 36);
            this.btnClose.TabIndex = 35;
            this.btnClose.Text = "Close";
            this.btnClose.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnClose.UseAccentColor = false;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // bigLabel1
            // 
            this.bigLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.bigLabel1.AutoSize = true;
            this.bigLabel1.BackColor = System.Drawing.Color.Transparent;
            this.bigLabel1.Font = new System.Drawing.Font("Segoe UI", 24.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bigLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.bigLabel1.Location = new System.Drawing.Point(430, 40);
            this.bigLabel1.Name = "bigLabel1";
            this.bigLabel1.Size = new System.Drawing.Size(544, 45);
            this.bigLabel1.TabIndex = 34;
            this.bigLabel1.Text = "International License Applications";
            this.bigLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.tableLayoutPanel3.ColumnCount = 9;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 94F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 211F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 258F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 77F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 167F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 168F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 176F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 221F));
            this.tableLayoutPanel3.Controls.Add(this.btnShowPersonDetails, 6, 0);
            this.tableLayoutPanel3.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.mtxtSearch, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.cbFilterBy, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.btnPersonLicenseHistory, 8, 0);
            this.tableLayoutPanel3.Controls.Add(this.btnLicenseDetails, 7, 0);
            this.tableLayoutPanel3.Controls.Add(this.btnAddNewApplication, 5, 0);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(26, 153);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(1352, 54);
            this.tableLayoutPanel3.TabIndex = 32;
            // 
            // btnShowPersonDetails
            // 
            this.btnShowPersonDetails.AutoSize = false;
            this.btnShowPersonDetails.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnShowPersonDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowPersonDetails.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnShowPersonDetails.Depth = 0;
            this.btnShowPersonDetails.HighEmphasis = true;
            this.btnShowPersonDetails.Icon = global::DVLD.Properties.Resources.ShowDetails;
            this.btnShowPersonDetails.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btnShowPersonDetails.Location = new System.Drawing.Point(831, 6);
            this.btnShowPersonDetails.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnShowPersonDetails.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnShowPersonDetails.Name = "btnShowPersonDetails";
            this.btnShowPersonDetails.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnShowPersonDetails.Size = new System.Drawing.Size(160, 36);
            this.btnShowPersonDetails.TabIndex = 16;
            this.btnShowPersonDetails.Text = "Show Person Details";
            this.btnShowPersonDetails.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnShowPersonDetails.UseAccentColor = false;
            this.btnShowPersonDetails.UseVisualStyleBackColor = true;
            this.btnShowPersonDetails.Click += new System.EventHandler(this.btnShowPersonDetails_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 4);
            this.label1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 32);
            this.label1.TabIndex = 6;
            this.label1.Text = "Filter By:";
            // 
            // mtxtSearch
            // 
            this.mtxtSearch.AllowPromptAsInput = true;
            this.mtxtSearch.AnimateReadOnly = false;
            this.mtxtSearch.AsciiOnly = false;
            this.mtxtSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.mtxtSearch.BeepOnError = false;
            this.mtxtSearch.CutCopyMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.mtxtSearch.Depth = 0;
            this.mtxtSearch.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.mtxtSearch.HidePromptOnLeave = false;
            this.mtxtSearch.HideSelection = true;
            this.mtxtSearch.Hint = "Type to search";
            this.mtxtSearch.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Default;
            this.mtxtSearch.LeadingIcon = null;
            this.mtxtSearch.Location = new System.Drawing.Point(308, 3);
            this.mtxtSearch.Mask = "";
            this.mtxtSearch.MaxLength = 32767;
            this.mtxtSearch.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.mtxtSearch.Name = "mtxtSearch";
            this.mtxtSearch.PasswordChar = '\0';
            this.mtxtSearch.PrefixSuffixText = null;
            this.mtxtSearch.PromptChar = '_';
            this.mtxtSearch.ReadOnly = false;
            this.mtxtSearch.RejectInputOnFirstFailure = false;
            this.mtxtSearch.ResetOnPrompt = true;
            this.mtxtSearch.ResetOnSpace = true;
            this.mtxtSearch.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.mtxtSearch.SelectedText = "";
            this.mtxtSearch.SelectionLength = 0;
            this.mtxtSearch.SelectionStart = 0;
            this.mtxtSearch.ShortcutsEnabled = true;
            this.mtxtSearch.Size = new System.Drawing.Size(202, 36);
            this.mtxtSearch.SkipLiterals = true;
            this.mtxtSearch.TabIndex = 7;
            this.mtxtSearch.TabStop = false;
            this.mtxtSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.mtxtSearch.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.mtxtSearch.TrailingIcon = null;
            this.mtxtSearch.UseSystemPasswordChar = false;
            this.mtxtSearch.UseTallSize = false;
            this.mtxtSearch.ValidatingType = null;
            this.mtxtSearch.Visible = false;
            this.mtxtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.mtxtSearch_KeyPress);
            this.mtxtSearch.TextChanged += new System.EventHandler(this.mtxtSearch_TextChanged);
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.AutoResize = false;
            this.cbFilterBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbFilterBy.Depth = 0;
            this.cbFilterBy.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbFilterBy.DropDownHeight = 118;
            this.cbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterBy.DropDownWidth = 121;
            this.cbFilterBy.Font = new System.Drawing.Font("Roboto Medium", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cbFilterBy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.IntegralHeight = false;
            this.cbFilterBy.ItemHeight = 29;
            this.cbFilterBy.Items.AddRange(new object[] {
            "None",
            "L.D.L.AppID",
            "National No.",
            "Full Name",
            "Status"});
            this.cbFilterBy.Location = new System.Drawing.Point(97, 3);
            this.cbFilterBy.MaxDropDownItems = 4;
            this.cbFilterBy.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.Size = new System.Drawing.Size(202, 35);
            this.cbFilterBy.StartIndex = 0;
            this.cbFilterBy.TabIndex = 8;
            this.cbFilterBy.UseTallSize = false;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // btnPersonLicenseHistory
            // 
            this.btnPersonLicenseHistory.AutoSize = false;
            this.btnPersonLicenseHistory.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPersonLicenseHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPersonLicenseHistory.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnPersonLicenseHistory.Depth = 0;
            this.btnPersonLicenseHistory.HighEmphasis = true;
            this.btnPersonLicenseHistory.Icon = global::DVLD.Properties.Resources.HistoryData;
            this.btnPersonLicenseHistory.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btnPersonLicenseHistory.Location = new System.Drawing.Point(1175, 6);
            this.btnPersonLicenseHistory.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnPersonLicenseHistory.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnPersonLicenseHistory.Name = "btnPersonLicenseHistory";
            this.btnPersonLicenseHistory.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnPersonLicenseHistory.Size = new System.Drawing.Size(175, 36);
            this.btnPersonLicenseHistory.TabIndex = 7;
            this.btnPersonLicenseHistory.Text = "Person License History";
            this.btnPersonLicenseHistory.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnPersonLicenseHistory.UseAccentColor = false;
            this.btnPersonLicenseHistory.UseVisualStyleBackColor = true;
            this.btnPersonLicenseHistory.Click += new System.EventHandler(this.btnPersonLicenseHistory_Click);
            // 
            // btnLicenseDetails
            // 
            this.btnLicenseDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLicenseDetails.AutoSize = false;
            this.btnLicenseDetails.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLicenseDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLicenseDetails.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLicenseDetails.Depth = 0;
            this.btnLicenseDetails.HighEmphasis = true;
            this.btnLicenseDetails.Icon = global::DVLD.Properties.Resources.drivers_license;
            this.btnLicenseDetails.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btnLicenseDetails.Location = new System.Drawing.Point(1000, 6);
            this.btnLicenseDetails.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLicenseDetails.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnLicenseDetails.Name = "btnLicenseDetails";
            this.btnLicenseDetails.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLicenseDetails.Size = new System.Drawing.Size(167, 36);
            this.btnLicenseDetails.TabIndex = 8;
            this.btnLicenseDetails.Text = "License Details";
            this.btnLicenseDetails.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLicenseDetails.UseAccentColor = false;
            this.btnLicenseDetails.UseVisualStyleBackColor = true;
            this.btnLicenseDetails.Click += new System.EventHandler(this.btnLicenseDetails_Click);
            // 
            // btnAddNewApplication
            // 
            this.btnAddNewApplication.AutoSize = false;
            this.btnAddNewApplication.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAddNewApplication.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNewApplication.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAddNewApplication.Depth = 0;
            this.btnAddNewApplication.HighEmphasis = true;
            this.btnAddNewApplication.Icon = global::DVLD.Properties.Resources.AddApplication;
            this.btnAddNewApplication.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btnAddNewApplication.Location = new System.Drawing.Point(664, 6);
            this.btnAddNewApplication.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAddNewApplication.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btnAddNewApplication.Name = "btnAddNewApplication";
            this.btnAddNewApplication.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAddNewApplication.Size = new System.Drawing.Size(159, 36);
            this.btnAddNewApplication.TabIndex = 9;
            this.btnAddNewApplication.Text = "Add New Application";
            this.btnAddNewApplication.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAddNewApplication.UseAccentColor = false;
            this.btnAddNewApplication.UseVisualStyleBackColor = true;
            this.btnAddNewApplication.Click += new System.EventHandler(this.btnAddNewApplication_Click);
            // 
            // dgvInternationalLicenses
            // 
            this.dgvInternationalLicenses.AllowUserToAddRows = false;
            this.dgvInternationalLicenses.AllowUserToDeleteRows = false;
            this.dgvInternationalLicenses.AllowUserToResizeRows = false;
            this.dgvInternationalLicenses.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvInternationalLicenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInternationalLicenses.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvInternationalLicenses.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvInternationalLicenses.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            this.dgvInternationalLicenses.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvInternationalLicenses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvInternationalLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInternationalLicenses.ContextMenuStrip = this.cmsIlicenseApplications;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvInternationalLicenses.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvInternationalLicenses.EnableHeadersVisualStyles = false;
            this.dgvInternationalLicenses.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.dgvInternationalLicenses.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvInternationalLicenses.Location = new System.Drawing.Point(26, 209);
            this.dgvInternationalLicenses.MultiSelect = false;
            this.dgvInternationalLicenses.Name = "dgvInternationalLicenses";
            this.dgvInternationalLicenses.ReadOnly = true;
            this.dgvInternationalLicenses.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvInternationalLicenses.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvInternationalLicenses.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvInternationalLicenses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInternationalLicenses.Size = new System.Drawing.Size(1352, 340);
            this.dgvInternationalLicenses.TabIndex = 31;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 1266F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 450F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 228F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 165F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.Controls.Add(this.lblNumberOfRecords, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel4.Location = new System.Drawing.Point(26, 549);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(1352, 54);
            this.tableLayoutPanel4.TabIndex = 33;
            // 
            // lblNumberOfRecords
            // 
            this.lblNumberOfRecords.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumberOfRecords.Location = new System.Drawing.Point(89, 4);
            this.lblNumberOfRecords.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.lblNumberOfRecords.Name = "lblNumberOfRecords";
            this.lblNumberOfRecords.Size = new System.Drawing.Size(135, 32);
            this.lblNumberOfRecords.TabIndex = 8;
            this.lblNumberOfRecords.Text = "0";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(3, 4);
            this.label2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 32);
            this.label2.TabIndex = 7;
            this.label2.Text = "# Records:";
            // 
            // cbIsReleased
            // 
            this.cbIsReleased.AutoResize = false;
            this.cbIsReleased.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cbIsReleased.Depth = 0;
            this.cbIsReleased.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbIsReleased.DropDownHeight = 118;
            this.cbIsReleased.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbIsReleased.DropDownWidth = 121;
            this.cbIsReleased.Font = new System.Drawing.Font("Roboto Medium", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cbIsReleased.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbIsReleased.FormattingEnabled = true;
            this.cbIsReleased.IntegralHeight = false;
            this.cbIsReleased.ItemHeight = 29;
            this.cbIsReleased.Items.AddRange(new object[] {
            "All",
            "Yes",
            "No"});
            this.cbIsReleased.Location = new System.Drawing.Point(333, 157);
            this.cbIsReleased.MaxDropDownItems = 4;
            this.cbIsReleased.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.cbIsReleased.Name = "cbIsReleased";
            this.cbIsReleased.Size = new System.Drawing.Size(134, 35);
            this.cbIsReleased.StartIndex = 0;
            this.cbIsReleased.TabIndex = 17;
            this.cbIsReleased.UseTallSize = false;
            this.cbIsReleased.Visible = false;
            this.cbIsReleased.SelectedIndexChanged += new System.EventHandler(this.cbIsReleased_SelectedIndexChanged);
            // 
            // cmsIlicenseApplications
            // 
            this.cmsIlicenseApplications.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmsIlicenseApplications.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiAddNewApplication,
            this.toolStripSeparator1,
            this.tsmiShowPersonDetails,
            this.toolStripSeparator5,
            this.tsmiShowLicenseDetatils,
            this.tsmiShowPersonLicenseHistory});
            this.cmsIlicenseApplications.Name = "formContextMenuStrip1";
            controlRenderer1.ColorTable = msColorTable1;
            controlRenderer1.RoundedEdges = true;
            this.cmsIlicenseApplications.Renderer = controlRenderer1;
            this.cmsIlicenseApplications.Size = new System.Drawing.Size(265, 134);
            // 
            // tsmiShowPersonDetails
            // 
            this.tsmiShowPersonDetails.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.tsmiShowPersonDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.tsmiShowPersonDetails.Image = global::DVLD.Properties.Resources.ShowDetails;
            this.tsmiShowPersonDetails.Name = "tsmiShowPersonDetails";
            this.tsmiShowPersonDetails.Size = new System.Drawing.Size(264, 24);
            this.tsmiShowPersonDetails.Text = "Show &Person Details";
            this.tsmiShowPersonDetails.Click += new System.EventHandler(this.tsmiShowPersonDetails_Click);
            // 
            // tsmiAddNewApplication
            // 
            this.tsmiAddNewApplication.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.tsmiAddNewApplication.Image = global::DVLD.Properties.Resources.AddApplication;
            this.tsmiAddNewApplication.Name = "tsmiAddNewApplication";
            this.tsmiAddNewApplication.Size = new System.Drawing.Size(264, 24);
            this.tsmiAddNewApplication.Text = "Add &New Application";
            this.tsmiAddNewApplication.Click += new System.EventHandler(this.tsmiAddNewApplication_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(261, 6);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(261, 6);
            // 
            // tsmiShowLicenseDetatils
            // 
            this.tsmiShowLicenseDetatils.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.tsmiShowLicenseDetatils.Image = global::DVLD.Properties.Resources.drivers_license;
            this.tsmiShowLicenseDetatils.Name = "tsmiShowLicenseDetatils";
            this.tsmiShowLicenseDetatils.Size = new System.Drawing.Size(264, 24);
            this.tsmiShowLicenseDetatils.Text = "Show &License Details";
            this.tsmiShowLicenseDetatils.Click += new System.EventHandler(this.tsmiShowLicenseDetatils_Click);
            // 
            // tsmiShowPersonLicenseHistory
            // 
            this.tsmiShowPersonLicenseHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.tsmiShowPersonLicenseHistory.Image = global::DVLD.Properties.Resources.HistoryData;
            this.tsmiShowPersonLicenseHistory.Name = "tsmiShowPersonLicenseHistory";
            this.tsmiShowPersonLicenseHistory.Size = new System.Drawing.Size(264, 24);
            this.tsmiShowPersonLicenseHistory.Text = "Show &Person License History";
            this.tsmiShowPersonLicenseHistory.Click += new System.EventHandler(this.tsmiShowPersonLicenseHistory_Click);
            // 
            // frmInternationalLicenseApplicationsList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1405, 624);
            this.Controls.Add(this.cbIsReleased);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.bigLabel1);
            this.Controls.Add(this.tableLayoutPanel3);
            this.Controls.Add(this.dgvInternationalLicenses);
            this.Controls.Add(this.tableLayoutPanel4);
            this.FormStyle = ReaLTaiizor.Enum.Material.FormStyles.ActionBar_None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmInternationalLicenseApplicationsList";
            this.Padding = new System.Windows.Forms.Padding(3, 24, 3, 3);
            this.ShowInTaskbar = false;
            this.Sizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "International License Applications List";
            this.Load += new System.EventHandler(this.frmInternationalLicenseApplicationsList_Load);
            this.tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalLicenses)).EndInit();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.cmsIlicenseApplications.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ReaLTaiizor.Controls.MaterialButton btnClose;
        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private ReaLTaiizor.Controls.MaterialButton btnShowPersonDetails;
        private System.Windows.Forms.Label label1;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox mtxtSearch;
        private ReaLTaiizor.Controls.MaterialComboBox cbFilterBy;
        private ReaLTaiizor.Controls.MaterialButton btnPersonLicenseHistory;
        private ReaLTaiizor.Controls.MaterialButton btnLicenseDetails;
        private ReaLTaiizor.Controls.MaterialButton btnAddNewApplication;
        private ReaLTaiizor.Controls.PoisonDataGridView dgvInternationalLicenses;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label lblNumberOfRecords;
        private System.Windows.Forms.Label label2;
        private ReaLTaiizor.Controls.MaterialComboBox cbIsReleased;
        private ReaLTaiizor.Controls.FormContextMenuStrip cmsIlicenseApplications;
        private System.Windows.Forms.ToolStripMenuItem tsmiShowPersonDetails;
        private System.Windows.Forms.ToolStripMenuItem tsmiAddNewApplication;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem tsmiShowLicenseDetatils;
        private System.Windows.Forms.ToolStripMenuItem tsmiShowPersonLicenseHistory;
    }
}