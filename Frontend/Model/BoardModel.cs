using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frontend.Model
{
    public class BoardModel : NotifiableModelObject
    {
        /// <summary>
        //observable collections to store tasks in different states
        /// 
        /// </summary>
        public ObservableCollection<TaskModel> BackLogTasks { get; set; }
        public ObservableCollection<TaskModel> InProgressTasks { get; set; }
        public ObservableCollection<TaskModel> DoneTasks { get; set; }

        private int id;
        private string name;
        public string BoardName
        {
            get { return name; }
             set { name = value;
                RaisePropertyChanged("BoardName");
            }
        }
        private UserModel u;
        public int Id
        {
            get { return id; }
            set { id = value;
                RaisePropertyChanged("Id");
            }

        }
        private string owner;
        public string Owner { get { return owner; }set { owner = value;
                RaisePropertyChanged("Owner");
            } }
        /// <summary>
        ///  //constructor Initializes a BoardModel with an ID and email
        /// </summary>
        /// <param name="controller"></param>
        /// <param name="boardId"></param>
        /// <param name="email"></param>
        public BoardModel(BackendModel controller, int boardId, string email) : base(controller)
        {
           
            Id = boardId;
            u = new UserModel(controller, email);
            BoardName = (this.Controller.GetBoardName(boardId)).ToString();
            BackLogTasks = new ObservableCollection<TaskModel>(this.Controller.GetTasksCol(email, 0, name));
            InProgressTasks = new ObservableCollection<TaskModel>(this.Controller.GetTasksCol(email, 1, name));
            DoneTasks = new ObservableCollection<TaskModel>(this.Controller.GetTasksCol(email, 2, name));
            Owner = email;
         
        }

        /// <summary>
        /// //constructor: Initializes a BoardModel with a name, ID, and email
        /// </summary>
        /// <param name="controller"></param>
        /// <param name="boardName"></param>
        /// <param name="boardId"></param>
        /// <param name="email"></param>
        public BoardModel(BackendModel controller, string boardName, int boardId, string email) : base(controller)
        {
            
            Id = boardId;
            u = new UserModel(controller, email);
            name = boardName;
            BackLogTasks = new ObservableCollection<TaskModel>(this.Controller.GetTasksCol(email, 0, name));
            InProgressTasks = new ObservableCollection<TaskModel>(this.Controller.GetTasksCol(email, 1, name));
            DoneTasks = new ObservableCollection<TaskModel>(this.Controller.GetTasksCol(email, 2, name));
            Owner = email;
          
        }

    }
}
