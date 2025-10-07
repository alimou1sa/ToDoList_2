namespace To_Do_List_2
{
    partial class clsCategoryManager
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
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnRemoveCategory = new Guna.UI2.WinForms.Guna2Button();
            this.btnAddNewCategory = new Guna.UI2.WinForms.Guna2Button();
            this.txtNewCategory = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2Panel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel1.BorderColor = System.Drawing.Color.Black;
            this.guna2Panel1.BorderRadius = 15;
            this.guna2Panel1.BorderThickness = 5;
            this.guna2Panel1.Controls.Add(this.btnRemoveCategory);
            this.guna2Panel1.Controls.Add(this.btnAddNewCategory);
            this.guna2Panel1.Controls.Add(this.txtNewCategory);
            this.guna2Panel1.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.guna2Panel1.FillColor = System.Drawing.Color.Purple;
            this.guna2Panel1.ForeColor = System.Drawing.Color.Tomato;
            this.guna2Panel1.Location = new System.Drawing.Point(245, 199);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.ShadowDecoration.Parent = this.guna2Panel1;
            this.guna2Panel1.Size = new System.Drawing.Size(468, 359);
            this.guna2Panel1.TabIndex = 0;
            // 
            // btnRemoveCategory
            // 
            this.btnRemoveCategory.CheckedState.Parent = this.btnRemoveCategory;
            this.btnRemoveCategory.CustomImages.Parent = this.btnRemoveCategory;
            this.btnRemoveCategory.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveCategory.ForeColor = System.Drawing.Color.Black;
            this.btnRemoveCategory.HoverState.Parent = this.btnRemoveCategory;
            this.btnRemoveCategory.Location = new System.Drawing.Point(270, 269);
            this.btnRemoveCategory.Name = "btnRemoveCategory";
            this.btnRemoveCategory.ShadowDecoration.Parent = this.btnRemoveCategory;
            this.btnRemoveCategory.Size = new System.Drawing.Size(180, 45);
            this.btnRemoveCategory.TabIndex = 2;
            this.btnRemoveCategory.Text = "Remove";
            this.btnRemoveCategory.Click += new System.EventHandler(this.btnRemoveCategory_Click);
            // 
            // btnAddNewCategory
            // 
            this.btnAddNewCategory.CheckedState.Parent = this.btnAddNewCategory;
            this.btnAddNewCategory.CustomImages.Parent = this.btnAddNewCategory;
            this.btnAddNewCategory.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewCategory.ForeColor = System.Drawing.Color.Black;
            this.btnAddNewCategory.HoverState.Parent = this.btnAddNewCategory;
            this.btnAddNewCategory.Location = new System.Drawing.Point(63, 269);
            this.btnAddNewCategory.Name = "btnAddNewCategory";
            this.btnAddNewCategory.ShadowDecoration.Parent = this.btnAddNewCategory;
            this.btnAddNewCategory.Size = new System.Drawing.Size(180, 45);
            this.btnAddNewCategory.TabIndex = 1;
            this.btnAddNewCategory.Text = "Add New";
            this.btnAddNewCategory.Click += new System.EventHandler(this.btnAddNewCategory_Click);
            // 
            // txtNewCategory
            // 
            this.txtNewCategory.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNewCategory.DefaultText = "";
            this.txtNewCategory.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNewCategory.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNewCategory.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNewCategory.DisabledState.Parent = this.txtNewCategory;
            this.txtNewCategory.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNewCategory.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNewCategory.FocusedState.Parent = this.txtNewCategory;
            this.txtNewCategory.Font = new System.Drawing.Font("Segoe UI Semibold", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewCategory.ForeColor = System.Drawing.Color.Black;
            this.txtNewCategory.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNewCategory.HoverState.Parent = this.txtNewCategory;
            this.txtNewCategory.Location = new System.Drawing.Point(90, 48);
            this.txtNewCategory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtNewCategory.Name = "txtNewCategory";
            this.txtNewCategory.PasswordChar = '\0';
            this.txtNewCategory.PlaceholderText = "";
            this.txtNewCategory.SelectedText = "";
            this.txtNewCategory.ShadowDecoration.Parent = this.txtNewCategory;
            this.txtNewCategory.Size = new System.Drawing.Size(332, 75);
            this.txtNewCategory.TabIndex = 0;
            this.txtNewCategory.TextChanged += new System.EventHandler(this.txtNewCategory_TextChanged);
            // 
            // clsCategoryManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(749, 589);
            this.Controls.Add(this.guna2Panel1);
            this.Name = "clsCategoryManager";
            this.Text = "clsCategoryManager";
            this.guna2Panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Button btnRemoveCategory;
        private Guna.UI2.WinForms.Guna2Button btnAddNewCategory;
        private Guna.UI2.WinForms.Guna2TextBox txtNewCategory;
    }
}