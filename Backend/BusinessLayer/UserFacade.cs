using IntroSE.Kanban.Backend.DataAccessLayer;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class UserFacade
    {
        private readonly int passmin = 6;
        private readonly int passmax = 20;
        private readonly Dictionary<string, UserBL> _users;
        private UserController us;
        private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static ILog Log1 => Log;

        public UserFacade() {
            _users = new Dictionary<string, UserBL>();
           us = new UserController();


        }
        
        /// <summary>
        ///  this function register the user and adds his email and password to the data structure 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="Exception"></exception>
        public void Register(string email, string password)
        {
            if (email is null) {
                Log.Error("email is null");
                throw new ArgumentNullException("email is null");
                 }
            if (password is null) {
                Log.Error("Password is null");
                throw new ArgumentNullException("password is null");
            }
            if (!ValidEmail(email))
            {
                Log.Error("email is not vaild");
                throw new ArgumentException("email is not vaild");
            }
            if (!ValidPassword(password))
            {
                Log.Error("password is not vaild");
                throw new ArgumentException("password is not valid");
            }
            if (_users.ContainsKey(email))

            {
                Log.Error("email already exists");
                throw new Exception($"Email {email} already exists");
            }
            ValidPassword(password);
            UserBL u = new UserBL(email, password,true,false);
            _users.Add(email, u);
            Log.Info("User Successfully Registered");
            

        }
        /// <summary>
        /// this function to the user to login 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns> return the user email if he looged in successfully if not aan error is thrown </returns>
        /// <exception cref="Exception"></exception>
        public string Login(string email, string password)
        {
            if (email is null)
            {
                Log.Error("email is null");
                throw new Exception($"email is null");
            }
            if(password is null)
            {
                Log.Error("Password is null");
                throw new Exception("Password is null");
            }
            if (!_users.ContainsKey(email))
            {
                Log.Error("email is not registered yet");
                throw new Exception($"email is not registered yet");
            }
            if (_users[email].getLogged())
            {
                Log.Error("User already logged in");
                throw new Exception($"User already logged in");
            }
            if (!_users[email].getPassword().Equals(password))
            {
                Log.Error("Password is incorrect");
                throw new Exception("password incorrect ");
            }

            _users[email].setLogged(true);
            Log.Info("User Logged in Successfully");
            return email ;

        }
        /// <summary>
        /// this function logout the user an error is thrown if he cant logout successfully
        /// </summary>
        /// <param name="email"></param>
        /// <exception cref="Exception"></exception>
        public void Logout(string email)
        {

            if (email is null)
            {
                throw new Exception("email is null");
            }
            if (!_users.ContainsKey(email))
            {
                throw new Exception("email is not registered");
            }
            if (!_users[email].getLogged())
            {
                throw new Exception("User is already logout");
            }

            _users[email].setLogged(false);
            Log.Info("User Logout Successfully");
         
          
        }
        /// <summary>
        /// this function checks if the password is valid from the requested Requirments
        /// </summary>
        /// <param name="password"></param>
        /// <returns> return if the password is valid or not which value type is bool </returns>
        private bool ValidPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < passmin || password.Length > passmax)
            {
                return false;
            }

            bool hasUpperCase = false;
            bool hasLowerCase = false;
            bool hasDigit = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c))
                {
                    hasUpperCase = true;
                }
                else if (char.IsLower(c))
                {
                    hasLowerCase = true;
                }
                else if (char.IsDigit(c))
                {
                    hasDigit = true;
                }
                if (hasUpperCase && hasLowerCase && hasDigit)
                {
                    return true;
                }
            }
            return hasUpperCase && hasLowerCase && hasDigit;
        
    }
        /// <summary>
        ///  this function checks if the email is valid or not according to the Requriment
        /// </summary>
        /// <param name="email"></param>
        /// <returns> return if the email is valid or not which value type is bool </returns>
        private bool ValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return false;
            }

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            Regex regex = new Regex(pattern);
            return regex.IsMatch(email);
        }
        /// <summary>
        /// this function will extract the Users from the Data Base then the users will be added to the field _users
        /// </summary>
        internal void LoadData()
        {
            List<UserDAO> UsersList = us.GetAllUser();

            foreach (UserDAO user in UsersList)
            {
                _users.Add(user.Email, new UserBL(user.Email, user.Password, user.Logged,false));
            }
            Log.Info("ALL THE USER DATA HAS BEEN LOADED");
        }
        /// <summary>
        /// this function will delte the user table content in the Data base
        /// </summary>
        internal void DeleteData()
        {
          bool deleted = us.DeleteAllUsers();
            if (deleted) Log.Info("DATA OF USER HAS BEEN DELETED");
            else Log.Error("AN ERROR HAS OCCURED WHILE DELETING THE USERS");
        }
        /// <summary>
        /// this function checks if the email it's actually exists and if the user is logged in or not 
        /// </summary>
        /// <param name="email"></param>
        /// <returns> return a bool value if the email exists and user logged in  </returns>
        internal bool UserLoggedIn(string email)
        {
            if (Checkemail(email))
            {
                return _users[email].getLogged();
            }
            return false;
        }
        /// <summary>
        /// this function returns the _user
        /// </summary>
        /// <returns></returns>
        internal Dictionary<string,UserBL> GetUsers()
        {
            return _users;
        }
        /// <summary>
        /// this function checks if the email exists in the user dicitionary 
        /// </summary>
        /// <param name="email"></param>
        /// <returns>return a bool value if email exists or not </returns>
        internal bool Checkemail(string email)
        {
            if (!_users.ContainsKey(email)) { return false; }
            else { return true; }
        }
    }
}

   