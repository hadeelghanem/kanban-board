using IntroSE.Kanban.Backend.BusinessLayer;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using log4net.Config;
using System.IO;
using Kanban.ServiceLayer;
using System.Text.Json;

namespace IntroSE.Kanban.Backend.ServiceLayer
{

    public class ServiceFactory
    {
       public UserService us;
       private KanbanFacade kf;
       public BoardService BS;
       public TaskService TS;
       public ColumnService CS;
       private UserFacade uf;
       public BoardFacade bf;
        private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);



        public ServiceFactory()
        {
            kf = new KanbanFacade();
            us = new UserService(kf);
            BS = new BoardService(kf);
            TS = new TaskService(kf);
            CS = new ColumnService(kf);
            bf = new BoardFacade();
            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));


}
        /// <summary>
        ///  this function will load the data that are stored in our DataBase and then add them to our fields in our classes
        /// </summary>
        /// <returns>return an empty response unless an error occurred</returns>
        public string LoadData()
        {
            Response res;
            try
            {

                kf.LoadData();
                res = new Response(null, null);

            }
            catch (Exception e)
            {
                Log.Info("catch the exception");
                res = new Response(e.Message);
              


            }
            return JsonSerializer.Serialize(res);
        }
        /// <summary>
        ///  This function will delete the data that are stored in our DataBase 
        /// </summary>
        /// <returns>return an empty response unless an error occurred</returns>
        public string DeleteData()
        {
            Response res;
            try
            {

                kf.DeleteData();
                res = new Response(null, null);

            }
            catch (Exception e)
            {
                Log.Info("catch the exception");
                res = new Response(e.Message);



            }
            return JsonSerializer.Serialize(res);
        }
    }
    }

