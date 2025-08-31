using IntroSE.Kanban.Backend.BusinessLayer;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DAOs
{
    public class TaskDAO
    {
        private bool isPersisted;
        TaskController taskController = new TaskController();
        private int columnOrdinal;
        public int ColumnOrdinal { get { return columnOrdinal; } set {
                if (isPersisted) { columnOrdinal = value; }
            } }
        private int id;
        public int ID
        {
            get { return id; }
            set
            {
                if (isPersisted) { id = value; }
            }
        }
        public string tittle;
        public string Tittle { get { return tittle; } set { if(isPersisted) { tittle = value; } } }
        private string description;
        public string Desctiption { get { return description; } set {
                if(isPersisted)
                description = value; } }
        private string assignee_email;
        public string Assignee_Email { get { return assignee_email; }
            set { 
                if(isPersisted)
                assignee_email = value;
                AssignTask(value);
            
            } }
        private DateTime due_date;
        public DateTime DueDate { get { return due_date; } set { if (isPersisted)
                {
                    due_date = value;
                    UpdateTaskDueDate(due_date);
                }
            } }
        private DateTime creation_time;
        public DateTime CreationTime
        {
            get { return creation_time; }
            set
            {
                if (isPersisted)
                    creation_time = value;

            }
        }


        public TaskDAO(int id,string title,string description,DateTime dueDate,DateTime creationtime,int columnordinal , string emailassigne,bool isper)
        {
            this.id = id;
            this.tittle = title;
            this.description = description;
            this.due_date = dueDate;
            this.creation_time = creationtime;
            this.columnOrdinal = columnordinal;
            this.assignee_email = emailassigne;
            this.isPersisted = isper;
            if (isper==false) {PersistTask();}
        }
        /// <summary>
        /// this will delete task from the data base 
        /// </summary>
        internal void DeleteTask()
        {
            if (isPersisted)
            {
                isPersisted = !taskController.RemoveTask(this);
            }
            
        }
        /// <summary>
        /// this will a task to the Tasks Table in the data base
        /// </summary>
        internal void PersistTask()
        {
            if (!isPersisted)
            {
                isPersisted = taskController.AddTask(this);  
            }
        }
        /// <summary>
        /// this function will update the task's description in the Data base
        /// </summary>
        /// <param name="newDescription"></param>
        internal void UpdateTaskDescription(string newDescription)
        {
            if (isPersisted && taskController.UpdateTaskDescription(this.ID, newDescription))
            {
                this.Desctiption = newDescription;
            }
        }
        /// <summary>
        /// this function will move the task in the data base
        /// </summary>
        /// <param name="newOrdinal"></param>
        internal void MoveTask(int newOrdinal)
        {
            if (isPersisted && taskController.MoveTask(this.ID, newOrdinal))
            {
                this.ColumnOrdinal = newOrdinal;
            }
        }
        /// <summary>
        /// this function will update the task title in the data base
        /// </summary>
        /// <param name="newTitle"></param>
        internal void UpdateTaskTitle(string newTitle)
        {
            if (isPersisted && taskController.UpdateTaskTitle(this.ID, newTitle))
            {
                this.tittle = newTitle;
            }
        }
        /// <summary>
        /// this function will update the task's due date in the data base
        /// </summary>
        /// <param name="newDate"></param>
        internal void UpdateTaskDueDate(DateTime newDate)
        {
            taskController.UpdateTaskDueDate(this.ID, newDate);
            
            
        }
        /// <summary>
        /// this function will assign the task in the data base
        /// </summary>
        /// <param name="newAssignee"></param>
        internal void AssignTask(string newAssignee)
        {
          taskController.AssignTask(this.ID, newAssignee);  
        }
    }
}
