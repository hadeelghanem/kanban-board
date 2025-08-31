
using System;
using IntroSE.Kanban.Backend.ServiceLayer;
using System.Reflection;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http.Json;
using Kanban.ServiceLayer;
using static System.Net.Mime.MediaTypeNames;
using BackendTests;
using DotLiquid;
using IntroSE.Kanban.Backend.BusinessLayer;
using System.Security.Cryptography.X509Certificates;
using IntroSE.Kanban.Backend.DataAccessLayer;
using DotLiquid.Tags;

namespace backendTests
{

    class Program
    {

      public static void Main(string[] args)
        {
            //06/07/2024

            KanbanFacade KF = new KanbanFacade();
            UserService us = new UserService(KF);
            BoardService bs = new BoardService(KF);
            //TaskService ts = new TaskService(KF);
            //ColumnService col = new ColumnService(KF);
       
          
            us.Register("Saris12@gmail.com", "Saris123");
            us.Register("assignee@example.com", "Assignee123");
            // us.Logout("Saris12@gmail.com");
            // us.Login("Saris12@gmail.com", "Saris123");
             bs.CreateBoard("Saris12@gmail.com", "board1s");
            bs.CreateBoard("Saris12@gmail.com", "board2");
            bs.CreateBoard("Saris12@gmail.com", "board5");
            bs.CreateBoard("Saris12@gmail.com", "board4");
            bs.CreateBoard("Saris12@gmail.com", "board323");
            bs.CreateBoard("Saris12@gmail.com", "board323e");
            bs.CreateBoard("Saris12@gmail.com", "board4qweq");
            bs.CreateBoard("Saris12@gmail.com", "boardqwqweqw4");

            string owner = bs.GetBoardOwner("Saris12@gmail.com", "board1s");
            Console.WriteLine(owner);
            bs.TransferOwnership("Saris12@gmail.com", "assignee@example.com", "board1s");
            string newOwner = bs.GetBoardOwner("Saris12@gmail.com", "board1s");
            Console.WriteLine(newOwner);

       Console.WriteLine(bs.CreateBoard("asda", "Adasdc"));
            Console.WriteLine(bs.CreateBoard("Saris12@gmail.com", "board1s"));
            //TaskTests tests = new TaskTests(KF);
            //tests.RunTests();
            string boardIds = bs.GetUserBoards("Saris12@gmail.com");
            Console.WriteLine(boardIds);
            //BoardTests tests = new BoardTests(bs,KF);
            //tests.RunTest();


            // TaskTests tests = new TaskTests(ts);
            // tests.runTESTS();

            
        
            Console.WriteLine("s");


    
        }

    }
}           

        