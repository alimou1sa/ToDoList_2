using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ToDoListDataAccessLayer
{
    public class clsToDoListData
    {

        public static bool GetTasksInfoByID( int ID,ref int CategoryID,ref string Status, 
          ref string Description, ref DateTime StartDate, ref DateTime EndDate, ref bool Check)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT * from Tasks
                       where ID=@ID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID",ID);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    isFound = true;

                    Check = (bool)reader["_Check"];
                    StartDate = (DateTime)reader["StartDate"];
                    EndDate = (DateTime)reader["EndDate"];
                    Status = (string)reader["Status"];

                    CategoryID = (int)reader["CategoryID"];

                    if (reader["Description"] != DBNull.Value)
                    {
                        Description = (string)reader["Description"];
                    }
                    else
                    {
                        Description = "";
                    }

                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                isFound = false;
            }

            finally
            {
                connection.Close();
            }

            return isFound;

        }

        public static DataTable GetAllTasksByCategoryIDAndStatus(int CategoryID, string Status)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT Tasks.ID, Tasks._Check, Tasks.Description,
                                 Tasks.StartDate,  Tasks.EndDate, Tasks.Status from  Tasks 
                     where CategoryID=@CategoryID and Status=@Status";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Status", Status);
            command.Parameters.AddWithValue("@CategoryID", CategoryID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if(reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);

            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static DataTable GetAllTasksByDate(byte From,byte TO, int CategoryID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

           string query = @"select * from 
               (
               select*, Age = DATEDIFF(DAY ,StartDate ,EndDate) from Tasks
               )r
               where 
               (r.Age between @From and @TO)
               and (getDate()>=StartDate and getDate()<=EndDate)
               and (CategoryID=@CategoryID)";
               
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            command.Parameters.AddWithValue("@From", From);
            command.Parameters.AddWithValue("@TO", TO);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);

            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static DataTable GetAllTasksByDateAndStatus(byte From, byte TO,string Status, int CategoryID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"select * from 
                             (
                             select*, Age = DATEDIFF(DAY ,StartDate ,EndDate) from Tasks
                             )r
                             where (Status=@Status) and
                             (r.Age between @From and @TO)
                             and (getDate()>=StartDate and getDate()<=EndDate)
                             and (CategoryID=@CategoryID)
                             ";
                             
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            command.Parameters.AddWithValue("@Status", Status);
            command.Parameters.AddWithValue("@From", From);
            command.Parameters.AddWithValue("@TO", TO);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);

            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static DataTable GetAllTasksByDescrption(char[] StartWith)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT Tasks.ID, Tasks._Check, Tasks.Description,
Tasks.StartDate,
                              Tasks.EndDate, Tasks.Status from Tasks
                             where Tasks.Description like ''+@StartWith+'%'";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@StartWith", StartWith);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);

            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static DataTable GetAllTasksByCategoryID(int CategoryID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"SELECT Tasks.ID, Tasks._Check, Tasks.Description, 
Tasks.StartDate,
                              Tasks.EndDate, Tasks.Status from Tasks
                 where CategoryID=@CategoryID";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@CategoryID", CategoryID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);

            }
            finally
            {
                connection.Close();
            }

            return dt;
        }


        public static int AddNewTask(int CategoryID, string Status,
          string Description, DateTime StartDate, DateTime EndDate,bool Check)
        {
            int ID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Tasks
           ([_Check]
		   ,[Description]
           ,[StartDate]
           ,[EndDate]
           ,[Status]
		   ,[CategoryID])
     VALUES
           ( @Check
		   ,@Description
           ,@StartDate
           ,@EndDate
           ,@Status
		   ,@CategoryID)
SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Check", Check);
            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            command.Parameters.AddWithValue("@Status", Status);
            command.Parameters.AddWithValue("@ID", ID);

            if (Description != "")
                command.Parameters.AddWithValue("@Description", Description);
            else
                command.Parameters.AddWithValue("@Description", System.DBNull.Value);

            command.Parameters.AddWithValue("@EndDate", EndDate);
            command.Parameters.AddWithValue("@StartDate", StartDate);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ID = insertedID;
                }
            }

            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);

            }

            finally
            {
                connection.Close();
            }


            return ID;
        }


        public static bool UpdateTask(int PersonID, int CategoryID, string Status,
          string Description, DateTime StartDate, DateTime EndDate,bool Check)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE [dbo].[Tasks]
             SET

       [_Check]=@Check
      ,[Description] = @Description
      ,[CategoryID] = @CategoryID
      ,[StartDate] =@StartDate
      ,[EndDate] = @EndDate
      ,[Status] = @Status

            WHERE PersonID=@PersonID;";
            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@Check", Check);
            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            command.Parameters.AddWithValue("@Status", Status);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            if (Description != "")
                command.Parameters.AddWithValue("@Description", Description);
            else
                command.Parameters.AddWithValue("@Description", System.DBNull.Value);

            command.Parameters.AddWithValue("@EndDate", EndDate);
            command.Parameters.AddWithValue("@StartDate", StartDate);

            try
            {

                connection.Open();
                rowsAffected = command.ExecuteNonQuery();


            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                return false;
            }

            finally 
             { 
                connection.Close(); 
             }

            return (rowsAffected > 0);
        }


        public static bool DeleteTask(int ID)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Delete Tasks 
                                where ID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);

        }


        public static bool IsTaskExist(int ID)
        {


            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT Found=1 FROM Tasks WHERE ID = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;

        }


    }
}
