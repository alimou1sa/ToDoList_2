namespace To_Do_List_2
{
    partial class clsCalculatePercentage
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
            this.guna2RadialGauge1 = new Guna.UI2.WinForms.Guna2RadialGauge();
            this.cbDate = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbCategory = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnCalculate = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // guna2RadialGauge1
            // 
            this.guna2RadialGauge1.ArrowColor = System.Drawing.Color.Black;
            this.guna2RadialGauge1.ArrowThickness = 8;
            this.guna2RadialGauge1.BackColor = System.Drawing.Color.Transparent;
            this.guna2RadialGauge1.FillColor = System.Drawing.Color.Purple;
            this.guna2RadialGauge1.Font = new System.Drawing.Font("Verdana", 8.2F);
            this.guna2RadialGauge1.ForeColor = System.Drawing.Color.Black;
            this.guna2RadialGauge1.Location = new System.Drawing.Point(395, 202);
            this.guna2RadialGauge1.MinimumSize = new System.Drawing.Size(30, 30);
            this.guna2RadialGauge1.Name = "guna2RadialGauge1";
            this.guna2RadialGauge1.ProgressColor = System.Drawing.Color.Navy;
            this.guna2RadialGauge1.ProgressColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.guna2RadialGauge1.ProgressThickness = 30;
            this.guna2RadialGauge1.Size = new System.Drawing.Size(281, 281);
            this.guna2RadialGauge1.TabIndex = 0;
            // 
            // cbDate
            // 
            this.cbDate.BackColor = System.Drawing.Color.Transparent;
            this.cbDate.BorderColor = System.Drawing.Color.Black;
            this.cbDate.BorderRadius = 11;
            this.cbDate.BorderThickness = 3;
            this.cbDate.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDate.FocusedColor = System.Drawing.Color.Empty;
            this.cbDate.FocusedState.Parent = this.cbDate;
            this.cbDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbDate.ForeColor = System.Drawing.Color.Black;
            this.cbDate.FormattingEnabled = true;
            this.cbDate.HoverState.Parent = this.cbDate;
            this.cbDate.ItemHeight = 45;
            this.cbDate.Items.AddRange(new object[] {
            "Today",
            "This Week",
            "This Month"});
            this.cbDate.ItemsAppearance.Parent = this.cbDate;
            this.cbDate.Location = new System.Drawing.Point(395, 102);
            this.cbDate.Name = "cbDate";
            this.cbDate.ShadowDecoration.Parent = this.cbDate;
            this.cbDate.Size = new System.Drawing.Size(281, 51);
            this.cbDate.TabIndex = 1;
            // 
            // cbCategory
            // 
            this.cbCategory.BackColor = System.Drawing.Color.Transparent;
            this.cbCategory.BorderColor = System.Drawing.Color.Black;
            this.cbCategory.BorderRadius = 11;
            this.cbCategory.BorderThickness = 3;
            this.cbCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCategory.FocusedColor = System.Drawing.Color.Empty;
            this.cbCategory.FocusedState.Parent = this.cbCategory;
            this.cbCategory.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCategory.ForeColor = System.Drawing.Color.Black;
            this.cbCategory.FormattingEnabled = true;
            this.cbCategory.HoverState.Parent = this.cbCategory;
            this.cbCategory.ItemHeight = 45;
            this.cbCategory.ItemsAppearance.Parent = this.cbCategory;
            this.cbCategory.Location = new System.Drawing.Point(48, 102);
            this.cbCategory.Name = "cbCategory";
            this.cbCategory.ShadowDecoration.Parent = this.cbCategory;
            this.cbCategory.Size = new System.Drawing.Size(281, 51);
            this.cbCategory.TabIndex = 2;
            this.cbCategory.SelectedValueChanged += new System.EventHandler(this.cbCategory_SelectedValueChanged);
            // 
            // btnCalculate
            // 
            this.btnCalculate.BorderRadius = 23;
            this.btnCalculate.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            this.btnCalculate.BorderThickness = 6;
            this.btnCalculate.CheckedState.Parent = this.btnCalculate;
            this.btnCalculate.CustomImages.Parent = this.btnCalculate;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.HoverState.Parent = this.btnCalculate;
            this.btnCalculate.Location = new System.Drawing.Point(120, 488);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.ShadowDecoration.Parent = this.btnCalculate;
            this.btnCalculate.Size = new System.Drawing.Size(209, 80);
            this.btnCalculate.TabIndex = 3;
            this.btnCalculate.Text = "calculate";
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // clsCalculatePercentage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(748, 603);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.cbCategory);
            this.Controls.Add(this.cbDate);
            this.Controls.Add(this.guna2RadialGauge1);
            this.Name = "clsCalculatePercentage";
            this.Text = "clsCalculatePercentage";
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2RadialGauge guna2RadialGauge1;
        private Guna.UI2.WinForms.Guna2ComboBox cbDate;
        private Guna.UI2.WinForms.Guna2ComboBox cbCategory;
        private Guna.UI2.WinForms.Guna2Button btnCalculate;
    }
}