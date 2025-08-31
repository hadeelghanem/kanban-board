using IntroSE.Kanban.Backend.BusinessLayer;
using IntroSE.Kanban.Backend.ServiceLayer;
using Kanban.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Text.Json;
using IntroSE.Kanban.Backend.BusinessLayer;
using IntroSE.Kanban.Backend.ServiceLayer;
using System.Data.SQLite;


namespace BackendTests
{
    public class BoardTests
    {
        private KanbanFacade kanbanFacade;
        private BoardService bs;
        private ColumnService cs;
        private TaskService ts;

        internal BoardTests(BoardService bs,KanbanFacade kanban)
        {
            this.kanbanFacade = kanban;
            this.bs = new BoardService(kanbanFacade);
            this.cs = new ColumnService(kanbanFacade);
            this.ts = new TaskService(kanbanFacade);
        }

        public void RunTest()
        {
            CreateBoardTest();
            AddTaskTest();
            UpdateTaskTitleTest();
            UpdateTaskDescriptionTest();
            UpdateTaskDueDateTest();
            AdvanceTaskTest();
            LimitColumnTest();
            DeleteBoardTest();
            TransferOwnershipTest();
            AssignTaskTest();
        }

        public void CreateBoardTest()
        {
            Console.WriteLine("Here");
            String res = bs.CreateBoard("saris@gmail.com", "MyFirstBoard");
            Response returned = JsonSerializer.Deserialize<Response>(res);
            if (!(bool)returned.isError())
            {
                doneTest("create board successfully");
            }
            else
            {
                failedTest("false", returned.ErrorMessage.ToString(), "create board");
            }
        }

        public void AddTaskTest()
        {
            String res = ts.AddTask("saris@gmail.com", "MyFirstBoard", "MyTask", "Description of task", DateTime.Now.AddDays(7));
            Response returned = JsonSerializer.Deserialize<Response>(res);
            if (!(bool)returned.isError())
            {
                doneTest("add task successfully");
            }
            else
            {
                failedTest("false", returned.ErrorMessage.ToString(), "add task");
            }
        }

        public void UpdateTaskTitleTest()
        {
            String res0 = bs.CreateBoard("saris@gmail.com", "MyFirstBoard");
            String res1 = ts.AddTask("saris@gmail.com", "MyFirstBoard", "MyTask", "Description of task", DateTime.Now.AddDays(7));

            String res2 = ts.UpdateTaskTitle("saris@gmail.com", "MyFirstBoard", 0, 1, "Updated Task Title");
            Response returned = JsonSerializer.Deserialize<Response>(res2);
            if (!(bool)returned.isError())
            {
                doneTest("update task title successfully");
            }
            else
            {
                failedTest("false", returned.ErrorMessage.ToString(), "update task title");
            }
        }

        public void UpdateTaskDescriptionTest()
        {
            String res = ts.UpdateTaskDescription("saris@gmail.com", "MyFirstBoard", 0, 1, "Updated Task Description");
            Response returned = JsonSerializer.Deserialize<Response>(res);
            if (!(bool)returned.isError())
            {
                doneTest("update task description successfully");
            }
            else
            {
                failedTest("false", returned.ErrorMessage.ToString(), "update task description");
            }
        }

        public void UpdateTaskDueDateTest()
        {
            String res = ts.UpdateTaskDueDate("saris@gmail.com", "MyFirstBoard", 0, 1, DateTime.Now.AddDays(14));
            Response returned = JsonSerializer.Deserialize<Response>(res);
            if (!(bool)returned.isError())
            {
                doneTest("update task due date successfully");
            }
            else
            {
                failedTest("false", returned.ErrorMessage.ToString(), "update task due date");
            }
        }

        public void AdvanceTaskTest()
        {
            String res = ts.AdvanceTask("saris@gmail.com", "MyFirstBoard", 0, 1);
            Response returned = JsonSerializer.Deserialize<Response>(res);
            if (!(bool)returned.isError())
            {
                doneTest("advance task successfully");
            }
            else
            {
                failedTest("false", returned.ErrorMessage.ToString(), "advance task");
            }
        }

        public void LimitColumnTest()
        {
            String res = cs.LimitColumn("saris@gmail.com", "MyFirstBoard", 0, 5);
            Response returned = JsonSerializer.Deserialize<Response>(res);
            if (!(bool)returned.isError())
            {
                doneTest("limit column successfully");
            }
            else
            {
                failedTest("false", returned.ErrorMessage.ToString(), "limit column");
            }
        }

