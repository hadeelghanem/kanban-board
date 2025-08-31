using IntroSE.Kanban.Backend.BusinessLayer;
using Kanban.ServiceLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class TaskService
    {
        KanbanFacade kanbanFacade;

        public TaskService(KanbanFacade kanbanFacade) {
            this.kanbanFacade = kanbanFacade;
        }
        /// <summary>
        /// this function calls for the AddTask in KanbanFacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="title"></param>
        /// <param name="description"></param>
        /// <param name="dueDate"></param>
        /// <returns>return an empty response or error</returns>
        public string AddTask(string email, string boardName, string title, string description, DateTime dueDate)
        {
            try
            {
                kanbanFacade.AddTask(email, boardName, title, description, dueDate);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }

            catch (Exception e)

            {
                Response s = new Response(e.Message);
                return JsonSerializer.Serialize(s);

            }





        }


        /// <summary>
        ///  this function calls for the UpdateTaskDueDate in kanbanfacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="dueDate"></param>
        /// <returns> return an empty response or error </returns>
        public string UpdateTaskDueDate(string email, string boardName, int columnOrdinal, int taskId, DateTime dueDate)
        {
            Response res;
            try
            {
                kanbanFacade.UpdateTaskDueDate( email,  boardName, columnOrdinal,  taskId, dueDate);
                 res = new Response();
                
            }

            catch (Exception e)
            {
                res = new Response(e.Message);
    
            }
            return JsonSerializer.Serialize(res);
        }


        /// <summary>
        ///  this function calls for the UpdateTaskTitle in kanbanFacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="title"></param>
        /// <returns>return an empty response or error</returns>
        public string UpdateTaskTitle(string email, string boardName, int columnOrdinal, int taskId, string title)
        { 
            Response res;
            try
            {
                
              
                kanbanFacade.UpdateTaskTitle(email, boardName, columnOrdinal, taskId, title);
                 res = new Response();
                
            }

            catch (Exception e)
            {
                
                 res = new Response(e.Message);
                
             
            }
            return JsonSerializer.Serialize(res);
        }


        /// <summary>
        /// this Function calls for the UpdateTaskDescription in kanbanfacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="description"></param>
        /// <returns>return an empty response or error</returns>
        public string UpdateTaskDescription(string email, string boardName, int columnOrdinal, int taskId, string description)
        {
            try
            {
             kanbanFacade.UpdateTaskDescription(email, boardName, columnOrdinal, taskId, description);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }

            catch (Exception e)
            {
                Response s = new Response(e.Message);
                return JsonSerializer.Serialize(s);
              


            }
        }


        /// <summary>
        /// this function calls for the AdvanceTask in kanbanFacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <returns>return an empty response or error</returns>
        public string AdvanceTask(string email, string boardName, int columnOrdinal, int taskId)
        {
            try
            {
              kanbanFacade.AdvanceTask(email, boardName, columnOrdinal, taskId);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }

            catch (Exception e)
            {
                Response s = new Response(e.Message);
                return JsonSerializer.Serialize(s);
               


            }
        }
        /// <summary>
        ///  this function changes the task's assigne to the given email assigne 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="emailAssignee"></param>
        /// <returns> return an empty Response unless an error occurred </returns>
        public string AssignTask(string email, string boardName, int columnOrdinal, int taskId, string emailAssignee)
        {
            Response res;
            try
            {
                kanbanFacade.AssignTask(email, boardName, columnOrdinal, taskId, emailAssignee);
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
