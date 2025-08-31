using IntroSE.Kanban.Backend.BusinessLayer;
using Kanban.ServiceLayer;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class BoardService
    {
      KanbanFacade kanbanFacade;

        public BoardService(KanbanFacade kanbanFacade) {
            this.kanbanFacade = kanbanFacade;

        }

        /// <summary>
        ///  creates board 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="name"></param>
        /// <returns>return an empty response or error</returns>
        public string CreateBoard(string email, string name)
        {
            Response res;
            try
            {
                kanbanFacade.CreateBoard(email, name);
                 res = new Response();
             
            }

            catch (Exception e)
            {
                res = new Response(e.Message);
         
            }
            return JsonSerializer.Serialize(res);
        }


        /// <summary>
        ///  this function deletes board
        /// </summary>
        /// <param name="email"></param>
        /// <param name="name"></param>
        /// <returns>return an empty response or error</returns>
        public string DeleteBoard(string email, string name)
        {
            try
            {
               kanbanFacade.DeleteBoard(email, name);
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
       ///  this function calls for the inprogressTasks in kanbanFacade
       /// </summary>
       /// <param name="email"></param>
       /// <returns>return a json that contains list of the task that belong to the inprogress column </returns>
        public string InProgressTasks(string email)
        {
            try
            {
                List<TaskBL> inprogress = kanbanFacade.InProgressTasks(email);
                Response response = new Response(null, inprogress);
                return JsonSerializer.Serialize(response);
            }

            catch (Exception e)
            {
                Response s = new Response(e.Message);
                return JsonSerializer.Serialize(s);
              


            }
        }
        /// <summary>
        /// this function changes the task's assigne to the given email assigne 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskID"></param>
        /// <param name="emailAssignee"></param>
        /// <returns> return an empty response unless an error occurred </returns>
        /// <exception cref="NotImplementedException"></exception>
        public string AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
        {
            Response res;
            try
            {
                kanbanFacade.AssignTask(email,boardName,columnOrdinal,taskID,emailAssignee);
                res = new Response();

            }

            catch (Exception e)
            {
                res = new Response(e.Message);

            }
            return JsonSerializer.Serialize(res);
        }
        /// <summary>
        ///  return the board name by it's Id 
        /// </summary>
        /// <param name="boardId"></param>
        /// <returns> return  a response with the board name in it unless an error occurred</returns>
        public string GetBoardName(int boardId)
        {
            Response res;
            try
            {
                string result = kanbanFacade.GetBoardName(boardId);
                res = new Response(null ,result);

            }

            catch (Exception e)
            {
                res = new Response(e.Message);

            }
            return JsonSerializer.Serialize(res);
        }

        /// <summary>
        /// This function return the boards that the user created and joined to 
        /// </summary>
        /// <param name="email"></param>
        /// <returns>it return a list of the id's of the boards in a Response unless an error occurred </returns>
        /// <exception cref="NotImplementedException"></exception>
        public string GetUserBoards(string email)
        {
            Response res;
            try
            {
               List<int> list =  kanbanFacade.GetUserBoards(email);
                res = new Response(null, list);

            }

            catch (Exception e)
            {
                res = new Response(e.Message);

            }
            return JsonSerializer.Serialize(res);
        }
        /// <summary>
        /// This function will let the user join to another board 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardID"></param>
        /// <returns>return an empty response unless an error occurred</returns>
        /// <exception cref="NotImplementedException"></exception>
        public string JoinBoard(string email, int boardID)
        {
            Response res;
            try
            {
          
               kanbanFacade.JoinBoard(email,boardID);
                res = new Response();

            }

            catch (Exception e)
            {
                Console.WriteLine (e.Message.ToString());
                res = new Response(e.Message);

            }
            return JsonSerializer.Serialize(res);
        }
        /// <summary>
        ///  this function allows user to leave a certian board
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardID"></param>
        /// <returns>return an empty response unless an error occurred</returns>
        /// <exception cref="NotImplementedException"></exception>
        public string LeaveBoard(string email, int boardID)
        {
            Response res;
            try
            {
               kanbanFacade.LeaveBoard(email,boardID);
                res = new Response();

            }

            catch (Exception e)
            {
                res = new Response(e.Message);

            }
            return JsonSerializer.Serialize(res);
        }
        /// <summary>
        ///  this function will Transfer ownership from one owner to another one by the board name 
        /// </summary>
        /// <param name="currentOwnerEmail"></param>
        /// <param name="newOwnerEmail"></param>
        /// <param name="boardName"></param>
        /// <returns>return an empty response unless an error occurred</returns>
        /// <exception cref="NotImplementedException"></exception>
        public string TransferOwnership(string currentOwnerEmail, string newOwnerEmail, string boardName)
        {
            Response res;
            try
            {
                kanbanFacade.TransferOwnership(currentOwnerEmail,newOwnerEmail,boardName);
                res = new Response();

            }

            catch (Exception e)
            {
                res = new Response(e.Message);

            }
            return JsonSerializer.Serialize(res);
        }
        /// <summary>
        ///  this function return the board owner
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <returns> return the board's owner win a Response unless an error occurred </returns>
        public string GetBoardOwner(string email, string boardName)
        {
            Response res;
            try
            {
                string owner = kanbanFacade.GetBoardOwner(email, boardName);
               res = new Response(null,owner);
            }
            catch (Exception e)
            {
                res = new Response(e.Message);
            }
            return JsonSerializer.Serialize(res);
        }

        public string GetCurrentBoardID()
        {
            Response res;
            try
            {
                int ID = kanbanFacade.GetCurrentBoardID();
                res = new Response(null, ID);
            }
            catch (Exception e)
            {
                res = new Response(e.Message);
            }
            return JsonSerializer.Serialize(res);
        }
    }
}
