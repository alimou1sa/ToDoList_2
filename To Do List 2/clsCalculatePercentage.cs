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
    public partial class clsCalculatePercentage : Form
    {
        public clsCalculatePercentage()
        {
            InitializeComponent();
            FillCategoriesInComoboBox();
        }

        public void FillCategoriesInComoboBox()
        {
            DataTable dtCountries = clsCategory.GetAllCategory();

            cbCategory.Items.Clear();
            foreach (DataRow row in dtCountries.Rows)
            {
                cbCategory.Items.Add(row["Category"]);
            }

        }

        byte TaskDate()
        {

            if (cbDate.SelectedIndex == 0)
            {
                return 1;

            }

            if (cbDate.SelectedIndex == 1)
            {
                return 7;
            }

            if (cbDate.SelectedIndex == 2)
            {
                return 30;
            }
            return 1;
        }

        int CurrentCategory = 0;
   
        private void btnCalculate_Click(object sender, EventArgs e)
        {

            DataTable DateAndStatusFilter = new DataTable();
            DateAndStatusFilter = clsTasks.GetTasksByDate(0, TaskDate(), CurrentCategory);

            DataTable AllTAsk = new DataTable();
            AllTAsk = clsTasks.GetTasksByDateAndStatus(0, TaskDate(), "Complete", CurrentCategory);


            if (Convert.ToInt32(AllTAsk.Rows.Count) == 0)
            {
                MessageBox.Show("You must Add a Task ");
                return;
            }

            if ((Convert.ToInt32(DateAndStatusFilter.Rows.Count) == 0))
            {
                guna2RadialGauge1.Value = 0;
                return;
            }

            guna2RadialGauge1.Value = (Convert.ToInt32(
                AllTAsk.Rows.Count) * 100) / Convert.ToInt32(DateAndStatusFilter.Rows.Count);




        }

        private void cbCategory_SelectedValueChanged(object sender, EventArgs e)
        {

            if (cbCategory.SelectedIndex == 0)
            {
                CurrentCategory = clsCategory.FindByCategoryName(cbCategory.Items[0].ToString()).CategoryID;

                return;
            }

            if (cbCategory.SelectedIndex == 1)
            {
                CurrentCategory = clsCategory.FindByCategoryName(cbCategory.Items[1].ToString()).CategoryID;
                return;
            }
            if (cbCategory.SelectedIndex == 2)
            {

                CurrentCategory = clsCategory.FindByCategoryName(cbCategory.Items[2].ToString()).CategoryID;

                return;
            }
            if (cbCategory.SelectedIndex == 3)
            {

                CurrentCategory = clsCategory.FindByCategoryName(cbCategory.Items[3].ToString()).CategoryID;

                return;
            }

            if (cbCategory.SelectedIndex == 4)
            {


                CurrentCategory = clsCategory.FindByCategoryName(cbCategory.Items[4].ToString()).CategoryID;

                return;
            }

            if (cbCategory.SelectedIndex == 5)
            {
                CurrentCategory = clsCategory.FindByCategoryName(cbCategory.Items[5].ToString()).CategoryID;
                return;
            }
        }
    }
}
