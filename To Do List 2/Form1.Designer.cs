namespace To_Do_List_2
{
    partial class Form1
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvShowTasks = new Guna.UI2.WinForms.Guna2DataGridView();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.btncalculat = new Guna.UI2.WinForms.Guna2Button();
            this.btnCategoryManager = new Guna.UI2.WinForms.Guna2Button();
            this.btnTimer = new Guna.UI2.WinForms.Guna2Button();
            this.btnAddTask = new Guna.UI2.WinForms.Guna2Button();
            this.btnDeleteTask = new Guna.UI2.WinForms.Guna2Button();
            this.cbCategoryFilter = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbStatusFiltaring = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.sdaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.daadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowTasks)).BeginInit();
            this.guna2Panel1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvShowTasks
            // 
            this.dgvShowTasks.AllowUserToAddRows = false;
            this.dgvShowTasks.AllowUserToDeleteRows = false;
            this.dgvShowTasks.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(196)))), ((int)(((byte)(233)))));
            this.dgvShowTasks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvShowTasks.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvShowTasks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvShowTasks.BackgroundColor = System.Drawing.Color.White;
            this.dgvShowTasks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvShowTasks.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvShowTasks.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(58)))), ((int)(((byte)(183)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvShowTasks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvShowTasks.ColumnHeadersHeight = 40;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(215)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(123)))), ((int)(((byte)(207)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvShowTasks.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvShowTasks.EnableHeadersVisualStyles = false;
            this.dgvShowTasks.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(193)))), ((int)(((byte)(232)))));
            this.dgvShowTasks.Location = new System.Drawing.Point(227, 171);
            this.dgvShowTasks.Name = "dgvShowTasks";
            this.dgvShowTasks.RowHeadersVisible = false;
            this.dgvShowTasks.RowHeadersWidth = 51;
            this.dgvShowTasks.RowTemplate.Height = 26;
            this.dgvShowTasks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvShowTasks.Size = new System.Drawing.Size(1009, 515);
            this.dgvShowTasks.TabIndex = 0;
            this.dgvShowTasks.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.DeepPurple;
            this.dgvShowTasks.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(196)))), ((int)(((byte)(233)))));
            this.dgvShowTasks.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvShowTasks.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvShowTasks.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvShowTasks.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvShowTasks.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvShowTasks.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(193)))), ((int)(((byte)(232)))));
            this.dgvShowTasks.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(58)))), ((int)(((byte)(183)))));
            this.dgvShowTasks.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvShowTasks.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dgvShowTasks.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvShowTasks.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvShowTasks.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvShowTasks.ThemeStyle.ReadOnly = false;
            this.dgvShowTasks.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(215)))), ((int)(((byte)(240)))));
            this.dgvShowTasks.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvShowTasks.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dgvShowTasks.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvShowTasks.ThemeStyle.RowsStyle.Height = 26;
            this.dgvShowTasks.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(123)))), ((int)(((byte)(207)))));
            this.dgvShowTasks.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvShowTasks.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvShowTasks_CellValueChanged);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.guna2Panel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel1.BorderColor = System.Drawing.Color.Black;
            this.guna2Panel1.BorderRadius = 33;
            this.guna2Panel1.BorderThickness = 9;
            this.guna2Panel1.Controls.Add(this.btnClose);
            this.guna2Panel1.Controls.Add(this.btncalculat);
            this.guna2Panel1.Controls.Add(this.btnCategoryManager);
            this.guna2Panel1.Controls.Add(this.btnTimer);
            this.guna2Panel1.FillColor = System.Drawing.Color.Purple;
            this.guna2Panel1.ForeColor = System.Drawing.Color.White;
            this.guna2Panel1.Location = new System.Drawing.Point(2, 225);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.ShadowDecoration.Parent = this.guna2Panel1;
            this.guna2Panel1.Size = new System.Drawing.Size(222, 461);
            this.guna2Panel1.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.BorderRadius = 15;
            this.btnClose.CheckedState.Parent = this.btnClose;
            this.btnClose.CustomImages.Parent = this.btnClose;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.HoverState.Parent = this.btnClose;
            this.btnClose.Location = new System.Drawing.Point(12, 329);
            this.btnClose.Name = "btnClose";
            this.btnClose.ShadowDecoration.Parent = this.btnClose;
            this.btnClose.Size = new System.Drawing.Size(198, 60);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btncalculat
            // 
            this.btncalculat.BorderRadius = 15;
            this.btncalculat.CheckedState.Parent = this.btncalculat;
            this.btncalculat.CustomImages.Parent = this.btncalculat;
            this.btncalculat.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncalculat.ForeColor = System.Drawing.Color.White;
            this.btncalculat.HoverState.Parent = this.btncalculat;
            this.btncalculat.Location = new System.Drawing.Point(12, 242);
            this.btncalculat.Name = "btncalculat";
            this.btncalculat.ShadowDecoration.Parent = this.btncalculat;
            this.btncalculat.Size = new System.Drawing.Size(198, 60);
            this.btncalculat.TabIndex = 2;
            this.btncalculat.Text = "calculate";
            this.btncalculat.Click += new System.EventHandler(this.btncalculat_Click);
            // 
            // btnCategoryManager
            // 
            this.btnCategoryManager.BorderRadius = 15;
            this.btnCategoryManager.CheckedState.Parent = this.btnCategoryManager;
            this.btnCategoryManager.CustomImages.Parent = this.btnCategoryManager;
            this.btnCategoryManager.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCategoryManager.ForeColor = System.Drawing.Color.White;
            this.btnCategoryManager.HoverState.Parent = this.btnCategoryManager;
            this.btnCategoryManager.Location = new System.Drawing.Point(12, 155);
            this.btnCategoryManager.Name = "btnCategoryManager";
            this.btnCategoryManager.ShadowDecoration.Parent = this.btnCategoryManager;
            this.btnCategoryManager.Size = new System.Drawing.Size(198, 60);
            this.btnCategoryManager.TabIndex = 1;
            this.btnCategoryManager.Text = "Category Manager";
            this.btnCategoryManager.Click += new System.EventHandler(this.btnCategoryManager_Click);
            // 
            // btnTimer
            // 
            this.btnTimer.BorderRadius = 15;
            this.btnTimer.CheckedState.Parent = this.btnTimer;
            this.btnTimer.CustomImages.Parent = this.btnTimer;
            this.btnTimer.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimer.ForeColor = System.Drawing.Color.White;
            this.btnTimer.HoverState.Parent = this.btnTimer;
            this.btnTimer.Location = new System.Drawing.Point(12, 68);
            this.btnTimer.Name = "btnTimer";
            this.btnTimer.ShadowDecoration.Parent = this.btnTimer;
            this.btnTimer.Size = new System.Drawing.Size(198, 60);
            this.btnTimer.TabIndex = 0;
            this.btnTimer.Text = "Timer";
            this.btnTimer.Click += new System.EventHandler(this.btnTimer_Click);
            // 
            // btnAddTask
            // 
            this.btnAddTask.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddTask.BackColor = System.Drawing.Color.Transparent;
            this.btnAddTask.BorderRadius = 15;
            this.btnAddTask.BorderThickness = 3;
            this.btnAddTask.CheckedState.Parent = this.btnAddTask;
            this.btnAddTask.CustomImages.Parent = this.btnAddTask;
            this.btnAddTask.FillColor = System.Drawing.Color.Purple;
            this.btnAddTask.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddTask.ForeColor = System.Drawing.Color.White;
            this.btnAddTask.HoverState.Parent = this.btnAddTask;
            this.btnAddTask.Location = new System.Drawing.Point(1011, 24);
            this.btnAddTask.Name = "btnAddTask";
            this.btnAddTask.ShadowDecoration.Parent = this.btnAddTask;
            this.btnAddTask.Size = new System.Drawing.Size(193, 55);
            this.btnAddTask.TabIndex = 2;
            this.btnAddTask.Text = "Add";
            this.btnAddTask.Click += new System.EventHandler(this.btnAddTask_Click);
            // 
            // btnDeleteTask
            // 
            this.btnDeleteTask.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteTask.BorderRadius = 15;
            this.btnDeleteTask.BorderThickness = 3;
            this.btnDeleteTask.CheckedState.Parent = this.btnDeleteTask;
            this.btnDeleteTask.CustomImages.Parent = this.btnDeleteTask;
            this.btnDeleteTask.FillColor = System.Drawing.Color.Purple;
            this.btnDeleteTask.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteTask.ForeColor = System.Drawing.Color.White;
            this.btnDeleteTask.HoverState.Parent = this.btnDeleteTask;
            this.btnDeleteTask.Location = new System.Drawing.Point(1011, 106);
            this.btnDeleteTask.Name = "btnDeleteTask";
            this.btnDeleteTask.ShadowDecoration.Parent = this.btnDeleteTask;
            this.btnDeleteTask.Size = new System.Drawing.Size(193, 55);
            this.btnDeleteTask.TabIndex = 3;
            this.btnDeleteTask.Text = "Delete";
            this.btnDeleteTask.Click += new System.EventHandler(this.btnDeleteTask_Click);
            // 
            // cbCategoryFilter
            // 
            this.cbCategoryFilter.BackColor = System.Drawing.Color.Transparent;
            this.cbCategoryFilter.BorderColor = System.Drawing.Color.Black;
            this.cbCategoryFilter.BorderRadius = 22;
            this.cbCategoryFilter.BorderThickness = 3;
            this.cbCategoryFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbCategoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCategoryFilter.FillColor = System.Drawing.Color.Purple;
            this.cbCategoryFilter.FocusedColor = System.Drawing.Color.Empty;
            this.cbCategoryFilter.FocusedState.Parent = this.cbCategoryFilter;
            this.cbCategoryFilter.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCategoryFilter.ForeColor = System.Drawing.Color.Black;
            this.cbCategoryFilter.FormattingEnabled = true;
            this.cbCategoryFilter.HoverState.Parent = this.cbCategoryFilter;
            this.cbCategoryFilter.ItemHeight = 43;
            this.cbCategoryFilter.ItemsAppearance.Parent = this.cbCategoryFilter;
            this.cbCategoryFilter.Location = new System.Drawing.Point(343, 106);
            this.cbCategoryFilter.Name = "cbCategoryFilter";
            this.cbCategoryFilter.ShadowDecoration.Parent = this.cbCategoryFilter;
            this.cbCategoryFilter.Size = new System.Drawing.Size(302, 49);
            this.cbCategoryFilter.TabIndex = 5;
            this.cbCategoryFilter.SelectedIndexChanged += new System.EventHandler(this.cbCategoryFilter_SelectedIndexChanged);
            // 
            // cbStatusFiltaring
            // 
            this.cbStatusFiltaring.BackColor = System.Drawing.Color.Transparent;
            this.cbStatusFiltaring.BorderColor = System.Drawing.Color.Black;
            this.cbStatusFiltaring.BorderRadius = 22;
            this.cbStatusFiltaring.BorderThickness = 3;
            this.cbStatusFiltaring.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbStatusFiltaring.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatusFiltaring.FillColor = System.Drawing.Color.Purple;
            this.cbStatusFiltaring.FocusedColor = System.Drawing.Color.Empty;
            this.cbStatusFiltaring.FocusedState.Parent = this.cbStatusFiltaring;
            this.cbStatusFiltaring.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbStatusFiltaring.ForeColor = System.Drawing.Color.Black;
            this.cbStatusFiltaring.FormattingEnabled = true;
            this.cbStatusFiltaring.HoverState.Parent = this.cbStatusFiltaring;
            this.cbStatusFiltaring.ItemHeight = 43;
            this.cbStatusFiltaring.Items.AddRange(new object[] {
            "All",
            "Compleat",
            "Pending"});
            this.cbStatusFiltaring.ItemsAppearance.Parent = this.cbStatusFiltaring;
            this.cbStatusFiltaring.Location = new System.Drawing.Point(691, 106);
            this.cbStatusFiltaring.Name = "cbStatusFiltaring";
            this.cbStatusFiltaring.ShadowDecoration.Parent = this.cbStatusFiltaring;
            this.cbStatusFiltaring.Size = new System.Drawing.Size(302, 49);
            this.cbStatusFiltaring.TabIndex = 6;
            this.cbStatusFiltaring.SelectedIndexChanged += new System.EventHandler(this.cbStatusFiltaring_SelectedIndexChanged);
            // 
            // txtSearch
            // 
            this.txtSearch.BorderColor = System.Drawing.Color.Black;
            this.txtSearch.BorderRadius = 22;
            this.txtSearch.BorderThickness = 3;
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.DefaultText = "Search Item...";
            this.txtSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearch.DisabledState.Parent = this.txtSearch;
            this.txtSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearch.FillColor = System.Drawing.Color.Purple;
            this.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearch.FocusedState.Parent = this.txtSearch;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.ForeColor = System.Drawing.Color.Black;
            this.txtSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearch.HoverState.Parent = this.txtSearch;
            this.txtSearch.Location = new System.Drawing.Point(8, 106);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PasswordChar = '\0';
            this.txtSearch.PlaceholderText = "";
            this.txtSearch.SelectedText = "";
            this.txtSearch.SelectionStart = 14;
            this.txtSearch.ShadowDecoration.Parent = this.txtSearch;
            this.txtSearch.Size = new System.Drawing.Size(302, 60);
            this.txtSearch.TabIndex = 7;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txtSearch_MouseClick);
            // 
            // timer1
            // 
            this.timer1.Interval = 150;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe Print", 28.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(281, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(593, 82);
            this.label1.TabIndex = 8;
            this.label1.Text = "Organize your daily life";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sdaToolStripMenuItem,
            this.daadToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(211, 88);
            // 
            // sdaToolStripMenuItem
            // 
            this.sdaToolStripMenuItem.Name = "sdaToolStripMenuItem";
            this.sdaToolStripMenuItem.Size = new System.Drawing.Size(210, 28);
            this.sdaToolStripMenuItem.Text = "sda";
            // 
            // daadToolStripMenuItem
            // 
            this.daadToolStripMenuItem.Name = "daadToolStripMenuItem";
            this.daadToolStripMenuItem.Size = new System.Drawing.Size(210, 28);
            this.daadToolStripMenuItem.Text = "daad";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1237, 688);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.cbStatusFiltaring);
            this.Controls.Add(this.cbCategoryFilter);
            this.Controls.Add(this.btnDeleteTask);
            this.Controls.Add(this.btnAddTask);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.dgvShowTasks);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Activated += new System.EventHandler(this.Form1_Activated);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvShowTasks)).EndInit();
            this.guna2Panel1.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView dgvShowTasks;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Button btnAddTask;
        private Guna.UI2.WinForms.Guna2Button btnDeleteTask;
        private Guna.UI2.WinForms.Guna2ComboBox cbCategoryFilter;
        private Guna.UI2.WinForms.Guna2ComboBox cbStatusFiltaring;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2Button btncalculat;
        private Guna.UI2.WinForms.Guna2Button btnCategoryManager;
        private Guna.UI2.WinForms.Guna2Button btnTimer;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem sdaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem daadToolStripMenuItem;
    }
}

