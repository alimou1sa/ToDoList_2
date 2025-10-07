using Guna.UI2.WinForms.Suite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToDoListBusnissLayer;

namespace To_Do_List_2
{
    public partial class AddForm : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private Form1 form1;
        private int _ID = -1;
        clsTasks _Tasks;

        public AddForm(Form1 form,int ID)
        {
            InitializeComponent();
            this.form1 = form;
            _FillCategoriesInComoboBox();
            _ID = ID;

            if (_ID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        private void _FillCategoriesInComoboBox()
        {
            DataTable dtCountries = clsCategory.GetAllCategory();

            foreach (DataRow row in dtCountries.Rows)
            {
                cbCategory.Items.Add(row["Category"]);
            }

        }

        private void _LoadData()
        {

            _FillCategoriesInComoboBox();
             cbCategory.SelectedIndex = 0;

            if (_Mode == enMode.AddNew)
            {
                lblMode.Text = "Add New Contact";
                _Tasks = new clsTasks();
                return;
            }

            _Tasks = clsTasks.FindByID(_ID);

            if (_Tasks == null)
            {

                MessageBox.Show("This form will be closed because No Contact with ID = " + _ID);
                this.Close();

                return;
            }

            lblMode.Text = "Edit Contact ID = " + _ID;
            LableID.Text = _ID.ToString();
            CheckBox.Checked = false;
            txtDescription.Text = _Tasks.Description;
            dtpStartDate.Value = (DateTime)_Tasks.StartDate;
            dtpEndDate.Value = (DateTime)_Tasks.EndDate;
            txtStatus.Text = _Tasks.Status;

            //this will select the country in the combobox.
            cbCategory.SelectedIndex = cbCategory.FindString(clsCategory.FindByID(_Tasks.CategoryID).Category);

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int CategoryID = clsCategory.FindByCategoryName(cbCategory.Text).CategoryID;


            _Tasks.Description = txtDescription.Text;
            _Tasks.Status =txtStatus.Text;
            _Tasks.CategoryID = CategoryID;
            _Tasks.StartDate = dtpStartDate.Value;
            _Tasks.EndDate = dtpEndDate.Value;

            if (_Tasks.Save())
            {
                MessageBox.Show("Country Added Successfully with id=" + _Tasks.ID);
               form1.RefreshTasks();
                
            }

            _Mode = enMode.Update;
            lblMode.Text = "Edit Contact ID = " + _Tasks.ID;
            LableID.Text = _Tasks.ID.ToString();

        }

        private int _ChooseCategory()
        {

            if (cbCategory.SelectedIndex == 0)
            {
                return clsCategory.FindByCategoryName(cbCategory.Items[0].ToString()).CategoryID;

            }

            if (cbCategory.SelectedIndex == 1)
            {
                return clsCategory.FindByCategoryName(cbCategory.Items[1].ToString()).CategoryID;

            }
            if (cbCategory.SelectedIndex == 2)
            {

                return clsCategory.FindByCategoryName(cbCategory.Items[2].ToString()).CategoryID;

            }
            if (cbCategory.SelectedIndex == 3)
            {
                return clsCategory.FindByCategoryName(cbCategory.Items[3].ToString()).CategoryID;

            }

            if (cbCategory.SelectedIndex == 4)
            {
                return clsCategory.FindByCategoryName(cbCategory.Items[4].ToString()).CategoryID;

            }

            if (cbCategory.SelectedIndex == 5)
            {
                return clsCategory.FindByCategoryName(cbCategory.Items[5].ToString()).CategoryID;
            }

            return 0;
        }

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblCheck_Click(object sender, EventArgs e)
        {

        }

        private void AddForm_Load(object sender, EventArgs e)
        {
            _LoadData();

        }
    }
}
