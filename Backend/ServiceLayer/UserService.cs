using IntroSE.Kanban.Backend.BusinessLayer;
using Kanban.ServiceLayer;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class UserService
    {
        private KanbanFacade kanbanFacade;
        private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


        public UserService(KanbanFacade kanbanF)
        {
           kanbanFacade = kanbanF;
        }

        /// <summary>
        /// this Function calls for the Register in kanbanFacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns>return an empty response or error</returns>
        public string Register(string email, string password)
        {
            Response res;
            try
            {
                Console.WriteLine(email, password);
                kanbanFacade.Register(email, password);
                res = new Response(null,null);
      
            }
            catch (Exception e)
            {
                Log.Info("catch the exception");
                res = new Response(e.Message);
                return JsonSerializer.Serialize(res);


            }
         
               return JsonSerializer.Serialize(res);

        }



        /// <summary>
        /// this function calls for the login in kanbanFacade 
        /// </summary>
        /// <param name="email">email of the user</param>
        /// <param name="password">password of the user</param>
        /// <returns>return the email of the user if the login is done successfully else an error is returned</returns>
        public string Login(string email, string password)
        {
            Response res;
            try
            {
                string result = (string)kanbanFacade.Login(email, password);
                res = new Response(null,result);
                 

            }

            catch (Exception e)
            {
                res = new Response(e.Message);
              

            }
            return JsonSerializer.Serialize(res);
        }


        /// <summary>
        /// this function calls the logout in kanbanFacade
        /// </summary>
        /// <param name="email"></param>
        /// <returns>return an empty response or error</returns>
        public string Logout(string email)
        {
            Response res;
            try
            {
                kanbanFacade.Logout(email);
                res = new Response();

            }

            catch (Exception e)
            {
                res = new Response(e.Message);

            }
            return JsonSerializer.Serialize(res);
        }
     
    }

}
