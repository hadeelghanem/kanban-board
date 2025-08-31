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
    internal class BoardTasksController
    {
        private string _connectionString;
        private string tableName = "BoardTasks";
        public string TableName;
        private string BoardIDFieldName = "BoardId";
        private string TaskIDFieldName = "TaskId";
        private TaskController tc = new TaskController();
        public BoardTasksController()
        {

            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3";
            this.TableName = tableName;
        }
        /// <summary>
        /// insert Task id to the BoardTask table in Data Base
        /// </summary>
        /// <param name="boardTasksDAO"></param>
        /// <returns>retruns true if the task was added else returns false </returns>
        internal bool InsertTask(BoardTasksDAO boardTasksDAO)
        {
            int res = -1;
            using (SQLiteConnection connection = new SQLiteConnection(this._connectionString))
            {

                SQLiteCommand command = new SQLiteCommand(null, connection);// connect the command to the DB

                try
                {

                    command.CommandText = $"INSERT INTO {TableName}({BoardIDFieldName}, {TaskIDFieldName}) VALUES (@BoardId,@TaskId)";
                    SQLiteParameter Boardid = new SQLiteParameter(@"BoardId", boardTasksDAO.Boardid);
                    SQLiteParameter Taskid = new SQLiteParameter(@"TaskId", boardTasksDAO.Taskid);

      
                    command.Parameters.Add(Boardid);
                    command.Parameters.Add(Taskid); 
                
                    connection.Open();
                    command.Prepare();

                    res = command.ExecuteNonQuery();

                }
                catch (Exception e)
                {
                    Console.WriteLine(command.CommandText);
                    Console.WriteLine(e.ToString());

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
        /// gets all the Task by the board id requested
        /// </summary>
        /// <param name="BoardId"></param>
        /// <returns>return a list of TaskDAO that belong to the requested board id </returns>
        public List<TaskDAO> GetAllTasksBoard(int BoardId)
        {
            List<TaskDAO> tasks = new List<TaskDAO>();
            using (SQLiteConnection connection = new SQLiteConnection(_connectionString))
            {
                SQLiteDataReader dataReade = null;
                SQLiteCommand command = new SQLiteCommand(connection);
          
                try
                {
                    command.CommandText = $"SELECT {TaskIDFieldName} FROM {this.TableName} WHERE {BoardIDFieldName} = @Boardid; ";
                    SQLiteParameter param = new SQLiteParameter("Boardid", BoardId);
                    command.Parameters.Add(param);
                    connection.Open();
                    command.Prepare();
                    dataReade = command.ExecuteReader();
                    while (dataReade.Read())
                    {
                       
                        TaskDAO toAdd = tc.GetTaskDAO(dataReade.GetInt32(0));
 
                        tasks.Add(toAdd);
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(command.CommandText);
                    Console.WriteLine(e.Message);

                }
                finally
                {
                    if (dataReade != null) dataReade.Close();
                    command.Dispose();
                    connection.Close();
                }

                return tasks;
            }
        }
    
        /// <summary>
        /// this function will remove the task in the data base
        /// </summary>
        /// <param name="boardTasksDAO"></param>
        /// <returns>return true if the task was deleted else returns false </returns>
        internal bool RemoveTask(BoardTasksDAO boardTasksDAO)
        {
            int res = -1;
            using (SQLiteConnection connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    command.CommandText = $"DELETE FROM {TableName} WHERE {TaskIDFieldName} = @TaskId";
                    SQLiteParameter TaskID = new SQLiteParameter("@TaskId", boardTasksDAO.Taskid);

                    command.Parameters.Add(TaskID);

                    connection.Open();
                    command.Prepare();

                    res = command.ExecuteNonQuery();
                }
                catch (Exception e)
                {
                    Console.WriteLine(command.CommandText);
                    Console.WriteLine(e.ToString());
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
        /// this function will delete the content of the BoardTasks Table in the Data Base
        /// </summary>
        /// <returns>return true if all the content was deleted else return false </returns>
        public bool DeleteALLTasks()
        {
            int res = -1;
            using (SQLiteConnection connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    command.CommandText = $"DELETE FROM {tableName}";

                    connection.Open();
                    command.Prepare();

                    res = command.ExecuteNonQuery();
                }
                catch (Exception e)
                {
                    Console.WriteLine(command.CommandText);
                    Console.WriteLine(e.ToString());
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
        /// convert readers data to object
        /// </summary>
        /// <param name="reader"></param>
        /// <returns> return BaordDAO </returns>
        public BoardDAO ConvertReaderToObject(SQLiteDataReader reader)
        {
            return new BoardDAO(reader.GetString(0), reader.GetInt32(1), reader.GetString(2),reader.GetInt32(3), -1, -1, -1, false);

        }
    }
}
