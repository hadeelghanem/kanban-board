using DotLiquid;
using IntroSE.Kanban.Backend.DataAccessLayer.DAOs;
using log4net;
using SqlKata;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class BoardBL
    {
        public int TaskCounter = 0;
        private ColumnBL[] Columns;
        private int[] ColLimits;
        private string boardname;
        internal int BoardId;
        private string Owner;
        private List<string> members;
        private BoardDAO boardDAO;
        private TaskDAO taskDAO;
        private BoardMembersDAO boardMembersDAO;
        private BoardTasksDAO BoardTasksDAO;

        private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);



        public BoardBL(int BoardId, string boardname, string Owner)
        {
            this.BoardId = BoardId;
            this.members = new List<string>();
            members.Add(Owner);
            this.Owner = Owner;
            Columns = new ColumnBL[3];
            Columns[0] = new ColumnBL(BoardId, "backlog", 0);
            Columns[1] = new ColumnBL(BoardId, "in progress", 1);
            Columns[2] = new ColumnBL(BoardId, "done", 2);
            this.boardname = boardname;
            ColLimits = new int[3];
            ColLimits[0] = -1;
            ColLimits[1] = -1;
            ColLimits[2] = -1;
            this.boardDAO = new BoardDAO(boardname, BoardId, Owner, TaskCounter, -1, -1, -1, false);

        }
        /// <summary>
        /// this Function return the boards name 
        /// </summary>
        /// <returns> it returns value type string </returns>
        public string getBoardName()
        {
            return boardname;
        }
        /// <summary>
        /// return the current owner of this board
        /// </summary>
        /// <returns></returns>
        public string GetOwner()
        {
            return this.Owner;
        }
        /// <summary>
        /// this functionreturn the board id 
        /// </summary>
        /// <returns> this function returns value type int </returns>
        public int getBoardId()
        {
            return BoardId;
        }
        /// <summary>
        /// this function returns the in Progress Column 
        /// </summary>
        /// <returns>it returns the value type of ColumnBL</returns>
        public ColumnBL getInProgressColumn()
        {
            return Columns[1];
        }
        /// <summary>
        /// this function retruns all the columns 
        /// </summary>
        /// <returns>it returns the value type of int array of ColumnBL</returns>
        public object GetColumns()
        {
            return Columns;
        }
        /// <summary>
        /// this function return the list of members in the BoardBL
        /// </summary>
        /// <returns></returns>
        public List<string> GetMembersList()
        {
            return members;
        }
        /// <summary>
        /// this function sets a new Owner to the board and changes the Owner in the BoardDAO
        /// </summary>
        /// <param name="newOwnerEmail"></param>
        public void SetNewOwner(string newOwnerEmail)
        {
            Owner = newOwnerEmail;
            boardDAO.Owner = newOwnerEmail;
        }
        /// <summary>
        /// this function return the Column requested 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <returns> return a list of Tasks that are belonging the column </returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public List<TaskBL> GetColumn(string email, string boardName, int columnOrdinal)
        {
            List<TaskBL> result = new List<TaskBL>();
            if (columnOrdinal < 0 || columnOrdinal >= Columns.Length)
            {
                Log.Error($"Invalid column ordinal: {columnOrdinal}");
                throw new ArgumentOutOfRangeException(nameof(columnOrdinal), "Invalid column ordinal");
            }
            var tasks = Columns[columnOrdinal].getTasksList();

            foreach (TaskBL t in tasks.Values)
            {
                result.Add(t);
            }
            Log.Info("Column list of task is returned successfully");
            return result;
        }
        /// <summary>
        /// this function return the limit of the requested column
        /// </summary>
        /// <param name="columnOrdinal"></param>
        /// <returns>return the value type of int</returns>
        internal int GetColumnLimit(int columnOrdinal)
        {
            Log.Info("returned the column limit successfully");
            return ColLimits[columnOrdinal];
        }
        /// <summary>
        /// this function returns the name of the column requested
        /// </summary>
        /// <param name="columnOrdinal"></param>
        /// <returns> return the return value of int </returns>
        internal string GetColumnName(int columnOrdinal)
        {
            Log.Info("returned the column name successfully");
            return Columns[columnOrdinal].GetColumnName(columnOrdinal);
        }
        /// <summary>
        /// this function changes the Limit of the column
        /// </summary>
        /// <param name="columnOrdinal"></param>
        /// <param name="limit"></param>
        public void SetColumnLimit(int columnOrdinal, int limit)
        {
            Log.Info("changed the column limit successfully");
            ColLimits[columnOrdinal] = limit;
            if (columnOrdinal == 0) boardDAO.FirstColumn = limit;
            if (columnOrdinal == 1) boardDAO.SecondColumn = limit;
            if (columnOrdinal == 2) boardDAO.ThirdColumn = limit;

        }
        /// <summary>
        /// this function add's the requested task to the column Dictionary of Tasks
        /// </summary>
        /// <param name="title"></param>
        /// <param name="description"></param>
        /// <param name="dueDate"></param>
        /// <exception cref="Exception"></exception>
        public void AddTask(string email,string title, string description, DateTime dueDate)
        {
            Dictionary<int, TaskBL> tasks = (Dictionary<int, TaskBL>)Columns[0].getTasksList();
            if (ColLimits[0] != -1 && tasks.Count >= ColLimits[0])
            {
                Log.Error("Task limit reached for backlog column");
                throw new Exception("Task limit reached for backlog column");
            }

            TaskBL task = new TaskBL(title, description, dueDate,email, TaskCounter);
            Columns[0].AddTask(task);
            TaskCounter++;
            Log.Info("Task was Added to the column successfully");
        }
        /// <summary>
        /// this function Advances the Task from one Column to Another 
        /// </summary>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <exception cref="ArgumentException"></exception>
        public void AdvanceTask(int columnOrdinal, int taskId)
        {
            if (columnOrdinal < 0 || columnOrdinal >= Columns.Length - 1)
            {
                Log.Error("Invalid column ordinal");
                throw new ArgumentException("Invalid column ordinal");
            }
            ColumnBL column = Columns[columnOrdinal];
            TaskBL task = column.RemoveTask(taskId);
            Columns[columnOrdinal + 1].AddTask(task);
            task.AdvanceDB(columnOrdinal, taskId);
            Log.Info("The Task was advanced successfully");
        }
        /// <summary>
        /// this function Updates the Title of the task
        /// </summary>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="title"></param>
        public void UpdateTaskTitle(int columnOrdinal, int taskId, string title)
        {

            Columns[columnOrdinal].UpdateTaskTitle(taskId, title);
        }
        /// <summary>
        /// this function Update the Description of the Task
        /// </summary>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="description"></param>
        public void UpdateTaskDescription(int columnOrdinal, int taskId, string description)
        {
            Columns[columnOrdinal].UpdateTaskDescription(columnOrdinal, taskId, description);
        }
        /// <summary>
        /// this function Updates the Due Date of the Task 
        /// </summary>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="dueDate"></param>
        public void UpdateTaskDueDate(int columnOrdinal, int taskId, DateTime dueDate)
        {
            Columns[columnOrdinal].UpdateTaskDueDate(taskId, dueDate);
        }
        /// <summary>
        /// This function moves the Task
        /// </summary>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public void MoveTask(int columnOrdinal, int taskId)
        {

            if (columnOrdinal < 0 || columnOrdinal >= Columns.Length - 1)
                throw new ArgumentException("Invalid column ordinal for move");

            ColumnBL sourceColumn = Columns[columnOrdinal];
            ColumnBL targetColumn = Columns[columnOrdinal + 1];


            if (!sourceColumn.getTasksList().ContainsKey(taskId))
                throw new ArgumentException("Task does not exist in the source column");


            if (ColLimits[columnOrdinal + 1] != -1 && targetColumn.getTasksList().Count >= ColLimits[columnOrdinal + 1])
                throw new InvalidOperationException("Target column limit reached");


            TaskBL task = sourceColumn.getTasksList()[taskId];
            sourceColumn.RemoveTask(taskId);
            targetColumn.AddTask(task);
        }
        /// <summary>
        /// This Function will Call to the Function in the ColumnBL 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskID"></param>
        /// <param name="emailAssignee"></param>
        public void AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
        {
            if (!members.Contains(emailAssignee))
            {
               Log.Error("email Assigne is not in members list in boardBL");
                throw new InvalidOperationException("the email assigne is invalid");
            }
           
            this.Columns[columnOrdinal].AssignTask(email, boardName, columnOrdinal, taskID, emailAssignee);
        }
        /// <summary>
        ///  this function Will let the user Leave the board by simply deleting him from the list of members and then will delete him from the BoardMemberDAO
        /// </summary>
        /// <param name="email"></param>
        /// <exception cref="Exception"></exception>
        public void LeaveMember(string email)
        {
            if (this.Owner.Equals(email))
            {
                throw new Exception("The Owner can't Leave the board");
            }
            members.Remove(email);
            BoardMembersDAO member = new BoardMembersDAO(BoardId, email, true);
            member.DeleteMember();
        }
        /// <summary>
        /// this function will Add a new member to the member list and update the BoardMemberDAO
        /// </summary>
        /// <param name="email"></param>
        /// <exception cref="Exception"></exception>
        public void AddMember(string email)
        {
            if (members.Contains(email))
            {
                throw new Exception("member already exists");
            }

                Console.WriteLine($"Add member {email}");
                members.Add(email);
                BoardMembersDAO newMember = new BoardMembersDAO(this.BoardId, email, false);
            
        }
        /// <summary>
        /// this function will delete a board from the Database
        /// </summary>
        public void DeleteBoardDB()
        {
            boardDAO.BoardDelete();
        }
        /// <summary>
        /// this function will create a board in the Data Base
        /// </summary>
        /// <param name="id"></param>
        /// <param name="email"></param>
        /// <param name="name"></param>
        internal void CreateBoardDB(int id, string email, string name)
        {
            boardDAO = new BoardDAO(name, id, email, TaskCounter, -1, -1, -1, false);
            boardDAO.BoardPersist();
        }
    }
}