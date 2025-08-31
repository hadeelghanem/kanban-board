using DotLiquid.Tags;
using IntroSE.Kanban.Backend.DataAccessLayer.DAOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.IO;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class BoardMembersController
    {
        private string _connectionString;
        private string membertable = "BoardMembers";
        private string MemberFieldName = "Member";
        private string BoardIDFieldName = "BoardID";
        public string MemberTable;

        public BoardMembersController()
        {
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3";
            this.MemberTable = membertable;
        }
        /// <summary>
        /// this deletes a member in the BoardsMember Table in Data base
        /// </summary>
        /// <param name="boardMembersDAO"></param>
        /// <exception cref="NotImplementedException"></exception>
        internal bool DeleteMember(BoardMembersDAO boardMembersDAO)
        {
            int res = -1;
            using (SQLiteConnection connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    command.CommandText = $"DELETE FROM {MemberTable} WHERE {MemberFieldName} = @Member";
                    SQLiteParameter Member = new SQLiteParameter("@Member", boardMembersDAO.Member);

                    command.Parameters.Add(Member);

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
        /// This will insert a member in the Board members Table in Data base
        /// </summary>
        /// <param name="boardMembersDAO"></param>
        internal bool InsertMember(BoardMembersDAO boardMembersDAO)
        {
            int res = -1;
            using (SQLiteConnection connection = new SQLiteConnection(this._connectionString))
            {

                SQLiteCommand command = new SQLiteCommand(null, connection);// connect the command to the DB

                try
                {

                    command.CommandText = $"INSERT INTO {MemberTable}({BoardIDFieldName}, {MemberFieldName}) VALUES (@BoardID,@Member)";
                    SQLiteParameter BoardID = new SQLiteParameter(@"BoardID", boardMembersDAO.BoardId);
                    SQLiteParameter Member = new SQLiteParameter(@"Member", boardMembersDAO.Member);

                    command.Parameters.Add(BoardID);
                    command.Parameters.Add(Member); ;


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
        /// this function delete content in the Member Table in Data Base
        /// </summary>
        /// <returns>return true if everything was deleted false if not </returns>
        public bool DeleteAllMembers()
        {
            int res = -1;
            using (SQLiteConnection connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    command.CommandText = $"DELETE FROM {MemberTable}";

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
        /// gets the members by the Board Id requested 
        /// </summary>
        /// <param name="boardId"></param>
        /// <returns>return a list of the members that belong to the same board id </returns>
        internal List<string> GetMembersByBoardId(int boardId)
        {
            List<string> members = new List<string>();

            using (SQLiteConnection connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    command.CommandText = $"SELECT {MemberFieldName} FROM {MemberTable} WHERE {BoardIDFieldName} = @BoardID";
                    SQLiteParameter BoardID = new SQLiteParameter("@BoardID", boardId);
                    command.Parameters.Add(BoardID);

                    connection.Open();
                    command.Prepare();

                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string member = reader.GetString(0);
                            members.Add(member);
                        }
                    }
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
            }

            return members;
        }
    }
}
