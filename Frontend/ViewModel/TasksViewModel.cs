using Frontend.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frontend.ViewModel
{

    public class TasksViewModel : NotifiableObject
    {
        public ObservableCollection<TaskModel> BackLogTasks { get; set; }
        public ObservableCollection<TaskModel> InProgressTasks { get; set; }
        public ObservableCollection<TaskModel> DoneTasks { get; set; }
        private BackendModel controller;
        private BoardModel board { get; set; }
        private string returnMsg;
        public string ReturnMsg { get { return returnMsg; } set { returnMsg = value; RaisePropertyChanged("ReturnMsg"); } }
        public string BoardName { get; set; }
        public TasksViewModel(int boardID, UserModel u)
        {
            board = new BoardModel(u.Controller, boardID, u.UserName);
            BackLogTasks = board.BackLogTasks;
            InProgressTasks = board.InProgressTasks;
            DoneTasks = board.DoneTasks;
            BoardName = board.BoardName;


        }


    }
}
