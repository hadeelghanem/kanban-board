using IntroSE.Kanban.Backend.DataAccessLayer.DAOs;
using log4net;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations.Model;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    public class TaskBL
    {
        public int Id { get; private set; }
        public DateTime CreationTime { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; private set; }
        public TaskDAO taskDAO;
        public string assigne_email { get; set; }
        private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);



        public TaskBL(string title, string description, DateTime Due_Date, string assignee, int id)
        {
            this.Title = title;
            this.Description = description;
            this.Id = id; // Assign and increment the next available ID
            this.DueDate = Due_Date;
            this.CreationTime = DateTime.Now; // Fix initialization of Creation_Time
            this.assigne_email = assignee;
            taskDAO = new TaskDAO(id, title, description, DueDate, CreationTime, 0, assignee, false);
        }


     

        /// <summary>
        /// Updates the Task's Description
        /// </summary>
        /// <param name="description"></param>
        internal void UpdateTaskDescription(string description)
        {
            this.Description = description;
            this.taskDAO.Desctiption = description;
            this.taskDAO.UpdateTaskDescription(description);
            Log.Info("Description's Task is Updated Successfully");
        }
        /// <summary>
        /// Updates the tasks Due Date 
        /// </summary>
        /// <param name="dueDate"></param>
        internal void UpdateTaskDueDate(DateTime dueDate)
        {
            //if (DueDate > dueDate)
            //{
            //    Log.Error("Invalid due date");
            //    throw new Exception("InValid Due Date");
            //}
            //if (dueDate < DateTime.Now)
            //{
            //    Log.Error("Invalid due date");
            //    throw new Exception("InValid Due Date ");
            //}
            this.DueDate = dueDate;
            this.taskDAO.DueDate = dueDate;
            //this.taskDAO.UpdateTaskDueDate(dueDate);
            Log.Info("Tasks's Due Date Updated Successfully");
        }
        /// <summary>
        /// Updates the task's title
        /// </summary>
        /// <param name="title"></param>
        public void UpdateTaskTitle(string title)
        {
            this.Title = title;
            this.taskDAO.tittle = title;
            this.taskDAO.UpdateTaskTitle(title);
            Log.Info("Task's Title Updated Successfully");

        }
        /// <summary>
        ///  this Function will change the assignee to another new email assignee
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskID"></param>
        /// <param name="emailAssignee"></param>
        /// <exception cref="Exception"></exception>
        public void AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
        {
            if (this.assigne_email != email || this.assigne_email is null)
            {
                Log.Error($"assigne_email is {this.assigne_email} and email is {email})");
                Log.Error($"is assigne email null ? {this.assigne_email is null}");
                throw new Exception("Email Assigne is Invalid (TaskBL)");
            }
            this.assigne_email = emailAssignee;
            this.taskDAO.Assignee_Email = emailAssignee;


        }
        /// <summary>
        /// This function will advance the Task from one Column to another in the Data base
        /// </summary>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        public void AdvanceDB(int columnOrdinal, int taskId)
        {
            if (columnOrdinal < 2)
            {
                this.taskDAO.ColumnOrdinal = columnOrdinal + 1;

            }
        }
        /// <summary>
        /// this function will remove the Task from Data Base
        /// </summary>
        public void RemoveTaskDB()
        {
            this.taskDAO.DeleteTask();
        }
        /// <summary>
        /// this function will add the Task to Data Base
        /// </summary>
        public void AddTaskToDB()
        {
            this.taskDAO.PersistTask();
        }
    }
}
