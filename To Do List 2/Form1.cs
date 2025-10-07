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
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private int CurrentCategory = 0;

        public void RefreshTasks()
        {
            dgvShowTasks.DataSource = clsTasks.GetAllTasksByCategoryID(CurrentCategory);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
             RefreshTasks();
             FillCategoriesInComoboBox();
            cbStatusFiltaring.SelectedIndex = 0;
            cbCategoryFilter.SelectedIndex = 0;

        }

         Label lbl = new Label();

        private void _ShowLabelMessage(string Message)
        {

            lbl.Size = new Size(153, 73);
            lbl.Location= new System.Drawing.Point(64, 8);
            lbl.Text = Message;
            lbl.ForeColor = System.Drawing.Color.Black;
            lbl.Font = new Font("Segoe Script", 14);
            lbl.BackColor = System.Drawing.Color.Gold;

            this.Controls.Add(lbl);

        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            clsTasks Task = new clsTasks();
            
            Task.Check = false;
            Task.Description = "Add Description";
            Task.StartDate = DateTime.Now;
            Task.EndDate = DateTime.Now.AddDays(4);
            Task.Status = "Pending";
            Task.CategoryID = CurrentCategory;

            if (Task.Save())
            {
               RefreshTasks();
                _ShowLabelMessage("Added Succesfully");
                timer1.Start();
            }

        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            
            if(clsTasks.isTaskExist((int)dgvShowTasks.CurrentRow.Cells["ID"].Value))
            {
                if (clsTasks.DeleteTask((int)dgvShowTasks.CurrentRow.Cells["ID"].Value))
                {
                    MessageBox.Show("Country Deleted Successfully.");
                    RefreshTasks();

                }
            }

        }

        private void cbStatusFiltaring_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbStatusFiltaring.SelectedIndex == 0)
            {

              dgvShowTasks.DataSource =clsTasks.GetAllTasksByCategoryID(CurrentCategory);
                return;
            }

            if (cbStatusFiltaring.SelectedIndex == 1)
            {
               dgvShowTasks.DataSource = clsTasks.GetTasksByStatusAndCategory(CurrentCategory, "Complete");
        
                return;
            }
            if (cbStatusFiltaring.SelectedIndex == 2)
            {
               dgvShowTasks.DataSource = clsTasks.GetTasksByStatusAndCategory(CurrentCategory, "Pending");

                return;
            }

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvShowTasks.DataSource = clsTasks.GetAllTasksByDescrption(txtSearch.Text.ToCharArray());
        }

        private void btnTimer_Click(object sender, EventArgs e)
        {

            clsTimerForm frm = new clsTimerForm();
            frm.Show();

        }

        private void btnCategoryManager_Click(object sender, EventArgs e)
        {
            clsCategoryManager cm = new clsCategoryManager(this);
            cm.Show();

        }

        public ComboBox CbCategory()
        {
            return this.cbCategoryFilter;
        }

        public void FillCategoriesInComoboBox()
        {
            DataTable dtCountries = clsCategory.GetAllCategory();

            cbCategoryFilter.Items.Clear();
            foreach (DataRow row in dtCountries.Rows)
            {
                cbCategoryFilter.Items.Add(row["Category"]);
            }

        }

        private void cbCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbCategoryFilter.SelectedIndex == 0)
            {
                CurrentCategory = clsCategory.FindByCategoryName(cbCategoryFilter.Items[0].ToString()).CategoryID;
                dgvShowTasks.DataSource = clsTasks.GetAllTasksByCategoryID(CurrentCategory);
                return;
            }

            if (cbCategoryFilter.SelectedIndex == 1)
            {
                CurrentCategory = clsCategory.FindByCategoryName(cbCategoryFilter.Items[1].ToString()).CategoryID;
                dgvShowTasks.DataSource = clsTasks.GetAllTasksByCategoryID(CurrentCategory);
                return;
            }
            if (cbCategoryFilter.SelectedIndex == 2)
            {
                CurrentCategory = clsCategory.FindByCategoryName(cbCategoryFilter.Items[2].ToString()).CategoryID;
                dgvShowTasks.DataSource = clsTasks.GetAllTasksByCategoryID(CurrentCategory);
                return;
            }
            if (cbCategoryFilter.SelectedIndex == 3)
            {
                CurrentCategory = clsCategory.FindByCategoryName(cbCategoryFilter.Items[3].ToString()).CategoryID;
                dgvShowTasks.DataSource = clsTasks.GetAllTasksByCategoryID(CurrentCategory);
                return;
            }

            if (cbCategoryFilter.SelectedIndex == 4)
            {
                CurrentCategory = clsCategory.FindByCategoryName(cbCategoryFilter.Items[4].ToString()).CategoryID;
                dgvShowTasks.DataSource = clsTasks.GetAllTasksByCategoryID(CurrentCategory);
                return;
            }

            if (cbCategoryFilter.SelectedIndex == 5)
            {
                CurrentCategory = clsCategory.FindByCategoryName(cbCategoryFilter.Items[5].ToString()).CategoryID;
                dgvShowTasks.DataSource = clsTasks.GetAllTasksByCategoryID(CurrentCategory);
                return;
            }
 
        }

        private void btncalculat_Click(object sender, EventArgs e)
        {
            clsCalculatePercentage cp = new clsCalculatePercentage();
            cp.Show();
        }

        private void txtSearch_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtSearch.Text == "Search Item...")
                txtSearch.Text = "";
        }

        private void _UpdateTask(int ID)
        {

            if (clsTasks.isTaskExist(ID))
            {
                clsTasks task = clsTasks.FindByID(ID);

                task.Check = (bool)dgvShowTasks.CurrentRow.Cells["_Check"].Value;
                task.Description = dgvShowTasks.CurrentRow.Cells["Description"].Value.ToString();
                task.Status = dgvShowTasks.CurrentRow.Cells["Status"].Value.ToString();
                task.CategoryID = CurrentCategory;
                task.StartDate = (DateTime)dgvShowTasks.CurrentRow.Cells["StartDate"].Value;
                task.EndDate = (DateTime)dgvShowTasks.CurrentRow.Cells["EndDate"].Value;

                if (MessageBox.Show("Do You Want To Modify This Task  with id = " + task.ID, " ",MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    if (task.Save())
                    {
                        _ShowLabelMessage("Successfully Modified");
                        timer1.Start();
                    }
                }
                RefreshTasks();
            }
        }

        private void dgvShowTasks_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            int ID = (int)dgvShowTasks.CurrentRow.Cells["ID"].Value;

            bool isChecked = Convert.ToBoolean(dgvShowTasks.CurrentRow.Cells["_Check"].Value);

            if (isChecked)
            {
                dgvShowTasks.CurrentRow.Cells["Status"].Value = "Complete";
            }

            if (!isChecked)
            {
                dgvShowTasks.CurrentRow.Cells["Status"].Value = "Pending";

            }

                _UpdateTask(ID);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbl.Height -= 3;
                            
            if (lbl.Height <= 0)
            {
                this.Controls.Remove(lbl);
                lbl.Dispose();
                timer1.Stop();
            }

        }

        private void Form1_Activated(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
