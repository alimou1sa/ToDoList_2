using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoListDataAccessLayer;
using System.Data;

namespace ToDoListBusnissLayer
{
    public class clsCategory
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int CategoryID { get; set; }
        public string Category { get; set; }


        public clsCategory()
        {
            this.CategoryID = 0;
            this.Category = "";
            Mode = enMode.AddNew;


        }

        private clsCategory(int CategoryID,string Category)
        {
            this.CategoryID = CategoryID;
            this.Category = Category;
            Mode = enMode.Update;

        }

        public static clsCategory FindByID(int CategoryID)
        {
            string Category = "";

            if (clsCategoryData.GetCategoriesInfoByID(CategoryID, ref Category))

                return new clsCategory(CategoryID, Category);

            else

                return null;
        }

        public static clsCategory FindByCategoryName(string Category)
        {
            int CategoryID =0;

            if (clsCategoryData.GetCategoriesInfoByCategoryName(Category, ref CategoryID))

                return new clsCategory(CategoryID, Category);

            else

                return null;
        }

        public static DataTable GetAllCategory()
        {
            return clsCategoryData.GetAllCountries();
        }

        private bool _AddNewCategory()
        {
            this.CategoryID = clsCategoryData.AddNewCategory(this.Category);

            return (this.CategoryID != 0);
        }

        private bool _UpdateCategory()
        {
            return clsCategoryData.UpdateCatecory(this.CategoryID, this.Category);

        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCategory())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else

                        return false;

                case enMode.Update:

                    return _UpdateCategory();

            }

            return false;
        }

        public static bool DeleteCategory(int CategoryID)
        {
            return clsCategoryData.DeleteCategory(CategoryID);
        }

        public static bool isCategoryExist(int CategoryID)
        {
            return clsCategoryData.IsCategoryExist(CategoryID);
        }



    }
}
