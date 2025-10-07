using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToDoListBusnissLayer;
namespace To_Do_List_2
{
    public partial class clsCategoryManager : Form
    {
        private Form1 _form;
        public clsCategoryManager(Form1 form)
        {
            InitializeComponent();
            _form = form;
        }

        private bool checkisnull()
        {

            ErrorProvider noty = new ErrorProvider();

            if (string.IsNullOrEmpty(txtNewCategory.Text))
            {

                noty.SetError(txtNewCategory, "Text Should have a value!");

                txtNewCategory.Focus();

                return true;
            }
            return false;

        }

        private bool AddItemToCombobox(string CategoryName)
        {
            if(checkisnull())
            {
                return false;
            }

            if (_form.CbCategory().Items.Count >= 5)
            {
                MessageBox.Show("You Cannot Add New Category", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else
            {
                clsCategory category = new clsCategory();
                category.Category = CategoryName;
                category.Save();
                 
                    return true;

            }

            return false;
        }

        private bool RemoveItemFromCombobox(string CategoryName)
        {

            if (checkisnull())
            {
                return false;
            }

            for (int i = 0; i < _form.CbCategory().Items.Count; i++)
            {

                if (_form.CbCategory().Items[i].ToString().ToLower() == CategoryName.ToLower())
                {
                    int ID = clsCategory.FindByCategoryName(CategoryName).CategoryID;
                    clsCategory.DeleteCategory(ID);
 
                    return true;

                }
            }

            return false;
   
        }

        private void btnAddNewCategory_Click(object sender, EventArgs e)
        {


            if (AddItemToCombobox(txtNewCategory.Text))
            {

                if (MessageBox.Show("Add Up", txtNewCategory.Text + " Added") == DialogResult.OK)
                {
                    _form.FillCategoriesInComoboBox();
                    txtNewCategory.Text = "";
                    txtNewCategory.Focus();
                }
            }

        }

        private void btnRemoveCategory_Click(object sender, EventArgs e)
        {

            if (RemoveItemFromCombobox(txtNewCategory.Text))
            {
                if (MessageBox.Show("It has been successfully Removed", txtNewCategory.Text + " remover") == DialogResult.OK)
                {
                    _form.FillCategoriesInComoboBox();
                    txtNewCategory.Text = "";
                    txtNewCategory.Focus();
                }
            }
            else
            {
                MessageBox.Show("You Cannot find this Category", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void txtNewCategory_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
