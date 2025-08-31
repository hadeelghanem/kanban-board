using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer;
using System;

namespace BackendTests
{
    public class ColunmTests 
    {
        private ColumnBL backlogColumn;
        private ColumnBL inProgressColumn;
        private ColumnBL doneColumn;
        private string email = "test@example.com";
        private string boardName = "Test Board";

        internal ColunmTests()
        {
            backlogColumn = new ColumnBL(0,"backlog", 0);
            inProgressColumn = new ColumnBL(0,"in progress", 1);
            doneColumn = new ColumnBL(0,"done", 2);
        }

        public void RunTests()
        {
            //TestGetColumnName();
            //TestLimitColumn();
            //TestGetColumnLimit();
              TestAddTask();
            //TestRemoveTask();
            //TestRemoveTask();
            //TestUpdateTaskTitle();
            //TestUpdateTaskDescription();
            //TestUpdateTaskDueDate();
            //TestGetTask();  // Added test for getTask method
        }

        private void TestGetColumnName()
        {

            if (backlogColumn.GetColumnName(0) == "backlog" &&
                inProgressColumn.GetColumnName(1) == "in progress" &&
                doneColumn.GetColumnName(2) == "done")
            {
                Console.WriteLine("TEST PASSED: GetColumnName test passed.");
            }
            else
            {
                Console.WriteLine("TEST FAILED: GetColumnName test failed.");
            }
        }

        private void TestLimitColumn()
        {

            backlogColumn.LimitColumn(email, boardName, 0, 5);
            inProgressColumn.LimitColumn(email, boardName, 1, 3);
            doneColumn.LimitColumn(email, boardName, 2, 10);

            if (backlogColumn.GetColumnLimit(email, boardName, 0) == 5 &&
                inProgressColumn.GetColumnLimit(email, boardName, 1) == 3 &&
                doneColumn.GetColumnLimit(email, boardName, 2) == 10)
            {
                Console.WriteLine("TEST PASSED: LimitColumn test passed.");
            }
            else
            {
                Console.WriteLine("TEST FAILED: LimitColumn test failed.");
            }
        }

        private void TestGetColumnLimit()
        {
            Console.WriteLine("limit 1: "+backlogColumn.GetColumnLimit(email, boardName, 0));
            Console.WriteLine("limit 2: "+inProgressColumn.GetColumnLimit(email, boardName, 1));
            Console.WriteLine("limit 3: "+inProgressColumn.GetColumnLimit(email, boardName, 1));

            if (backlogColumn.GetColumnLimit(email, boardName, 0) == 5 &&
                inProgressColumn.GetColumnLimit(email, boardName, 1) == 3 &&
                doneColumn.GetColumnLimit(email, boardName, 2) == 10)
            {
                Console.WriteLine("TEST PASSED: GetColumnLimit test passed.");
            }
            else
            {
                Console.WriteLine("TEST FAILED: GetColumnLimit test failed.");
            }
        }


