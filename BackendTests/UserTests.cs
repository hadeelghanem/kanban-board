using DotLiquid.Tags;
using IntroSE.Kanban.Backend.BusinessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.ServiceLayer;
using Kanban.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BackendTests
{
    internal class UserTests
    {
       
        private UserService us;
        private KanbanFacade kanbanFacade;
        private UserController usController {  get; set; }


        public UserTests(UserService us,KanbanFacade kanbanFacade)
        {
            this.kanbanFacade = kanbanFacade;
            this.us = new UserService(kanbanFacade);
            this.usController = new UserController();

        }

        public void RunTest()
        {
            RegisterTest();
            //register2Test();
            //loginIncorrect();
            //RegisterIncorrect();
            //LoginTest();
            //LogoutTest();
            TableExsits();

        }



        public void RegisterTest()
        {
            Console.WriteLine("sad");
            String res = us.Register("saris@Gmail.com", "Ua12345678");
            Response returned = JsonSerializer.Deserialize<Response>(res);
            if ((bool)returned.isError())
            {
                failedTest("false", returned.ErrorMessage.ToString(), "register");
            }
            else
            {
                doneTest("register successfully");
                us.Logout("saris@Gmail.com");

            }
        }
        public void RegisterIncorrect()
        {
            String res2 = us.Register("SarisMohamadgmail.com", "Mohamadsaris25");
            Response returned2 = JsonSerializer.Deserialize<Response>(res2);
            if ((bool)returned2.isError())
            {
                failedTest("Incorrect email", returned2.ErrorMessage.ToString(), "register");
            }
            // A password without an Uppercase 
            String res3 = us.Register("Saris255@gmail.com", "aa232325");
            Response returned3 = JsonSerializer.Deserialize<Response>(res3);
            if ((bool)returned3.isError())
            {
                failedTest("A password without an Uppercase ", returned3.ErrorMessage.ToString(), "registers");

            }
            // A password without a Lowercase 
            String res4 = us.Register("Saris255@gmail.com", "AA234343");
            Response returned4 = JsonSerializer.Deserialize<Response>(res4);
            if ((bool)returned4.isError())
            {
                failedTest("A password without a Lowercase ", returned4.ErrorMessage.ToString(), "registers");
            }

            // Password more than 20 
            String res8 = us.Register("Saris255@gmail.com", "bahaaellAboAlfarog200212222");
            Response returned8 = JsonSerializer.Deserialize<Response>(res8);
            if ((bool)returned8.isError())
            {
                failedTest("Password more than 20", returned8.ErrorMessage.ToString(), "register");
            }
            // Email is null 
            String res5 = us.Register(null, "");
            Response returned5 = JsonSerializer.Deserialize<Response>(res5);
            if ((bool)returned5.isError())
            {
                failedTest("Email is null ", returned5.ErrorMessage.ToString(), "register");
            }
            // Password is smaller than 6 
            String res6 = us.Register("Saris255@gmail.com", "MO25");
            Response returned6 = JsonSerializer.Deserialize<Response>(res6);
            if ((bool)returned6.isError())
            {
                failedTest("Password is smaller than 6 ", returned6.ErrorMessage.ToString(), "Register");
            }
            // Password without a number 
            String res7 = us.Register("ahmad5@gmail.com", "ASDaJAa");
            Response returned7 = JsonSerializer.Deserialize<Response>(res7);
            if ((bool)returned7.isError())
            {
                failedTest("Password without a number", returned7.ErrorMessage.ToString(), "Register");
            }





        }

        private void register2Test()
        {

            String res = us.Register("saris@gmail.com", "Ua12345678");
            Response returned = JsonSerializer.Deserialize<Response>(res);
            if ((bool)!returned.isError())
            {
                doneTest("register with the same Email");
            }
            else
            {
                failedTest("false - this email already exist!", returned.ErrorMessage.ToString(), "register with the same email");
            }
        }
        private void LoginTest()
        {
            string res = us.Login("saris@gmail.com", "Ua12345678");
            Response returned = JsonSerializer.Deserialize<Response>(res);
            if (!(bool)returned.isError())
            {
                doneTest("login succesfully");
            }
            else
            {
                failedTest("Failed to login", returned.ErrorMessage.ToString(), "login");
            }
        }
        public void loginIncorrect()
        {
            //Password is not correct 
            string log9 = us.Login("saris@gmail.com", "25Madss");
            Response res10 = JsonSerializer.Deserialize<Response>(log9);
            if ((bool)res10.isError())
            {
                failedTest("saris@gmail.com", res10.ErrorMessage.ToString(), "login");
            }
            //email not register
            string log10 = us.Login("saris25@gmail.com", "1235cAVAFA");
            Response res11 = JsonSerializer.Deserialize<Response>(log10);
            if ((bool)res11.isError())
            {
                failedTest("saris25@gmail.com", res11.ErrorMessage.ToString(), "login");
            }
        }

        private void LogoutTest()
        {
            string res = us.Logout("saris@gmail.com");
            Response returned = JsonSerializer.Deserialize<Response>(res);
            if (!(bool)returned.isError())
            {
                doneTest("logout successfully");
            }
            else
            {
                failedTest("false", returned.ErrorMessage.ToString(), "logout");
            }
        }
        //////////////////////////////////////////////////////////////////////////// UserController Tests

        public void TableExsits()
        {
            using (var connection = new SQLiteConnection("Data Source=C:\\Users\\mohamad\\source\\repos\\kanban-2024-2024-32\\Backend\\kanban.db;Version=3;"))
            {
                connection.Open();
                string query = "SELECT name FROM sqlite_master WHERE type='table' AND name='Users';";
                var command = new SQLiteCommand(query, connection);
                var result = command.ExecuteScalar();
                if (result != null)
                {
                    Console.WriteLine("Table 'Users' exists.");
                }
                else
                {
                    Console.WriteLine("Table 'Users' does not exist.");

                }
            }
        }
        public bool ChechUser()
        {
            UserDAO userDAO = new UserDAO("saris@Gmail.com", "Ua12345678", true, false);
            bool check = usController.SelectUser(userDAO);
            if (check) doneTest("THE USER HAS BEEN ADDED");
            else failedTest("The user should been added", "didnt add the user ", "INSER USER FROM DB");
            check = usController.DeleteUser(userDAO);
            if (check)
            {
                doneTest("User has been deleted successfully");
            }
            else
            {
                failedTest("the user should been deleted ", "the user still exists", "DELETE USER FROM DB");
            }

            return check;

        }
        public void CheckStatus()
        {
            UserDAO usa = new UserDAO("MOhamad25@gmail.com", "Mohamad2413", true, false);
            usa.Logout();
            bool check = usController.CheckLogged("MOhamad25@gmail.com");
            if (!check)
            {
                doneTest("THE LOGOUT WAS SUCCESSFULLY DONE");
            }
            else
            {
                failedTest("TO USER TO LOGOUT", "USER DIDNT LOGOUT", "LOGOUT USERDAO");

            }
            usa.Login();
            check  = usController.CheckLogged("MOhamad25@gmail.com");
            if (check)
            {
                doneTest("THE LOGIN SUCCESSFULLY DONE");
            }
            else {
                failedTest("USER TO LOGIN", "USER DIDN'T LOGIN", "LOGIN USERDAO");
            }



        }

        private void doneTest(string method)
        {
            Console.WriteLine("TEST PASSED - " + method);
        }

        private void failedTest(string expected, string actual, string method)
        {
            Console.WriteLine("TEST FAILLED -" + method + "- EXPEXCTED :" + expected + " -ACTUAL : " + actual);
        }
    }

}
