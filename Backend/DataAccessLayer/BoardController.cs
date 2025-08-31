using IntroSE.Kanban.Backend.DataAccessLayer.DAOs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using IntroSE.Kanban.Backend.BusinessLayer;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class BoardController
    {

        private readonly string _connectionString;
        private readonly string boardTable = "Boards";
        private readonly string BoardTable;
        private readonly string BoardIdFieldName = "BoardId";
        private readonly string BoardNameFieldName = "BoardName";
        private readonly string BoardOwnerFieldName = "Owner";
        private string firstColLimitcol = "FirstColLimit";
        private string secondColLimitcol = "SecondColLimit";
        private string thirdColLimitcol = "ThirdColLimit";
        private readonly string TaskCounterFieldName = "TaskCounter";




        public BoardController()
        {

            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3";
            this.BoardTable = boardTable;


        }
        /// <summary>
        /// inserts the board to the data base
        /// </summary>
        /// <param name="boardDAO"></param>
        /// <returns>return if the board was inserted or not </returns>
        internal bool AddBoard(BoardDAO boardDAO)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {

                    command.CommandText = $"INSERT INTO {BoardTable}({BoardIdFieldName},{BoardNameFieldName},{BoardOwnerFieldName},{TaskCounterFieldName},{firstColLimitcol},{secondColLimitcol},{thirdColLimitcol})" +
                        $" Values (@BoardId, @BoardName,@Owner,@TaskCounter,@FirstColLimit,@SecondColLimit,@ThirdColLimit)";


                    SQLiteParameter idParam = new SQLiteParameter(@"BoardId", boardDAO.BoardId);
                    SQLiteParameter nameParam = new SQLiteParameter(@"BoardName", boardDAO.BoardName);
                    SQLiteParameter OwnerParam = new SQLiteParameter(@"Owner", boardDAO.Owner);
                    SQLiteParameter TaskCounter = new SQLiteParameter(@"TaskCounter", boardDAO.TaskCounter);
                    SQLiteParameter firstColLimitcolParam = new SQLiteParameter(@"FirstColLimit", boardDAO.FirstColumn);
                    SQLiteParameter secondColLimitcolParam = new SQLiteParameter(@"SecondColLimit", boardDAO.SecondColumn);
                    SQLiteParameter thirdColLimitcolParam = new SQLiteParameter(@"ThirdColLimit", boardDAO.ThirdColumn);





                    command.Parameters.Add(nameParam);
                    command.Parameters.Add(idParam);
                    command.Parameters.Add(OwnerParam);
                    command.Parameters.Add(TaskCounter);
                    command.Parameters.Add(firstColLimitcolParam);
                    command.Parameters.Add(secondColLimitcolParam);
                    command.Parameters.Add(thirdColLimitcolParam);






                    connection.Open();
                    command.Prepare();

                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());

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
        /// this function deletes board from the Data Base
        /// </summary>
        /// <param name="boardDAO"></param>
        /// <returns>return if the boarde was deleted or not </returns>
        internal bool DeleteBoard(BoardDAO boardDAO)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {

                    string delete = $"DELETE FROM {BoardTable} WHERE {BoardIdFieldName} = @BoardID";

                    SQLiteParameter boardIdParam = new SQLiteParameter(@"BoardID", boardDAO.BoardId);

                    command.CommandText = delete;
                    command.Parameters.Add(boardIdParam);

                    connection.Open();
                    command.Prepare();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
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
        /// this function gets the requested boardDAO from the Data Base
        /// </summary>
        /// <param name="boardId"></param>
        /// <returns>return the BoardDAO or null if not found</returns>
        public BoardDAO getBoardDAO(int boardId)
        {
            BoardDAO boardDAO = null;
            using (SQLiteConnection connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                SQLiteDataReader reader = null;
                try
                {
                    connection.Open();
                    command.CommandText = $"SELECT * FROM {BoardTable} WHERE {BoardIdFieldName} = @BoardID ";
                    SQLiteParameter param = new SQLiteParameter("BoardId", boardId);
                    command.Parameters.Add(param);
                    connection.Open();
                    command.Prepare();
                    reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        boardDAO = ConvertReaderToObject(reader);
                        Console.WriteLine((string)reader[BoardNameFieldName] + " this in board controller getBoarDTO AT BOARDID: " + boardId);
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
                return boardDAO;
            }
        }
        /// <summary>
        /// convert the reader data to the Objects
        /// </summary>
        /// <param name="reader"></param>
        /// <returns>return BoardDAO unless errror occured</returns>
        public BoardDAO ConvertReaderToObject(SQLiteDataReader reader)
        {
            return new BoardDAO(reader.GetString(0), reader.GetInt32(1), reader.GetString(2), reader.GetInt32(3), -1, -1, -1, false);

        }


        /// <summary>
        /// this function will transfer the owner from one to another new owner 
        /// </summary>
        /// <param name="boardDAO"></param>
        /// <param name="newOwner"></param>
        /// <returns>retrun if the owner was transfered or not by bool value </returns>
        internal bool TransferOwner(BoardDAO boardDAO, string newOwner)
        {

            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {

                    string update = $"UPDATE {BoardTable} SET {BoardOwnerFieldName} = @Owner WHERE {BoardIdFieldName} = @boardId";

                    SQLiteParameter newOwnerParam = new SQLiteParameter(@"Owner", newOwner);
                    SQLiteParameter boardIdParam = new SQLiteParameter(@"BoardID", boardDAO.BoardId);

                    command.CommandText = update;
                    command.Parameters.Add(newOwnerParam);
                    command.Parameters.Add(boardIdParam);

                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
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
        /// this function will return all the boards in the Boards Table in the Data Base
        /// </summary>
        /// <returns>return a List of BoardDAOs or null </returns>
        internal List<BoardDAO> GetAllBoards()
        {

            List<BoardDAO> results = new List<BoardDAO>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"select * from {BoardTable};";
                SQLiteDataReader dataReader = null;
                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();

                    while (dataReader.Read())
                    {
                        results.Add(ConvertReaderToObject(dataReader));
                    }
                }
                finally
                {
                    if (dataReader != null)
                    {
                        dataReader.Close();
                    }
                    command.Dispose();
                    connection.Close();

                }

            }
            return results;
        }


        /// <summary>
        /// this function generally for any update happens in the Boards Table in data Base
        /// </summary>
        /// <param name="id"></param>
        /// <param name="attributeName"></param>
        /// <param name="attributeValue"></param>
        /// <returns></returns>
        public bool Update(long id, string attributeName, string attributeValue)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"update {BoardTable} set [{attributeName}]=@Val where id={id}"
                };
                try
                {
                    command.Parameters.Add(new SQLiteParameter("@Val", attributeValue));
                    connection.Open();
                    command.ExecuteNonQuery();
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
        /// this function Updates the Column Limit in the Boards in Data Base
        /// </summary>
        /// <param name="boardid"></param>
        /// <param name="fieldname"></param>
        /// <param name="newvalue"></param>
        /// <returns></returns>
        internal bool UpdateColumnLimit(int boardid, string fieldname, int newvalue)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(_connectionString))
            {

                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    connection.Open();
                    command.CommandText = $"UPDATE {this.BoardTable} SET {fieldname} = @Newvalue WHERE {BoardIdFieldName} = @BoardID";

                    command.Parameters.AddWithValue(@"Newvalue", newvalue);
                    command.Parameters.AddWithValue(@"BoardID", boardid);

                    command.Prepare();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.StackTrace);
                    Console.WriteLine(e.Message);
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
        /// this function will delete all data in boardTable 
        /// </summary>
        /// <returns>return an empty string to ensure every thing was deleted from the Table in Data base</returns>
        public string DeleteData()
        {
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {


                    connection.Open();
                    command.CommandText = $"DELETE FROM {boardTable}";
                    command.ExecuteNonQuery();
                    connection.Close();

                    return string.Empty;
                }
                catch (Exception ex)
                {
                    return $"Error: {ex.Message}";
                }

                finally
                {
                    command.Dispose();
                    connection.Close();
                }


            }


        }

    }
}
