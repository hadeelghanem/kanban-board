using SqlKata;
using log4net;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DAOs;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    public class BoardFacade
    {
        private int nextBoardId {  get; set; }
        private readonly Dictionary<string, List<BoardBL>> userboards;
        private readonly Dictionary<string, BoardBL> boardsnames;
        private readonly Dictionary<int, BoardBL> boards;
        private readonly Dictionary<string, bool> LoggedIn;
        private BoardController bc = new BoardController();
        private TaskController tc = new TaskController();
        private BoardDAO boardDAO;
        private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public BoardFacade()
        {
            userboards = new Dictionary<string, List<BoardBL>>();
            boardsnames = new Dictionary<string, BoardBL>();
            boards = new Dictionary<int, BoardBL>();
            LoggedIn = new Dictionary<string, bool>();
            nextBoardId = 0;
        }



        /// <summary>
        /// this function Creates a new board 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="name"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="Exception"></exception>
        internal void CreateBoard(string email, string name)
        {
        
            Console.WriteLine($"{nextBoardId} ID current");
            if (string.IsNullOrEmpty(email))
            {
                Log.Error("email is null or empty");
                throw new ArgumentException("Email is null or empty");
            }
            if (string.IsNullOrEmpty(name))
            {
                Log.Error("Board name is null is null or empty");
                throw new ArgumentException("Board name is null or empty");
            }
          

            if (!userboards.ContainsKey(email))
            {
                AddNewUser(email,name,nextBoardId);
            }
            else
            {
                CheckBoard(email, name);
                AddToExistingUser(email,name,nextBoardId);
            }

         
        }
        /// <summary>
        /// this function will check if the board name already exists or not and if it does it will return an exception
        /// </summary>
        /// <param name="email"></param>
        /// <param name="name"></param>
        /// <exception cref="Exception"></exception>
        private void CheckBoard(string email, string name)
        {
            foreach (BoardBL board in userboards[email])
            {
                if (board.getBoardName().Equals(name))
                {
                    Log.Error("Board already exists for this user");
                    throw new Exception("Board already exists for this user");
                }
            }
        }
        /// <summary>
        ///  this function will add a new board to an already existing uer
        /// </summary>
        /// <param name="email"></param>
        /// <param name="name"></param>
        /// <param name="nextBoardId"></param>
        private void AddToExistingUser(string email, string name, int nextBoardId)
        {
            BoardBL newBoard = new BoardBL(nextBoardId, name, email);
            userboards[email].Add(newBoard);
            boardsnames[email + "_" + name] = newBoard;
            boards.Add(nextBoardId, newBoard);
           this.nextBoardId += 1;
            Console.WriteLine($"{this.nextBoardId} ID next");
        }
        /// <summary>
        /// this funnction will create a new list of BoardBL to the user then create a new board
        /// </summary>
        /// <param name="email"></param>
        /// <param name="name"></param>
        /// <param name="nextBoardId"></param>
        private void AddNewUser(string email, string name, int nextBoardId)
        {
            userboards[email] = new List<BoardBL>();
            BoardBL newBoard = new BoardBL(nextBoardId, name, email);
            userboards[email].Add(newBoard);
            boardsnames[email + "_" + name] = newBoard;
            boards.Add(nextBoardId, newBoard);
            this.nextBoardId += 1;
            Console.WriteLine($"{this.nextBoardId} ID next");
        }

        /// <summary>
        /// this function deletes the requested board
        /// </summary>
        /// <param name="email"></param>
        /// <param name="name"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="Exception"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        internal void DeleteBoard(string email, string name)
        {
            if (string.IsNullOrEmpty(email))
            {
                Log.Error("email is null or empty");
                throw new ArgumentException("Email is null or empty");
            }

            if (string.IsNullOrEmpty(name))
            {
                Log.Error("Board name is null is null or empty");
                throw new ArgumentException("Board name is null or empty");
            }

            if (!userboards.ContainsKey(email))
            {
                Log.Error("User does not exist");
                throw new Exception("User does not exist");

            }
            BoardBL boardToDelete = null;
            foreach (var board in userboards[email])
            {
                if (board.getBoardName().Equals(name))
                {
                    boardToDelete = board;
                    break;
                }
            }

            if (boardToDelete == null)
            {
                Log.Error("Board does not exists for this user");
                throw new InvalidOperationException("Board does not exist for this user");
            }
            int id = nextBoardId;
            userboards[email].Remove(boardToDelete);
            boardsnames.Remove(email + "_" + name);
            boards.Remove(id);
            boardToDelete.DeleteBoardDB();



        }
        /// <summary>
        /// this function adds the user to the data structre userboards
        /// </summary>
        /// <param name="email"></param>
        internal void AddUser(string email)
        {
            userboards.Add(email, new List<BoardBL>());
        }
        /// <summary>
        /// this function will get the list of task in the inprogress column 
        /// </summary>
        /// <param name="email"></param>
        /// <returns> return the list of the tasks in the inprogress column which value type is List<TaskBL> </returns>
        /// <exception cref="InvalidOperationException"></exception>
        internal List<TaskBL> InProgressTasks(string email)
        {
            if (!userboards.ContainsKey(email))
            {
                Log.Error("User does not exists");
                throw new InvalidOperationException("User does not exist");
            }
            List<TaskBL> inProgressTasks = new List<TaskBL>();
            foreach (var board in userboards[email])
            {
                ColumnBL inprogress = (ColumnBL)board.getInProgressColumn();
                Dictionary<int, TaskBL> tasks = (Dictionary<int, TaskBL>)inprogress.getTasksList();

                foreach (KeyValuePair<int, TaskBL> entry in tasks)
                {
                    TaskBL t = entry.Value;
                    inProgressTasks.Add(t);
                }
            }

            return inProgressTasks;
        }
        /// <summary>
        /// this function gets the limit of the requested column
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <returns> return the limit of the requested column which value type is int </returns>
        /// <exception cref="InvalidOperationException"></exception>
        internal int GetColumnLimit(string email, string boardName, int columnOrdinal)
        {
            string key = email + "_" + boardName;
            if (!boardsnames.ContainsKey(key))
            {
                Log.Error("Board does not exist for this user");
                throw new InvalidOperationException("Board does not exist for this user");
            }
            return boardsnames[key].GetColumnLimit(columnOrdinal);
        }
        /// <summary>
        /// this function get the requested column name
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <returns>return the requested column name which value type is string </returns>
        /// <exception cref="InvalidOperationException"></exception>
        internal string GetColumnName(string email, string boardName, int columnOrdinal)
        {
            string key = email + "_" + boardName;
            if (!boardsnames.ContainsKey(key))
            {
                Log.Error("Board does not exist for this user");
                throw new InvalidOperationException("Board does not exist for this user");
            }
            return boardsnames[key].GetColumnName(columnOrdinal);
        }

        /// <summary>
        /// thi function limit the requested column limit with the limit is given in the signture
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="limit"></param>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="Exception"></exception>
        /// <exception cref="ArgumentException"></exception>
        internal void LimitColumn(string email, string boardName, int columnOrdinal, int limit)
        {
            string key = email + "_" + boardName;
            if (!boardsnames.ContainsKey(key))
            {
                Log.Error("Board does not exist for this user");
                throw new InvalidOperationException("Board does not exist for this user");
            }
            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                Log.Warn("the ordinal column is not in the range 0-2");
                throw new Exception("the ordinal column is not in the range 0-2");
            }
            if (limit < 0)
            {
                Log.Error("limit is incorrect");
                throw new ArgumentException("Limit cannot be less than 0");
            }

            boardsnames[key].SetColumnLimit(columnOrdinal, limit);

        }
        /// <summary>
        /// this function adds task to the backlog column 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="title"></param>
        /// <param name="description"></param>
        /// <param name="dueDate"></param>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="ArgumentException"></exception>
        internal void AddTask(string email, string boardName, string title, string description, DateTime dueDate)
        {
            string key = email + "_" + boardName;
            if (!boardsnames.ContainsKey(key))
            {
                Log.Error("Board does not exist for this user");
                throw new InvalidOperationException("Board does not exist for this user");
            }

            if (title.Length < 1 || title.Length > 50 || title is null)
            {
                Log.Error("Title is not valid");
                throw new ArgumentException("Title is not valid");
            }
            if (description.Length > 300)
            {
                Log.Error("Description is too long!, maximum letters is 300.");
                throw new ArgumentException("Description is too long!, maximum letters is 300.");
            }

            boardsnames[key].AddTask(email, title, description, dueDate);

        }
        /// <summary>
        /// this function advance the task from one column to another column 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <exception cref="InvalidOperationException"></exception>
        internal void AdvanceTask(string email, string boardName, int columnOrdinal, int taskId)
        {
            string key = email + "_" + boardName;
            if (!boardsnames.ContainsKey(key))
            {
                Log.Error("Board does not exist for this user");
                throw new InvalidOperationException("Board does not exist for this user");

            }
            boardsnames[key].AdvanceTask(columnOrdinal, taskId);

        }
        /// <summary>
        /// this function Updates the task title 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="title"></param>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="Exception"></exception>
        public void UpdateTaskTitle(string email, string boardName, int columnOrdinal, int taskId, string title)
        {
            string key = email + "_" + boardName;
            if (!boardsnames.ContainsKey(key))
            {
                Log.Error("Board does not exist for this user");
                throw new InvalidOperationException("Board does not exist for this user");
            }
            else if (title.Length > 50 | title is null)
            {
                throw new Exception("Title is not valid");

            }
            else
            {
                boardsnames[key].UpdateTaskTitle(columnOrdinal, taskId, title);
            }
        }
        /// <summary>
        ///  this function updates the requested task description 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="description"></param>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="ArgumentException"></exception>
        internal void UpdateTaskDescription(string email, string boardName, int columnOrdinal, int taskId, string description)
        {
            string key = email + "_" + boardName;
            if (!boardsnames.ContainsKey(key))
            {
                Log.Error("Board does not exist for this user");
                throw new InvalidOperationException("Board does not exist for this user");
            }
            if (description.Length > 300 || description is null)
            {
                throw new ArgumentException("Description is too Long! , The maximum is 300 letters");
            }
            boardsnames[key].UpdateTaskDescription(columnOrdinal, taskId, description);

        }
        /// <summary>
        ///  this function updates the requested task Due Date 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <param name="dueDate"></param>
        /// <exception cref="InvalidOperationException"></exception>
        internal void UpdateTaskDueDate(string email, string boardName, int columnOrdinal, int taskId, DateTime dueDate)
        {
            string key = email + "_" + boardName;
            if (!boardsnames.ContainsKey(key)) throw new InvalidOperationException("Board does not exist for this user"); Log.Error("Board does not exist for this user");
            boardsnames[key].UpdateTaskDueDate(columnOrdinal, taskId, dueDate);

        }
        /// <summary>
        ///  this function gets the requested column 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <returns> return the list of task that are belonging to the requested column which value type is List<TaskBL> </returns>
        /// <exception cref="Exception"></exception>
        internal List<TaskBL> GetColumn(string email, string boardName, int columnOrdinal)
        {
            string key = email + "_" + boardName;
            if (!boardsnames.ContainsKey(key))
            {
                Log.Error("Board does not exist for this user");
                throw new Exception("Board does not exist for this user");
            }
            return boardsnames[key].GetColumn(email, boardName, columnOrdinal);
        }
        /// <summary>
        /// this function removes the board by its name 
        /// </summary>
        /// <param name="boardName"></param>
        /// <param name="email"></param>
        internal void RemoveByName(string boardName, string email)
        {
            if (userboards.ContainsKey(email))
            {
                List<BoardBL> boardBLs = userboards[email];
                for (int i = 0; i < boardBLs.Count; i++)
                {
                    if (boardBLs[i].getBoardName().Equals(boardName))
                    {
                        boardBLs.RemoveAt(i);
                        boardsnames.Remove(email + "_" + boardName);
                        i--;
                    }
                }
            }
        }

        /// <summary>
        ///  this function moves the task 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskId"></param>
        /// <returns>and return a message if it was moved successfully or not </returns>
        public string MoveTask(string email, string boardName, int columnOrdinal, int taskId)
        {
            string key = email + "_" + boardName;
            if (!boardsnames.ContainsKey(key))
                return "Board does not exist for this user";

            try
            {
                boardsnames[key].MoveTask(columnOrdinal, taskId);
                return "Task moved successfully";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        ///  this a helping function which is used to turn the dicitionary to a list 
        /// </summary>
        /// <param name="columnOrdinal"></param>
        /// <param name="col"></param>
        /// <returns> return a list of tasks which value type is List<TaskBL> </returns>
        public List<TaskBL> TurnIntoList(int columnOrdinal, ColumnBL[] col)
        {
            var tasks = new List<TaskBL>();
            Dictionary<int, TaskBL> tas = col[columnOrdinal].getTasksList();

            foreach (KeyValuePair<int, TaskBL> entry in tas)
            {
                TaskBL task = entry.Value;
                tasks.Add(task);
            }
            return tasks;
        }
        /// <summary>
        /// this function will return the user's boards and also the boards he joined
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        internal List<int> GetUserBoards(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                Log.Error("GetUserBoards: Email is null or empty");
                throw new ArgumentException("Email cannot be null or empty");
            }

            List<int> boardIds = new List<int>();

            if (userboards.ContainsKey(email))
            {
                boardIds.AddRange(userboards[email].Select(board => board.BoardId));
            }

            foreach (var boardList in userboards.Values)
            {
                foreach (var board in boardList)
                {
                    if (board.GetMembersList().Contains(email) && !boardIds.Contains(board.BoardId))
                    {
                        boardIds.Add(board.BoardId);
                    }
                }
            }

            Log.Info($"GetUserBoards: Retrieved {boardIds.Count} board(s) for user {email}");
            return boardIds;
        }
        /// <summary>
        /// this will change the assigne to another new email assigne 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskID"></param>
        /// <param name="emailAssignee"></param>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="Exception"></exception>
        internal void AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
        {
            string key = email + "_" + boardName;
            if (!boardsnames.ContainsKey(key))
            {
                Log.Error("Board does not exist for this user");
                throw new InvalidOperationException("Board does not exist for this user");
            }
            if (string.IsNullOrEmpty(emailAssignee)) { throw new Exception("email assignee is null"); }

            this.boardsnames[key].AssignTask(email, boardName, columnOrdinal, taskID, emailAssignee);
        }
        /// <summary>
        ///  this function let's the member leave the board by checking he's is not the owner and then delete's him from the list of members in the boardBl and checks if there's unassigned tasks 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardId"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="Exception"></exception>
        internal void LeaveBoard(string email, int boardId)
        {
            if (string.IsNullOrEmpty(email))
            {
                Log.Error("LeaveBoard: Email is null");
                throw new ArgumentException("email is null");
            }

            if (!boards.ContainsKey(boardId))
            {
                Log.Error($"LeaveBoard: Board {boardId} does not exist");
                throw new ArgumentException("Board does not exist");
            }

            BoardBL board = boards[boardId];

            if (!board.GetMembersList().Contains(email))
            {
                Log.Error($"LeaveBoard: User {email} is not a member of board {boardId}");
                throw new Exception("User is not a member of this board");
            }

            if (board.GetOwner().Equals(email))
            {
                Log.Error($"LeaveBoard: User {email} is the owner of board {boardId} and cannot leave");
                throw new Exception("Board owner cannot leave the board");
            }

            board.LeaveMember(email);

            for (int columnOrdinal = 0; columnOrdinal < 3; columnOrdinal++)
            {
                if (columnOrdinal != 2) 
                {
                    List<TaskBL> columnTasks = board.GetColumn(email, board.getBoardName(), columnOrdinal);
                    foreach (TaskBL task in columnTasks)
                    {
                        if (task.assigne_email == email)
                        {
                            task.assigne_email = null; 
                            Log.Info($"LeaveBoard: Unassigned task {task.Id} from user {email} in board {boardId}");
                        }
                    }
                }
            }

            if (userboards.ContainsKey(email))
            {
                userboards[email].RemoveAll(b => b.BoardId == boardId);
            }

            Log.Info($"LeaveBoard: User {email} successfully left board {boardId}");
        }
        /// <summary>
        ///  This function will transfer ownership from one Owner to another new owner 
        /// </summary>
        /// <param name="currentOwnerEmail"></param>
        /// <param name="newOwnerEmail"></param>
        /// <param name="boardName"></param>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="Exception"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        internal void TransferOwnership(string currentOwnerEmail, string newOwnerEmail, string boardName)
        {
            if (string.IsNullOrEmpty(currentOwnerEmail) || string.IsNullOrEmpty(newOwnerEmail) || string.IsNullOrEmpty(boardName))
            {
                throw new ArgumentException("CurrentOwnerEmail, newOwnerEmail, and boardName cannot be null or empty");
            }

            string key = currentOwnerEmail + "_" + boardName;
            if (!boardsnames.ContainsKey(key))
            {
                throw new Exception("Board doesn't exist or doesn't belong to the current owner");
            }

            BoardBL currentBoard = boardsnames[key];

            if (currentOwnerEmail is null || newOwnerEmail is null || boardName is null)
            {
                throw new ArgumentNullException("One of the given Paramters is null");
            }
            List<BoardBL> boardlist = userboards[currentOwnerEmail];
            foreach (BoardBL board in boardlist)
            {
                Console.WriteLine($"board name is {boardName}");
                if (!boardName.Equals(board.getBoardName()))
                {
                    throw new Exception("board name doesn't match any of the boards");
                }
                //else
                //{
                //    currentBoard = board;
                //}
                if (!boardsnames.ContainsKey(key)) { throw new Exception("board doesn't exists"); }
            }
            Console.WriteLine($"Board is {currentBoard.GetOwner()}");
            if (!currentBoard.GetOwner().Equals(currentOwnerEmail))

            if (!currentBoard.GetOwner().Equals(currentOwnerEmail))

            {
                throw new Exception("Current user is not the owner of the board");
            }

            if (!currentBoard.GetMembersList().Contains(newOwnerEmail))
            {
                throw new Exception("The new owner is not a member of the board");
            }

            currentBoard.SetNewOwner(newOwnerEmail);

            boardsnames.Remove(key);
            boardsnames[newOwnerEmail + "_" + boardName] = currentBoard;

            userboards[currentOwnerEmail].Remove(currentBoard);
            if (!userboards.ContainsKey(newOwnerEmail))
            {
                userboards[newOwnerEmail] = new List<BoardBL>();
            }
            userboards[newOwnerEmail].Add(currentBoard);
        }
        /// <summary>
        /// this function will let the user join another board by it's Id
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardID"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="Exception"></exception>
        internal void joinBoard(string email, int boardID)
        {

            if (email is null)
            {
                throw new ArgumentNullException("email is null");
            }
            string boardname = GetBoardName(boardID);
            if (!boards.ContainsKey(boardID))
            {
                throw new Exception("board doesn't exists");
            }

            BoardBL board = boards[boardID];
            board.AddMember(email);

        }
        /// <summary>
        /// this function will return the board's name
        /// </summary>
        /// <param name="boardId"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        internal string GetBoardName(int boardId)
        {
            BoardBL board = boards[boardId];
            if (board == null)
            {
                throw new ArgumentException("board is null");
            }
            string boardname = board.getBoardName();

            if (boardname == null)
            {
                throw new ArgumentException("boardname is null");
            }
            return boardname;
        }
        /// <summary>
        /// This Function will extract alll the data that are stored in the Data Base and then enter them to Our classes Field's
        /// </summary>
        internal void LoadData()
        {
            BoardController boardController = new BoardController();
            TaskController taskController = new TaskController();
            BoardTasksController boardTasksController = new BoardTasksController();
            BoardMembersController boardMembersController = new BoardMembersController();

            List<BoardDAO> boardsData = boardController.GetAllBoards();

            foreach (var boardData in boardsData)
            {
                BoardBL boardBL = new BoardBL(boardData.BoardId, boardData.BoardName, boardData.Owner);

                boards[boardData.BoardId] = boardBL;

                string key = boardData.Owner + "_" + boardData.BoardName;
                boardsnames[key] = boardBL;

                if (!userboards.ContainsKey(boardData.Owner))
                {
                    userboards[boardData.Owner] = new List<BoardBL>();
                }
                userboards[boardData.Owner].Add(boardBL);


                List<TaskDAO> tasksData = boardTasksController.GetAllTasksBoard(boardData.BoardId);
                foreach (var taskData in tasksData)
                {

                    TaskBL taskBL = new TaskBL(taskData.Tittle, taskData.Desctiption, taskData.DueDate, taskData.Assignee_Email, taskData.ID);
                    boardBL.AddTask(taskBL.assigne_email, taskBL.Title, taskBL.Description, taskBL.DueDate);
                }

                List<string> membersData = boardMembersController.GetMembersByBoardId(boardData.BoardId);
                foreach (var memberEmail in membersData)
                {
                    boardBL.AddMember(memberEmail);
                }
            }

            Log.Info("Data loaded successfully.");
        }
        /// <summary>
        /// this function will delete all data stored in the data base
        /// </summary>
        internal void DeleteData()
        {
            BoardController boardController = new BoardController();
            BoardMembersController boardMembersController = new BoardMembersController();
            BoardTasksController boardTasksController = new BoardTasksController();
            TaskController taskController = new TaskController();
            boardController.DeleteData();
            boardMembersController.DeleteAllMembers();
            boardTasksController.DeleteALLTasks();
            taskController.DeleteALLTasks();

        }
        /// <summary>
        /// checks if the user exists
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public bool UserExists(string email)
        {
            if (!userboards.ContainsKey(email))
                throw new Exception("user doesn't exist");

            return userboards[email] != null;

        }

        /// <summary>
        /// checks if the board exists for the user requested
        /// </summary>
        /// <param name="email"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private bool BoardExists(string email, string name)
        {
            if (!boardsnames.ContainsKey(email + "_" + name))
                throw new Exception("the board does'nt exists for the user");
            return true;
        }

        /// <summary>
        /// gets the requested board by the email 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        private BoardBL GetBoard(string email, string name)
        {
            string key = email + "_" + name;
            if (!boardsnames.ContainsKey(key))
            {
                throw new Exception("board doesn't exists ");
            }
            return boardsnames[key];
        }
        /// <summary>
        /// this function will return the Owner of the Board
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public string GetBoardOwner(string email, string boardName)
        {
            if (string.IsNullOrEmpty(email))
            {
                Log.Error("Email is null or empty");
                throw new ArgumentException("Email is null or empty");
            }
            if (string.IsNullOrEmpty(boardName))
            {
                Log.Error("Board name is null or empty");
                throw new ArgumentException("Board name is null or empty");
            }

            string key = email + "_" + boardName;
            if (!boardsnames.ContainsKey(key))
            {
                Log.Error("Board does not exist for this user");
                throw new InvalidOperationException("Board does not exist for this user");
            }

            BoardBL board = boardsnames[key];
            return board.GetOwner();
        }

        public int GetCurrentId()
        {
            return nextBoardId;
        }
    }
}