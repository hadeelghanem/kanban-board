using IntroSE.Kanban.Backend.DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class UserBL 
    {
        private string password {  get; set; }
        private string email {get;set;}
        private bool Logged { get; set; }
        private UserDAO userDAO;
        public string Email

        {
            get => email;
            set
            {
                if (value == null)
                    throw new ArgumentNullException("value");
                email = value;
            }
        }
        public UserBL(string email, string password,bool logged, bool newuser)
        {

            this.Email = email;
            this.password = password;
            this.Logged = logged;
            userDAO = new UserDAO(email, password, logged, newuser);
         

        }/// <summary>
         ///  get the password of the user
         /// </summary>
         /// <returns> the password of the user which value type is string </returns>
        public string getPassword()
        {
            return password;
        }
        /// <summary>
        ///  get the email of the user 
        /// </summary>
        /// <returns> return the email of the user which value type is string  </returns>
        public string getEmail()
        {
            return email;
        }
        /// <summary>
        /// gets the Status of the user if he is logged or not
        /// </summary>
        /// <returns>return the status of the user wither he is logged or not which value type is bool </returns>
        public bool getLogged()
        {
            return Logged;
        }
        /// <summary>
        /// this function changes the status of the user if is logged or not 
        /// </summary>
        /// <param name="v"></param>
        public void setLogged(bool v)
        {
            if (v == true)

                userDAO.Login();
            else
                userDAO.Logout();
            this.Logged = v;
        }
    }
}
