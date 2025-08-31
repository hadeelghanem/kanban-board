using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Frontend.Model
{
    public class TaskModel : NotifiableModelObject
    {
        private int Id;
        public int ID { get { return Id; } private set { Id = value; RaisePropertyChanged("Id"); } }
        private string title;
        public string Title { get { return title; } private set { title = value; RaisePropertyChanged("title"); } }    
        private string description;
        public string Description { get {return description; } private set { description = value; RaisePropertyChanged("description"); }  }
        private string assignee_email;
        public string Assignee_Email { get { return assignee_email; } private set {  assignee_email = value; RaisePropertyChanged(assignee_email); }  }
        private DateTime duedate;
        public DateTime DueDate { get { return duedate; } private set { duedate = value; RaisePropertyChanged("duedate"); } }
        private DateTime creationtime;
        public DateTime CreationTime { get { return creationtime; } private set { creationtime = value; RaisePropertyChanged("creationtime"); } }

        public TaskModel(BackendModel controller, int Id, string title, string descreption, string assignee, DateTime duedate, DateTime creationtime) : base(controller)
        {
            this.Id = Id;
            this.title = title;
            this.description = descreption;
            this.assignee_email = assignee;
            this.duedate = duedate;
            this.creationtime = creationtime;

        }
 
        public TaskModel(BackendModel controller, (int Id, string Title, string description,string assigne,DateTime duedate , DateTime creationtime) task) : this(controller, task.Id, task.Title, task.description,task.assigne,task.duedate,task.creationtime) { }


    }
}
