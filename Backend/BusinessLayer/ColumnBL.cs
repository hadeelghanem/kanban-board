using DotLiquid.Tags;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DAOs;
using log4net;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    public class ColumnBL
    {
        private int columnsLimit;
        private int boardid;
        private Dictionary<int, TaskBL> Tasks;
        private int columnOrdinal { get; set; }//0 - backlog  /1  -  inProgress/ 2 - Done 
        private string colName;

        private BoardDAO boardDAO;


        private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);



        public ColumnBL(int boardId, string colName, int columnOrdinal)
        {
            this.boardid = boardId;
            this.Tasks = new Dictionary<int, TaskBL>();
            this.columnOrdinal = columnOrdinal; // Fixing the assignment here
            this.colName = colName;
            this.columnsLimit = -1; //no limit by default
            this.boardDAO = new BoardDAO();
            
        }
        /// <summary>
        ///  this function gets the limit of the requested column
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <returns> return the limit of the requested column which value type is int </returns>
        public int GetColumnLimit(string email, string boardName, int columnOrdinal)
        {
            return this.columnsLimit;
        }
        /// <summary>
        ///  this function get the requested column name
        /// </summary>
        /// <param name="columnOrdinal"></param>
        /// <returns> return the requested column name which value type is string </returns>
        public string GetColumnName(int columnOrdinal)
        {
            return this.colName;
        }
        /// <summary>
        /// this function limit the requested column limit with the limit is given in the signture
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="limit"></param>
        public void LimitColumn(string email, string boardName, int columnOrdinal, int limit)
        {
            if (limit < 0) { 
            throw new ArgumentOutOfRangeException("limit is not Valid");
            }
            if (columnOrdinal < 0 | columnOrdinal > 2)
            { 
                throw new Exception("Column Ordinal is not valid");
            }
            this.columnsLimit = limit;
            


        }
        /// <summary>
        /// this function gets the requested task by its id 
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns> and return the task which value type is TaskBL </returns>
        /// <exception cref="Exception"></exception>
        public TaskBL getTask(int taskId)
        {
            if (Tasks.ContainsKey(taskId))
            {
                return Tasks[taskId];
            }
            else
            {
                Log.Error("Task does not exists");
                throw new Exception("Task does'nt exists"); 
            }
        }
        /// <summary>
        /// this function gets the dictionary of tasks 
        /// </summary>
        /// <returns> and returns the dictionary of tasks which value type is Dictionary<int,TaskBL> </returns>
        internal Dictionary<int, TaskBL> getTasksList()
        {

            return Tasks;

        }

        /// <summary>
        /// this function adds task to the backlog column
        /// </summary>
        /// <param name="task"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="Exception"></exception>
        public void AddTask(TaskBL task)
        {
            if (this.Tasks.ContainsKey(task.Id))
            {
                Log.Error($"Task with the taskID: {task.Id} already existed.");
                throw new ArgumentException($"Task with the taskID: {task.Id} already existed.");
            }

            if (columnsLimit == -1 || this.Tasks.Count < columnsLimit)
            {  
                this.Tasks.Add(task.Id, task);
            }
            else
            {
                Log.Error("Column is at maximum capacity");
                throw new Exception("Column is at maximum capacity");
            }
        }
        /// <summary>
        ///  this function removes task from the tasks dictionary
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns>and returns the removed task which value type is TaskBL </returns>
        /// <exception cref="Exception"></exception>
        public TaskBL RemoveTask(int taskId)
        {
            if (Tasks.ContainsKey(taskId))
            {
                TaskBL taskBL = Tasks[taskId];
                Tasks.Remove(taskId);
                taskBL.RemoveTaskDB();
                return taskBL;
            }
            else
            {
                Log.Error("Task doesn't exists");
                throw new Exception("Task doesn't exists"); 
            }
        }
        /// <summary>
        /// this function updates the task title 
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="title"></param>
        public void UpdateTaskTitle(int taskId, string title)
        {
            this.Tasks[taskId].UpdateTaskTitle(title);
        }
        /// <summary>
        ///  this function updates the task description
        /// </summary>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="description"></param>
        public void UpdateTaskDescription(int columnOrdinal, int taskId, string description)
        {
            this.Tasks[taskId].UpdateTaskDescription(description);
        }
        /// <summary>
        /// this function updates the task due date 
        /// </summary>
        /// <param name="taskId"></param>
        /// <param name="dueDate"></param>
        public void UpdateTaskDueDate(int taskId, DateTime dueDate)
        {
            this.Tasks[taskId].UpdateTaskDueDate(dueDate);
        }

        internal void AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
        {
            if (!Tasks.ContainsKey(taskID))
            {
                throw new Exception("Task doesn't exist");
            }
            this.Tasks[taskID].AssignTask(email, boardName, columnOrdinal, taskID, emailAssignee);
        }
    }
}