        public void DeleteBoardTest()
        {
            String res = bs.DeleteBoard("saris@gmail.com", "MyFirstBoard");
            Response returned = JsonSerializer.Deserialize<Response>(res);
            if (!(bool)returned.isError())
            {
                doneTest("delete board successfully");
            }
            else
            {
                failedTest("false", returned.ErrorMessage.ToString(), "delete board");
            }
        }


        public void TransferOwnershipTest()
        {
            String res = bs.CreateBoard("oldowner@gmail.com", "OwnershipTestBoard");
            String changeRes = bs.TransferOwnership("oldowner@gmail.com", "newowner@gmail.com", "OwnershipTestBoard");
            Response returned = JsonSerializer.Deserialize<Response>(changeRes);
            if (!(bool)returned.isError())
            {
                String ownerRes = bs.GetBoardOwner("newowner@gmail.com", "OwnershipTestBoard");
                Response ownerReturned = JsonSerializer.Deserialize<Response>(ownerRes);
                if (!(bool)ownerReturned.isError() && ownerReturned.ReturnValue.ToString() == "newowner@gmail.com")
                {
                    doneTest("set new owner successfully");
                }
                else
                {
                    failedTest("newowner@gmail.com", ownerReturned.ReturnValue?.ToString() ?? ownerReturned.ErrorMessage, "set new owner");
                }
            }
            else
            {
                failedTest("successful ownership change", returned.ErrorMessage, "set new owner");
            }
        }



        public void AssignTaskTest()
        {
            String res = bs.CreateBoard("assign@gmail.com", "AssignTestBoard");
            bs.JoinBoard("assignee@gmail.com", 3);
            String taskRes = ts.AddTask("assign@gmail.com", "AssignTestBoard", "AssignTask", "Task to assign", DateTime.Now.AddDays(7));
            String assignRes = ts.AssignTask("assign@gmail.com", "AssignTestBoard", 0, 1, "assignee@gmail.com");
            Response returned = JsonSerializer.Deserialize<Response>(assignRes);
            if (!(bool)returned.isError())
            {
                doneTest("assign task successfully");
            }
            else
            {
                failedTest("successful task assignment", returned.ErrorMessage, "assign task");
            }
        }

        public void TableExists()
        {
            using (var connection = new SQLiteConnection("Data Source=C:\\Users\\mohamad\\source\\repos\\kanban-2024-2024-32\\Backend\\kanban.db;Version=3;"))
            {
                connection.Open();
                string query = "SELECT name FROM sqlite_master WHERE type='table' AND name='Boards';";
                var command = new SQLiteCommand(query, connection);
                var result = command.ExecuteScalar();
                if (result != null)
                {
                    Console.WriteLine("Table 'Boards' exists.");
                }
                else
                {
                    Console.WriteLine("Table 'Boards' does not exist.");
                }
            }
        }

        public void CreateBoardTestInDB()
        {
            using (var connection = new SQLiteConnection("Data Source=C:\\Users\\mohamad\\source\\repos\\kanban-2024-2024-32\\Backend\\kanban.db;Version=3;"))
            {
                connection.Open();
                string query = "INSERT INTO Boards (Name, Owner) VALUES ('TestBoard', 'testuser@gmail.com');";
                var command = new SQLiteCommand(query, connection);
                int result = command.ExecuteNonQuery();
                if (result > 0)
                {
                    Console.WriteLine("Board created successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to create board.");
                }
            }
        }
        public void AddTaskToBoardTest()
        {
            using (var connection = new SQLiteConnection("Data Source=C:\\Users\\mohamad\\source\\repos\\kanban-2024-2024-32\\Backend\\kanban.db;Version=3;"))
            {
                connection.Open();
                // Assuming the Tasks table has columns: Id, Title, Description, DueDate, BoardId
                // And a Board with Id 1 exists
                string query = "INSERT INTO Tasks (Title, Description, DueDate, BoardId) VALUES ('TestTask', 'Description of test task', '2024-07-15', 1);";
                var command = new SQLiteCommand(query, connection);
                int result = command.ExecuteNonQuery();
                if (result > 0)
                {
                    Console.WriteLine("Task added to board successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to add task to board.");
                }
            }
        }


        private void doneTest(string method)
        {
            Console.WriteLine("TEST PASSED - " + method);
        }

        private void failedTest(string expected, string actual, string method)
        {
            Console.WriteLine("TEST FAILED - " + method + " - EXPECTED: " + expected + " - ACTUAL: " + actual);
        }
    }
}