        private void TestAddTask()
        {

            TaskBL task1 = new TaskBL("Task 1", "Description 1", DateTime.Now.AddDays(7),email, 0);
            TaskBL task2 = new TaskBL("Task 2", "Description 2", DateTime.Now.AddDays(14),email, 1);
            TaskBL task3 = new TaskBL("Task 3", "Description 3", DateTime.Now.AddDays(21),email, 2);

            try
            {
                backlogColumn.AddTask(task1);
                backlogColumn.AddTask(task2);
                backlogColumn.AddTask(task3);
                TaskBL task4 = new TaskBL("Task 4", "Description 4", DateTime.Now.AddDays(28),email, 3);
                TaskBL task5 = new TaskBL("Task 5", "Description 5", DateTime.Now.AddDays(35),email, 4);

                inProgressColumn.AddTask(task4);
                inProgressColumn.AddTask(task5);

                TaskBL task6 = new TaskBL("Task 6", "Description 6", DateTime.Now.AddDays(42),email, 5);

                doneColumn.AddTask(task6);

                Console.WriteLine("TEST PASSED: AddTask test passed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("TEST FAILED: AddTask test failed: " + ex.Message);
            }
        }

        private void TestRemoveTask()
        {

            TaskBL task1 = new TaskBL("Task 1", "Description 1", DateTime.Now.AddDays(7),email, 7);
            TaskBL task2 = new TaskBL("Task 2", "Description 2", DateTime.Now.AddDays(14),email, 8);

            try
            {
                backlogColumn.AddTask(task1);
                backlogColumn.AddTask(task2);

                int task1Id = task1.Id;
                int task2Id = task2.Id;

                // Attempt to remove a task
                backlogColumn.RemoveTask(task1Id);

                // Verify task is removed
                try
                {
                    backlogColumn.getTask(task1Id);
                    Console.WriteLine("TEST FAILED: RemoveTask test failed: Task 1 was not removed.");
                }
                catch (Exception)
                {
                    Console.WriteLine("TEST PASSED: RemoveTask test passed: Task 1 was successfully removed.");
                }

                // Verify task 2 is still there
                try
                {
                    backlogColumn.getTask(task2Id);
                    Console.WriteLine("TEST PASSED: RemoveTask test passed: Task 2 is still present.");
                }
                catch (Exception)
                {
                    Console.WriteLine("TEST FAILED: RemoveTask test failed: Task 2 was incorrectly removed.");
                }

                // Attempt to remove a non-existing task
                try
                {
                    backlogColumn.RemoveTask(999); // Assuming 999 is not a valid task ID
                    Console.WriteLine("TEST FAILED: RemoveTask test failed: Exception not thrown for non-existing task.");
                }
                catch (Exception)
                {
                    Console.WriteLine("TEST PASSED: RemoveTask test passed: Exception thrown for non-existing task.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("TEST FAILED: RemoveTask test failed: " + ex.Message);
            }
        }

        private void TestUpdateTaskTitle()
        {
            TaskBL task = new TaskBL("Original Title", "Description", DateTime.Now.AddDays(7),email, 9);
            backlogColumn.AddTask(task);
            int taskId = task.Id;

            backlogColumn.UpdateTaskTitle(taskId, "Updated Title");

            try
            {
                TaskBL updatedTask = (TaskBL)backlogColumn.getTask(taskId);
                if (updatedTask.Title == "Updated Title")
                {
                    Console.WriteLine("TEST PASSED: UpdateTaskTitle test passed.");
                }
                else
                {
                    Console.WriteLine("TEST FAILED: UpdateTaskTitle test failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("TEST FAILED: UpdateTaskTitle test failed: " + ex.Message);
            }
        }

        private void TestUpdateTaskDescription()
        {
            TaskBL task = new TaskBL("Title", "Original Description", DateTime.Now.AddDays(7), email, 10);
            backlogColumn.AddTask(task);
            int taskId = task.Id;

            backlogColumn.UpdateTaskDescription(0, taskId, "Updated Description");

            try
            {
                TaskBL updatedTask = (TaskBL)backlogColumn.getTask(taskId);
                if (updatedTask.Description == "Updated Description")
                {
                    Console.WriteLine("TEST PASSED: UpdateTaskDescription test passed.");
                }
                else
                {
                    Console.WriteLine("TEST FAILED: UpdateTaskDescription test failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("TEST FAILED: UpdateTaskDescription test failed: " + ex.Message);
            }
        }

        private void TestUpdateTaskDueDate()
        {
            TaskBL task = new TaskBL("Title", "Description", DateTime.Now.AddDays(7),email, 11);
            backlogColumn.LimitColumn("test@example.com", "Test Board", 0, 10);
            backlogColumn.AddTask(task);
            int taskId = task.Id;

            DateTime newDueDate = DateTime.Now.AddDays(14);
            backlogColumn.UpdateTaskDueDate(taskId, newDueDate);

            try
            {
                TaskBL updatedTask = (TaskBL)backlogColumn.getTask(taskId);
                if (updatedTask.DueDate == newDueDate)
                {
                    Console.WriteLine("TEST PASSED: UpdateTaskDueDate test passed.");
                }
                else
                {
                    Console.WriteLine("TEST FAILED: UpdateTaskDueDate test failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("TEST FAILED: UpdateTaskDueDate test failed: " + ex.Message);
            }
        }


        private void TestGetTask()
        {
            TaskBL task = new TaskBL("Task 1", "Description 1", DateTime.Now.AddDays(7),email, 12);
            backlogColumn.AddTask(task);
            int taskId = task.Id;

            try
            {
                TaskBL retrievedTask = (TaskBL)backlogColumn.getTask(taskId);

                if (retrievedTask.Title == "Task 1" &&
                    retrievedTask.Description == "Description 1" &&
                    retrievedTask.DueDate == task.DueDate)
                {
                    Console.WriteLine("TEST PASSED: GetTask test passed.");
                }
                else
                {
                    Console.WriteLine("TEST FAILED: GetTask test failed. Task details do not match.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("TEST FAILED: GetTask test failed: " + ex.Message);
            }

            try
            {
                backlogColumn.getTask(999);
                Console.WriteLine("TEST FAILED: GetTask test failed: Exception not thrown for non-existing task.");
            }
            catch (Exception)
            {
                Console.WriteLine("TEST PASSED: GetTask test passed: Exception thrown for non-existing task.");
            }
        }
    }

}
