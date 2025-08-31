using System;
using System.Collections.Generic;
using IntroSE.Kanban.Backend.BusinessLayer;
using IntroSE.Kanban.Backend.ServiceLayer;
using System.Text.Json;
using Kanban.ServiceLayer;

namespace BackendTests
{
    internal class TaskTests
    {
        private TaskService taskService;
        private BoardService boardService;
        private KanbanFacade kanbanFacade1;
        private TaskBL taskBL;
       
        private string email = "test@example.com";
        private string boardName = "TestBoard";

        public TaskTests(KanbanFacade kanbanFacade)
        {
            kanbanFacade1 = kanbanFacade;
            taskService = new TaskService(kanbanFacade);
            boardService = new BoardService(kanbanFacade);
        }

        public void RunTests()
        {
            CreateTestBoard();
            //TestAddTask();
            //TestUpdateTaskTitle();
            //TestUpdateTaskDescription();
            //TestUpdateTaskDueDate();
            //TestAdvanceTask();
            TestAssignTask();
            //TestAdvanceDB();
            //TestRemoveTaskDB();
            //TestAddTaskToDB();
        }


        private void CreateTestBoard()
        {
            try
            {
                boardService.CreateBoard(email, boardName);
                Console.WriteLine("TEST PASSED: Test board created successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TEST FAILED: Failed to create test board. Error: {ex.Message}");
            }
        }

        private void TestAddTask()
        {
            try
            {
                string result = taskService.AddTask(email, boardName, "Test Task", "Task Description", DateTime.Now.AddDays(7));
                Response response = JsonSerializer.Deserialize<Response>(result);

                if (!response.isError())
                {
                    Console.WriteLine("TEST PASSED: AddTask test passed.");
                }
                else
                {
                    Console.WriteLine($"TEST FAILED: AddTask test failed. Error: {response.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TEST FAILED: AddTask test failed. Exception: {ex.Message}");
            }
        }

        private void TestUpdateTaskTitle()
        {
            try
            {
                string result = taskService.UpdateTaskTitle(email, boardName, 0, 0, "Updated Title");
                Response response = JsonSerializer.Deserialize<Response>(result);

                if (!response.isError())
                {
                    Console.WriteLine("TEST PASSED: UpdateTaskTitle test passed.");
                }
                else
                {
                    Console.WriteLine($"TEST FAILED: UpdateTaskTitle test failed. Error: {response.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TEST FAILED: UpdateTaskTitle test failed. Exception: {ex.Message}");
            }
        }

        private void TestUpdateTaskDescription()
        {
            try
            {
                string result = taskService.UpdateTaskDescription(email, boardName, 0, 0, "Updated Description");
                Response response = JsonSerializer.Deserialize<Response>(result);

                if (!response.isError())
                {
                    Console.WriteLine("TEST PASSED: UpdateTaskDescription test passed.");
                }
                else
                {
                    Console.WriteLine($"TEST FAILED: UpdateTaskDescription test failed. Error: {response.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TEST FAILED: UpdateTaskDescription test failed. Exception: {ex.Message}");
            }
        }

        private void TestUpdateTaskDueDate()
        {
            try
            {
                string result = taskService.UpdateTaskDueDate(email, boardName, 0, 0, DateTime.Now.AddDays(14));
                Response response = JsonSerializer.Deserialize<Response>(result);

                if (!response.isError())
                {
                    Console.WriteLine("TEST PASSED: UpdateTaskDueDate test passed.");
                }
                else
                {
                    Console.WriteLine($"TEST FAILED: UpdateTaskDueDate test failed. Error: {response.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TEST FAILED: UpdateTaskDueDate test failed. Exception: {ex.Message}");
            }
        }

        private void TestAdvanceTask()
        {
            try
            {
                string result = taskService.AdvanceTask(email, boardName, 0, 0);
                Response response = JsonSerializer.Deserialize<Response>(result);

                if (!response.isError())
                {
                    Console.WriteLine("TEST PASSED: AdvanceTask test passed.");
                }
                else
                {
                    Console.WriteLine($"TEST FAILED: AdvanceTask test failed. Error: {response.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TEST FAILED: AdvanceTask test failed. Exception: {ex.Message}");
            }
        }

        private void TestAssignTask()
        {
           

            try
            {
             
                
                boardService.JoinBoard("assignee@example.com", 1);
                taskService.AddTask(email, boardName, "title", "This is for the assign task test", DateTime.Today.AddDays(3));
                string result = taskService.AssignTask(email, boardName, 0, 0, "assignee@example.com");
                Response response = JsonSerializer.Deserialize<Response>(result);
               

                if (!response.isError())
                {
                    Console.WriteLine("TEST PASSED: AssignTask test passed.");
                }
                else
                {
                    Console.WriteLine($"TEST FAILED: AssignTask test failed. Error: {response.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TEST FAILED: AssignTask test failed. Exception: {ex.Message}");
            }
        }

        private void TestAdvanceDB()
        {
            try
            {
                string addResult = taskService.AddTask(email, boardName, "Task to Advance", "This task will be advanced", DateTime.Now.AddDays(7));
                Response addResponse = JsonSerializer.Deserialize<Response>(addResult);
                if (addResponse.isError())
                {
                    throw new Exception($"Failed to add task: {addResponse.ErrorMessage}");
                }

                //advance the task 
                int taskId = 0; //assume it's the first task
                int initialColumn = 0;
                TaskBL task = new TaskBL("Task to Advance", "This task will be advanced", DateTime.Now.AddDays(7), email, taskId);
                task.AdvanceDB(initialColumn, taskId);
                
                if (task.taskDAO.ColumnOrdinal == initialColumn + 1)
                {
                    Console.WriteLine("TEST PASSED: AdvanceDB test passed.");
                }
                else
                {
                    Console.WriteLine("TEST FAILED: AdvanceDB test failed. Column ordinal did not change as expected.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TEST FAILED: AdvanceDB test failed. Exception: {ex.Message}");
            }
        }

        private void TestRemoveTaskDB()
        {
            try
            {
                string addResult = taskService.AddTask(email, boardName, "Task to Remove", "This task will be removed", DateTime.Now.AddDays(7));
                Response addResponse = JsonSerializer.Deserialize<Response>(addResult);
                if (addResponse.isError())
                {
                    throw new Exception($"Failed to add task: {addResponse.ErrorMessage}");
                }

                //remove the task
                int taskId = 0; //assume it's the first task
                TaskBL task = new TaskBL("Task to Remove", "This task will be removed", DateTime.Now.AddDays(7), email, taskId);
                task.RemoveTaskDB();

                Console.WriteLine("TEST PASSED: RemoveTaskDB test passed. (Note: Actual database state cannot be verified in this test)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TEST FAILED: RemoveTaskDB test failed. Exception: {ex.Message}");
            }
        }

        private void TestAddTaskToDB()
        {
            try
            {
                string taskTitle = "New Task";
                string taskDescription = "This is a new task added directly to the database";
                DateTime dueDate = DateTime.Now.AddDays(7);
                int taskId = 0; //assume it's the first task

                TaskBL task = new TaskBL(taskTitle, taskDescription, dueDate, email, taskId);
                task.AddTaskToDB();

                Console.WriteLine("TEST PASSED: AddTaskToDB test passed. (Note: Actual database state cannot be verified in this test)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TEST FAILED: AddTaskToDB test failed. Exception: {ex.Message}");
            }
        }
    }
}