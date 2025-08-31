using IntroSE.Kanban.Backend.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    public class KanbanFacade
    {
        internal UserFacade _userFacade;
        internal BoardFacade _boardFacade;
        public KanbanFacade()
        {
            this._userFacade = new UserFacade();
            this._boardFacade = new BoardFacade();

        }

        /// <summary>
        ///  this function calls for register in userFacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public void Register(string email, string password)
        {
            this._userFacade.Register(email, password);
        }

        /// <summary>
        /// this function calss for the userfacade's login
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns> then return the email of the user that logged in or error </returns>
        public string Login(string email, string password)
        {
            return this._userFacade.Login(email, password);
        }


        /// <summary>
        /// this function calls for the userfacade's logut
        /// </summary>
        /// <param name="email"></param>
        /// <returns> retunr an empty response or error</returns>
        public void Logout(string email) { this._userFacade.Logout(email); }

        /// <summary>
        /// this function calls for the boardFacade's LimitColumn
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="limit"></param>
        /// <returns>return an empty response or error </returns>
        public void LimitColumn(string email, string boardName, int columnOrdinal, int limit) { this._boardFacade.LimitColumn(email, boardName, columnOrdinal, limit); }

        /// <summary>
        /// this function calls for the boardFacade's GetColumnLimit
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <returns>this function return the column limit or error </returns>
        public int GetColumnLimit(string email, string boardName, int columnOrdinal) { return this._boardFacade.GetColumnLimit(email, boardName, columnOrdinal); }


        /// <summary>
        /// this function calls for the boardFacade's GetColummnName 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <returns>this function return the name of the requested column </returns>
        public string GetColumnName(string email, string boardName, int columnOrdinal) { return this._boardFacade.GetColumnName(email, boardName, columnOrdinal); }

        /// <summary>
        /// this function adds a user to the datastructure in the board 
        /// </summary>
        /// <param name="email"></param>
        public void AddUser(string email)
        {
            this._boardFacade.AddUser(email);
        }

        /// <summary>
        /// this function calls for the boardFacade AddTask
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="title"></param>
        /// <param name="description"></param>
        /// <param name="dueDate"></param>
        /// <returns>return an empty response or error</returns>
        public void AddTask(string email, string boardName, string title, string description, DateTime dueDate) { this._boardFacade.AddTask(email, boardName, title, description, dueDate); }


        /// <summary>
        /// this function calls for the boardFacade UpdateTaskDueDate 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="dueDate"></param>
        /// <returns>return an empty response or error</returns>
        public void UpdateTaskDueDate(string email, string boardName, int columnOrdinal, int taskId, DateTime dueDate) { this._boardFacade.UpdateTaskDueDate(email, boardName, columnOrdinal, taskId, dueDate); }


        /// <summary>
        ///  this function calls for boardFacade UpdateTaskTitle 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="title"></param>
        /// <returns>return an empty response or error</returns>
        public void UpdateTaskTitle(string email, string boardName, int columnOrdinal, int taskId, string title)
        {
            this._boardFacade.UpdateTaskTitle(email, boardName, columnOrdinal, taskId, title);
        }


        /// <summary>
        /// this function calls for the boardFacade UpdateTaskDescription
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="description"></param>
        /// <returns> return an empty response or error </returns>
        public void UpdateTaskDescription(string email, string boardName, int columnOrdinal, int taskId, string description)
        {
            this._boardFacade.UpdateTaskDescription(email, boardName, columnOrdinal, taskId, description);
        }


        /// <summary>
        /// this function calls for the boardFacade AdvanceTask 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <returns>return an empty response or error</returns>
        public void AdvanceTask(string email, string boardName, int columnOrdinal, int taskId)
        {
            this._boardFacade.AdvanceTask(email, boardName, columnOrdinal, taskId);
        }



        /// <summary>
        /// this function for the boardFacade GetColumn
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <returns>return the list of Tasks in the specific column or error </returns>
        internal List<TaskBL> GetColumn(string email, string boardName, int columnOrdinal)
        {
            return this._boardFacade.GetColumn(email, boardName, columnOrdinal);
        }


        /// <summary>
        /// this function calls for the CreateBoard in boardFacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="name"></param>
        /// <returns>return an empty response or error</returns>
        public void CreateBoard(string email, string name)
        {
                this._boardFacade.CreateBoard(email, name);
        
        }

            /// <summary>
            /// this function calls for DeleteBoard in the boardFacade 
            /// </summary>
            /// <param name="email"></param>
            /// <param name="name"></param>
            /// <returns> return an empty response or error </returns>
            public void DeleteBoard(string email, string name)
            {
                this._boardFacade.DeleteBoard(email, name);
            }



            /// <summary>
            /// this function calls to the InProgressTasks in the BoardFacade
            /// </summary>
            /// <param name="email"></param>
            /// <returns> return the list of task in the Inprogress Column or error </returns>
            internal List<TaskBL> InProgressTasks(string email)
            {
                return this._boardFacade.InProgressTasks(email);
            }


            //////////////////////////////////////////////////////// ** Milestone2
            /// <summary>
            /// this function if the user is logged in will call to the function GetUserBoards in the board facade
            /// </summary>
            /// <param name="email"></param>
            /// <returns> it will return a list of the id's of the user boards</returns>
            /// <exception cref="Exception"></exception>
            internal List<int> GetUserBoards(string email)
            {
                if (_userFacade.UserLoggedIn(email))
                    return _boardFacade.GetUserBoards(email);
                else
                    throw new Exception("User is not Logged In");
            }
        /// <summary>
        ///  this function if the user is logged in will call to the function and it will change the assignee to another new email assigne
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskID"></param>
        /// <param name="emailAssignee"></param>
        internal void AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
            {
                _boardFacade.AssignTask(email, boardName, columnOrdinal, taskID, emailAssignee);
            }
        /// <summary>
        ///  this function if the user is logged in will call to the function Leaveboard in boardfacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardID"></param>
        internal void LeaveBoard(string email, int boardID)
            {
                _boardFacade.LeaveBoard(email, boardID);
            }
        /// <summary>
        /// this function if the user is logged in will call to the function Transferownership in boardFacade
        /// </summary>
        /// <param name="currentOwnerEmail"></param>
        /// <param name="newOwnerEmail"></param>
        /// <param name="boardName"></param>
        internal void TransferOwnership(string currentOwnerEmail, string newOwnerEmail, string boardName)
            {
                _boardFacade.TransferOwnership(currentOwnerEmail, newOwnerEmail, boardName);
            }
        /// <summary>
        /// this function if the user is logged in will call to the function JoinBoard in boardFacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardID"></param>
        /// <exception cref="Exception"></exception>
        internal void JoinBoard(string email, int boardID)
            {
                if (_userFacade.UserLoggedIn(email))
                {
                    _boardFacade.joinBoard(email, boardID);
                }
                else
                {
                    throw new Exception("User is not Logged In");
                }
            }
        /// <summary>
        /// this function if the user is logged in will call to the function in boardFacade
        /// </summary>
        /// <param name="boardId"></param>
        /// <returns></returns>
        internal string GetBoardName(int boardId)
            {
                return _boardFacade.GetBoardName(boardId);
            }
        /// <summary>
        /// this function if the user is logged in will call to the functions LoadData in UserFacade and BoardFacade
        /// </summary>
        internal void LoadData()
            {
                _boardFacade.LoadData();
                _userFacade.LoadData();
            }
        /// <summary>
        /// this function if the user is logged in will call to the functions DeleteData in both UserFacade and BoardFacade
        /// </summary>
        internal void DeleteData()
            {
                _boardFacade.DeleteData();
                _userFacade.DeleteData();
            }
        /// <summary>
        /// this function if the user is logged in will call to the function GetBoardOwner in BoardFacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <returns>return the Owner of the board unless an error occurred</returns>
        public string GetBoardOwner(string email, string boardName)
            {
                return this._boardFacade.GetBoardOwner(email, boardName);
            }

        internal int GetCurrentBoardID()
        {
          return this._boardFacade.GetCurrentId();
        }
    }
    }


