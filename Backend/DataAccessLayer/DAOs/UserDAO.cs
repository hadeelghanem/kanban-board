using IntroSE.Kanban.Backend.DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    public class UserDAO
    {

        private UserController UserController;
        private Boolean isPersisted;
        private string email;
        public string Email
        {
            get { return email; }
            set
            {

                email = value;
            }
        }
        private string password;
        public string Password
        {
            get { return password; }
            set
            {

                password = value;

            }
        }

        private bool logged;
        public bool Logged
        {
            get { return logged; }
            set
            {
                if (isPersisted)
                {
                    Logged = value;
                    UserController.UpdateLogged(email, value);
                }
            }
        }
        public UserDAO(string email, string password, bool logged, bool ispersist)
        {
            UserController = new UserController();
            this.email = email;
            this.password = password;
            this.Logged = Logged;
            isPersisted = ispersist;
            if (isPersisted==false) { Persist(); }


        }

        /// <summary>
        /// this function will add user to the Users Table in Data Base
        /// </summary>
        public void Persist()
        {
            UserController.Insert(this);
            isPersisted = true;

        }
        /// <summary>
        /// this function will delete a user from Users Table in data base 
        /// </summary>
        public void DeleteUser()
        {
            UserController.DeleteUser(this);
            isPersisted = false;
        }
        /// <summary>
        /// this sets the logged status to true
        /// </summary>
        public void Login()
        {
            logged = true;
        }
        /// <summary>
        /// this will set's the logged status to false
        /// </summary>
        public void Logout()
        {
            logged = false;
        }

    }
}