using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DAOs
{
    internal class BoardTasksDAO
    {
        private bool isPersisted;
        public bool IsPersisted
        {
            get { return isPersisted; }
            set
            {
                isPersisted = value;
            }
        }
        private int boardid;
        public int Boardid { get { return boardid; } set { boardid = value; } }
        private int taskid;
        public int Taskid { get { return taskid; } set { taskid = value; } }
        private BoardTasksController btc;
        public BoardTasksDAO(int boardid, int taskid, bool isper)
        {

            btc = new BoardTasksController();
            this.Boardid = boardid;
            this.Taskid = taskid;
            IsPersisted = isper;
            if (isPersisted) { PersistTask(); }
        }
        /// <summary>
        /// this will add the task to BoardTasks Table in the data base
        /// </summary>
        public void PersistTask()
        {
            btc.InsertTask(this);
            isPersisted = true;
        }
        /// <summary>
        /// this function will remove a task from the BoardTasks Table in the data base
        /// </summary>
        public void RemoveTask()
        {
            btc.RemoveTask(this);
            isPersisted= false;
        }
    }


}
