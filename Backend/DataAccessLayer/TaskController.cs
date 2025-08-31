using IntroSE.Kanban.Backend.DataAccessLayer.DAOs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using IntroSE.Kanban.Backend.BusinessLayer;


namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class TaskController
    {
        private readonly string _connectionString;
        private readonly string TaskTable ;
        private const string TableName = "Tasks";
        private const string TaskIDFieldName = "TaskId";
        private const string TaskTitleFieldName = "Title";
        private const string TaskDescriptionFieldName = "Description";
        private const string TaskDueDateFieldName = "DueDate";
        private const string CreationTimeFieldName = "Creation Time";
        private const string TaskAssigneEmail = "assigne_email";
        private const string ColumnOrdinalFieldName = "ColumnOrdinal";
   

        public TaskController()
        {

            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db "));
            this._connectionString = $"Data Source={path}; Version=3";
            this.TaskTable = TableName;


        }
        /// <summary>
        /// this function inserts a task to Tasks Table in Data Base
        /// </summary>
        /// <param name="taskDAO"></param>
        /// <returns>return true if task was added else return false </returns>
        internal bool AddTask(TaskDAO taskDAO)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                int res = -1;
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    connection.Open();
                    command.CommandText = $"INSERT INTO {TaskTable} ({TaskIDFieldName}, Title, Description, assignee_email, DueDate, CreationTime,{ColumnOrdinalFieldName}) " +
                                          "VALUES (@TaskId, @Title, @Description, @assignee_email, @DueDate, @CreationTime, @ColumnOrdinal)";

                    command.Parameters.AddWithValue(@"TaskId", taskDAO.ID);
                    command.Parameters.AddWithValue(@"Title", taskDAO.tittle);
                    command.Parameters.AddWithValue(@"Description", taskDAO.Desctiption);
                    command.Parameters.AddWithValue(@"assignee_email", taskDAO.Assignee_Email);
                    command.Parameters.AddWithValue(@"DueDate", taskDAO.DueDate);
                    command.Parameters.AddWithValue(@"CreationTime", taskDAO.CreationTime);
                    command.Parameters.AddWithValue(@"ColumnOrdinal", taskDAO.ColumnOrdinal);

                    command.Prepare();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    //log error
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }

                return res > 0;
            }
        }
        /// <summary>
        /// this function a task from the Tasks Table form the Data Base
        /// </summary>
        /// <param name="taskDAO"></param>
        /// <returns>return true if was deleted else return false</returns>
        internal bool RemoveTask(TaskDAO taskDAO)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                int res = -1;
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    connection.Open();
                    command.CommandText = $"DELETE FROM {TaskTable} ";

                    command.Parameters.AddWithValue(@"TaskId", taskDAO.ID);

                    command.Prepare();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    //log error
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }

                return res > 0;
            }
        }
        /// <summary>
        /// gets the requsted TaskDao in the Data base by it's Id
        /// </summary>
        /// <param name="TaskId"></param>
        /// <returns>retunn the TaskDAO or null</returns>
        internal TaskDAO GetTaskDAO(int TaskId)
        {
            TaskDAO taskDAO = null;
            using (SQLiteConnection connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(connection);
                int res = -1;
                SQLiteDataReader reader = null;
                try
                {
                    command.CommandText = $"SELECT * FROM {TableName} WHERE {TaskIDFieldName} = @TaskId ";
                    SQLiteParameter param = new SQLiteParameter("TaskId",TaskId);
                    connection.Open();
                    command.Prepare();
                    reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        string assin = null;
                        if (reader[TaskAssigneEmail] != null)
                        {
                            assin = Convert.ToString(reader[TaskAssigneEmail]);
                        }
                        taskDAO = new TaskDAO(TaskId, (string)reader[TaskTitleFieldName], (string)reader[TaskDescriptionFieldName], DateTime.Parse((string)reader[TaskDueDateFieldName]), DateTime.Parse((string)reader[CreationTimeFieldName]), reader.GetInt32(6), assin,true);
                        return taskDAO;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(command.CommandText);
                    Console.WriteLine(e.Message);

                }
                finally
                {
                    if (reader != null) reader.Close();
                    command.Dispose();
                    connection.Close();
                }
                return taskDAO;

            }
        }
        /// <summary>
        /// this delete all the content in the Tasks Table in Data Base
        /// </summary>
        /// <returns>returns true if all content was deleted else return false </returns>
        public bool DeleteALLTasks()
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {

                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    command.CommandText = $"DELETE FROM {TableName} ";
                    connection.Open();
                    command.Prepare();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(command.CommandText);
                    Console.WriteLine(ex.ToString());

                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }

            }
            return res > 0;
        }
        /// <summary>
        /// calls for the function to update the Description of task in Data Base
        /// </summary>
        /// <param name="id"></param>
        /// <param name="newDescription"></param>
        /// <returns>return true if task was updated else returns false </returns>
        internal bool UpdateTaskDescription(int id, string newDescription)
        {
            return ExecuteUpdate(id, "Description", newDescription);
        }
        /// <summary>
        /// calls for the function to move task in Data Base
        /// </summary>
        /// <param name="id"></param>
        /// <param name="newOrdinal"></param>
        /// <returns>return true if task was moved else returns false</returns>
        internal bool MoveTask(int id, int newOrdinal)
        {
            return ExecuteUpdate(id, "ColumnOrdinal", newOrdinal);
        }
        /// <summary>
        /// calls for the function to update the Title of task in Data Base
        /// </summary>
        /// <param name="id"></param>
        /// <param name="newTitle"></param>
        /// <returns>return true if task was updated else returns false</returns>
        internal bool UpdateTaskTitle(int id, string newTitle)
        {
            return ExecuteUpdate(id, "Title", newTitle);
        }
        /// <summary>
        /// calls for the function to update the Due Date of task in Data Base
        /// </summary>
        /// <param name="id"></param>
        /// <param name="newDate"></param>
        /// <returns>return true if task was updated else returns false</returns>
        internal bool UpdateTaskDueDate(int id, DateTime newDate)
        {
            return ExecuteUpdate(id, "DueDate", newDate);
        }
        /// <summary>
        /// calls for the function to Assign the task in Data Base
        /// </summary>
        /// <param name="id"></param>
        /// <param name="newAssignee"></param>
        /// <returns>return true if task was updated else returns false</returns>
        internal bool AssignTask(int id, string newAssignee)
        {
            return ExecuteUpdate(id, "assignee_email", newAssignee);
        }
        /// <summary>
        /// calls for the function to update the Column of task in Data Base
        /// </summary>
        /// <param name="id"></param>
        /// <param name="newColumn"></param>
        /// <returns>return true if task was updated else returns false</returns>
        internal bool UpdateColumn(int id, string newColumn) {

        return ExecuteUpdate(id, $"{newColumn}", newColumn);
        }

        /// <summary>
        /// this function Updates generally for genral use to update in the Task Table in the DataBase
        /// </summary>
        /// <param name="id"></param>
        /// <param name="fieldName"></param>
        /// <param name="newValue"></param>
        /// <returns>return true if task was updated else returns false</returns>
        private bool ExecuteUpdate(int id, string fieldName, object newValue)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                int res = -1;
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    connection.Open();
                    command.CommandText = $"UPDATE {TaskTable} SET {fieldName} = @NewValue WHERE TaskId = @TaskId";

                    command.Parameters.AddWithValue(@"NewValue", newValue);
                    command.Parameters.AddWithValue(@"TaskId", id);

                    command.Prepare();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    //log error
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }

                return res > 0;
            }
        }
    }
}
