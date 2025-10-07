using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoListDataAccessLayer;

namespace ToDoListBusnissLayer
{
    public class clsTasks
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int ID { set; get; }
        public bool Check { set; get; }
        public string Description { set; get; }
        public DateTime StartDate { set; get; }
        public DateTime EndDate{ set; get; }
        public string Status { set; get; }
        public int CategoryID { set; get; }

        public clsTasks()
        {

            this.ID = -1;
            this.Check = false;
            this.Description = "";
            this.StartDate = DateTime.Now;
            this.EndDate = DateTime.Now;
            this.Status = "";
            this.CategoryID =0;

            Mode = enMode.AddNew;
        }

        private clsTasks(int ID,bool Check, string Description,DateTime StaryDate,DateTime EndDate,
            string Status, int CategoryID)
        {

            this.ID = ID;
            this.Check = Check;
            this.Description = Description;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
            this.Status = Status;
            this.CategoryID = CategoryID;

            Mode = enMode.Update;

        }

        public static clsTasks FindByID(int ID)
        {
           string Status ="";
            int CategoryID = 0;
            string Description = "";
            DateTime startDate = DateTime.Now, EndDate = DateTime.Now;
            bool Check = false;

            if (clsToDoListData.GetTasksInfoByID(ID,ref CategoryID ,ref Status,
                ref Description, ref startDate, ref EndDate,ref Check))

                return new clsTasks(ID, Check, Description, startDate, EndDate, Status, CategoryID);

            else

                return null;

        }

        public static DataTable GetTasksByStatusAndCategory(int categoryID,string status)
        {
            return clsToDoListData.GetAllTasksByCategoryIDAndStatus(categoryID, status);
        }

        public static DataTable GetTasksByDate(byte From, byte To, int CategoryID)
        {
            return clsToDoListData.GetAllTasksByDate(From, To,CategoryID);
        }

        public static DataTable GetTasksByDateAndStatus(byte From, byte To,string Status, int CategoryID)
        {
            return clsToDoListData.GetAllTasksByDateAndStatus(From, To, Status,CategoryID);
        }

        public static DataTable GetAllTasksByDescrption(char[] StartWith)
        {
            return clsToDoListData.GetAllTasksByDescrption(StartWith);

        }

        public static DataTable GetAllTasksByCategoryID(int CategoryID)
        {
            return clsToDoListData.GetAllTasksByCategoryID(CategoryID);

        }

        private bool _AddNewTask()
        {
            this.ID = clsToDoListData.AddNewTask(this.CategoryID, this.Status, this.Description,
                this.StartDate, this.EndDate,this.Check);

            return (this.ID != -1);
        }

        private bool _UpdateTask()
        {
            return clsToDoListData.UpdateTask(this.ID, this.CategoryID,this.Status,
                this.Description, this.StartDate, this.EndDate,this.Check);

        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:

                    if(_AddNewTask())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    
                        return false;
                    
                case enMode.Update:

                    return _UpdateTask();

            }

            return false;

        }

        public static bool DeleteTask(int ID)
        {
            return clsToDoListData.DeleteTask(ID);
        }

        public static bool isTaskExist(int ID)
        {
            return clsToDoListData.IsTaskExist(ID);
        }


    }
}
