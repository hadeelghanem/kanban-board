using Microsoft.Data.Sqlite;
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
    public class UserController
    {
        private readonly string _connectionString;
        private readonly string tablename;
        private const string TableName = "Users";
        public const string UserEmailColumnName = "Email";
        public const string UserPasswordColumnName = "Password";
        public const string UserLoggedColumnName = "Logged";


        public UserController()
        {
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            Console.WriteLine(path);
            this._connectionString = $"Data Source= {path} ; Version=3";
            this.tablename = TableName;

        }
        /// <summary>
        /// this function inserts a new user to the Users Table in the Data Base
        /// </summary>
        /// <param name="userDAO"></param>
        /// <returns>return true if the user was added else returns false</returns>
        public bool Insert(UserDAO userDAO)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {

                SQLiteCommand command = new SQLiteCommand(null, connection);// connect the command to the DB

                try
                {

                    command.CommandText = $"INSERT INTO {tablename}({UserEmailColumnName},{UserPasswordColumnName},{UserLoggedColumnName}) VALUES (@Email,@Password,@Logged)";
                    SQLiteParameter emailPram = new SQLiteParameter(@"Email", userDAO.Email);
                    SQLiteParameter passParam = new SQLiteParameter(@"Password", userDAO.Password);
                    SQLiteParameter logParam = new SQLiteParameter("@Logged", userDAO.Logged ? 0 : 1);

                    command.Parameters.Add(emailPram);
                    command.Parameters.Add(passParam); ;
                    command.Parameters.Add(logParam);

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
            //using (var connection = new SQLiteConnection(_connectionString))
            //{
            //    try
            //    {
            //        connection.Open();

            //        // Check if the Users table exists
            //        string checkTableQuery = "SELECT name FROM sqlite_master WHERE type='table' AND name='Users';";
            //        var checkTableCommand = new SQLiteCommand(checkTableQuery, connection);
            //        var result = checkTableCommand.ExecuteScalar();
            //        if (result == null)
            //        {
            //            Console.WriteLine("Table 'Users' does not exist.");
            //            return false;
            //        }

            //        // Insert into Users table
            //        string query = "INSERT INTO Users(Email, Password, Logged) VALUES (@Email, @Password, @Logged)";
            //        var command = new SQLiteCommand(query, connection);
            //        command.Parameters.AddWithValue("@Email", userDAO.Email);
            //        command.Parameters.AddWithValue("@Password", userDAO.Password);
            //        command.Parameters.AddWithValue("@Logged", userDAO.Logged ? 1 : 0);

            //        command.ExecuteNonQuery();
            //        return true;
            //    }
            //    catch (SQLiteException ex)
            //    {
            //        Console.WriteLine("SQL Error: " + ex.Message);
            //        return false;
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine("General Error: " + ex.Message);
            //        return false;
            //    }
            //}
        }
        /// <summary>
        /// gets all of the user in the Users Table in the Data Base
        /// </summary>
        /// <returns>returns a list of userDAOs or null</returns>
        public List<UserDAO> GetAllUser()
        {

            List<UserDAO> userList = new List<UserDAO>();
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                connection.Open();

                SQLiteCommand command = new SQLiteCommand(connection);
                command.CommandText = $"select * from {TableName}";
                SQLiteDataReader dataReader = null;
                try
                {
                    dataReader = command.ExecuteReader();

                    while (dataReader.Read())
                    {

                        bool LoggedIn = (dataReader.GetInt32(2) == 1);
                        bool newuser = true;
                        UserDAO user = new UserDAO(dataReader.GetString(0), dataReader.GetString(1), LoggedIn, newuser);
                        userList.Add(user);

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
            return userList;

        }
        /// <summary>
        /// deletes a user in the Users Table in Data Base
        /// </summary>
        /// <param name="userDAO"></param>
        /// <returns>return true if the user was Deleted else returns false</returns>
        public bool DeleteUser(UserDAO userDAO)
        {

            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    command.CommandText = $"DELETE FROM {TableName} WHERE {UserEmailColumnName} = @Email";
                    SQLiteParameter emailParam = new SQLiteParameter("@Email", userDAO.Email);

                    command.Parameters.Add(emailParam);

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
        /// selects a specific user from the Users Table in the Data Base
        /// </summary>
        /// <param name="userDAO"></param>
        /// <returns>return true if the user was selected else returns false</returns>
        public bool SelectUser(UserDAO userDAO)
        {

            using (var connection = new SQLiteConnection(this._connectionString))
            {
                int res = -1;
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    command.CommandText = $"SELECT * FROM {TableName}  WHERE Email=@Email ";
                    SQLiteParameter emailParam = new SQLiteParameter("Email", userDAO.Email);
                    command.Parameters.Add(emailParam);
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
        /// Updates the status of the field logged in the Data Base
        /// </summary>
        /// <param name="email"></param>
        /// <param name="value"></param>
        public void UpdateLogged(string email, bool value)
        {
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    command.CommandText = $"UPDATE {TableName} SET {UserLoggedColumnName}=@Logged WHERE Email=@Email ";
                    SQLiteParameter emailParam = new SQLiteParameter("Email", email);
                    command.Parameters.Add(emailParam);
                    connection.Open();
                    command.Prepare();
                    command.ExecuteNonQuery();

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
        }
        /// <summary>
        /// checks if the user is logged or not the data base
        /// </summary>
        /// <param name="email"></param>
        /// <returns>return true if user is logged else return false </returns>
        public bool CheckLogged(string email) {
            bool logged =true ;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    command.CommandText = $"SELECT {UserLoggedColumnName} FROM {TableName}  WHERE Email=@Email ";
                    SQLiteParameter emailParam = new SQLiteParameter("Email", email);
                    command.Parameters.Add(emailParam);
                    connection.Open();
                    command.Prepare();
               
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            logged = Convert.ToBoolean(reader["Logged"]);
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
            return logged;

        }
        /// <summary>
        /// this function deletes all the content in the User Table in the Data base
        /// </summary>
        /// <returns>return true if all the content was deleted else returns false</returns>
        public bool DeleteAllUsers()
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


    }

}
