using IntroSE.Kanban.Backend.BusinessLayer;
using IntroSE.Kanban.Backend.ServiceLayer;
using Kanban.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Frontend.Model
{
    public class BackendModel
    {
        private static ServiceFactory ServiceFactory=new ServiceFactory();

        public BackendModel()
        {          ServiceFactory.LoadData();
        }

        public UserModel Register(string email, string password)
        {
            string result = ServiceFactory.us.Register(email, password);
            Response res = JsonSerializer.Deserialize<Response>(result);
            if (!res.isError())
            {
                return new UserModel(this, email);
            }
            throw new Exception(res.ErrorMessage);

        }

        internal UserModel Login(string email, string password)
        {
            string result = ServiceFactory.us.Login(email, password);
            Response res = JsonSerializer.Deserialize<Response>(result);
            if (res.isError())
            {
                throw new Exception(res.ErrorMessage);
            }
            return new UserModel(this, email);
        }
        internal void Logout(string email)
        {
            string result  = ServiceFactory.us.Logout(email);
            Response res = JsonSerializer.Deserialize<Response>(result);
            if (res.isError())
            {
                throw new Exception(res.ErrorMessage);

            }
        }
        public List<BoardModel> getUserBoards(string email)
        {
            string str = ServiceFactory.BS.GetUserBoards(email);
            List<BoardModel> list = new List<BoardModel>();
            Response response = JsonSerializer.Deserialize<Response>(str);

            if (!response.isError())
            {
                int[] ids = JsonSerializer.Deserialize<int[]>(response.ReturnValue.ToString());
                list = new List<BoardModel>();
                foreach (int id in ids)
                {
                    BoardModel bm = new BoardModel(this, id, email);
                    list.Add(bm);
                }
            }
            else
            {
                throw new ArgumentException(response.ErrorMessage);
            }
            return list;

        }

        internal BoardModel CreateBoard(string email,string name) {
            int id = ServiceFactory.bf.GetCurrentId();
            string result = ServiceFactory.BS.CreateBoard(email, name);
            Response response = JsonSerializer.Deserialize<Response>(result);
            if (response.isError())
            {
                throw new Exception(response.ErrorMessage);
            }
            return new BoardModel(this,id,email); // TODO : Should do a function that extracts the board ID
        }

        //private int GetCurrentBoardID()
        //{
        //    string result = ServiceFactory.BS.GetCurrentBoardID();
        //    Response id = JsonSerializer.Deserialize<Response>(result);
        //    if (id.isError())
        //    {
        //        throw new Exception($"{id.ErrorMessage}");
        //    }
        //  int  BoardID = (int)id.ReturnValue;
        //    return BoardID;
        //}

        internal TaskModel AddTask(string title,string boardName,string description, DateTime dueDate, string email)
        {
            string result = ServiceFactory.TS.AddTask(email,boardName,title, description, dueDate);

            Response response = JsonSerializer.Deserialize<Response>(result);
            if (response.isError())
            {
                throw new Exception(response.ErrorMessage);
            }
            //ID is ALWAYS 0!!!
            return new TaskModel(this, 0, title, description, email, dueDate, DateTime.Now); // TODO : Should do a function that extracts the task ID
        }
        internal void UpdateTaskDueDate(string email, string boardName, int columnOrdinal, int taskId, DateTime dueDate)
        {
            string result = ServiceFactory.TS.UpdateTaskDueDate(email, boardName, columnOrdinal, taskId, dueDate);
            Response response = JsonSerializer.Deserialize<Response>(result);
            if (response.isError())
            {
                throw new Exception(response.ErrorMessage);
            }

        }
        internal void UpdateTaskTitle(string email, string boardName, int columnOrdinal, int taskId, string title)
        {
            string result = ServiceFactory.TS.UpdateTaskTitle(email, boardName, columnOrdinal, taskId, title);
            Response response = JsonSerializer.Deserialize<Response>(result);
            if (response.isError())
            {
                throw new Exception(response.ErrorMessage);
            }
        }
        internal void UpdateTaskDescription(string email, string boardName, int columnOrdinal, int taskId, string description)
        {
            string result = ServiceFactory.TS.UpdateTaskDescription(email, boardName, columnOrdinal, taskId, description);
            Response response = JsonSerializer.Deserialize<Response>(result);
            if (response.isError())
            {
                throw new Exception(response.ErrorMessage);
            }
        }
        internal void AssignTask(string email, string boardName, int columnOrdinal, int taskId, string emailAssignee)
        {
            string result = ServiceFactory.TS.AssignTask(email, boardName, columnOrdinal, taskId, emailAssignee);
            Response response = JsonSerializer.Deserialize<Response>(result);
            if (response.isError())
            {
                throw new Exception(response.ErrorMessage);
            }
        }
        internal void AdvanceTask(string email, string boardName, int columnOrdinal, int taskId)
        {
            string result = ServiceFactory.TS.AdvanceTask(email, boardName, columnOrdinal, taskId);
            Response response = JsonSerializer.Deserialize<Response>(result);
            if (response.isError())
            {
                throw new Exception(response.ErrorMessage);
            }
        }

        internal string GetBoardName(int boardId)
        {
            string result = ServiceFactory.BS.GetBoardName(boardId);
            Response res = JsonSerializer.Deserialize<Response>(result);
            if (res.isError())
            {
                throw new Exception(res.ErrorMessage);
            }
            return res.ReturnValue.ToString();
        }

        internal List<TaskModel> GetTasksCol(string email, int col, string? boardname)
        {
            //retrieves tasks for a specific column of a board
            List<TaskModel> taskModels = new List<TaskModel>();
            string str = ServiceFactory.CS.GetColumn(email, boardname, col);
            Response res = JsonSerializer.Deserialize<Response>(str);
            if (res.isError())
            {
                throw new Exception(res.ErrorMessage);
            }
            TaskBL[] tasks = JsonSerializer.Deserialize<TaskBL[]>(res.ReturnValue.ToString());

            foreach (TaskBL taskBL in tasks)
            {
                TaskModel taskModel = new TaskModel(this, taskBL.Id, taskBL.Title, taskBL.Description, taskBL.assigne_email, taskBL.DueDate, taskBL.CreationTime);
                taskModels.Add(taskModel);
            }
            return taskModels;

        }
        private TaskModel[] convertToTaskModel(List<TaskBL> tasks) {
            //converts a list of TaskBL objects to an array of TaskModel objects
            TaskModel[] taskModels = new TaskModel[tasks.Count];
            for (int i = 0; i < tasks.Count; i++)
            {
                taskModels[i] = new TaskModel(this, tasks[i].Id, tasks[i].Title, tasks[i].Description, tasks[i].assigne_email, tasks[i].DueDate, tasks[i].CreationTime);
            }
            return taskModels;
        }

        public void DeleteBoard(string email, string boardName)
        {
            string result = ServiceFactory.BS.DeleteBoard(email, boardName);
            Response response = JsonSerializer.Deserialize<Response>(result);
            if (response.isError())
            {
                throw new Exception(response.ErrorMessage);
            }
        }
    }
}
