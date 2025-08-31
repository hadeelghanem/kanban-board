using IntroSE.Kanban.Backend.BusinessLayer;
using Kanban.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class ColumnService
    {

        private KanbanFacade kanbanFacade;

        public ColumnService(KanbanFacade kanbanFacade)
        {
            this.kanbanFacade = kanbanFacade;
        }

        /// <summary>
        ///  this function calls for the limit column in kanbanFacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="limit"></param>
        /// <returns>return an empty response or error</returns>
        public string LimitColumn(string email, string boardName, int columnOrdinal, int limit)
        {
            try
            {
                kanbanFacade.LimitColumn(email, boardName, columnOrdinal, limit);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }

            catch (Exception e)
            {
                Response s = new Response(e.Message);
                return JsonSerializer.Serialize(s);



            }
        }

        /// <summary>
        ///  this function calls for the Getcolumnlimit in kanbanFacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <returns> return an empty response or error </returns>
        public string GetColumnLimit(string email, string boardName, int columnOrdinal)
        {
            try
            {
                int result = kanbanFacade.GetColumnLimit(email, boardName, columnOrdinal);
                Response response = new Response(null, result);
                return JsonSerializer.Serialize(response);
            }

            catch (Exception e)
            {
                Response s = new Response(e.Message);
                return JsonSerializer.Serialize(s);



            }
        }


        /// <summary>
        /// this function Calls for the GetColumnName in kanbanfacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <returns> return the name of the column or error </returns>
        public string GetColumnName(string email, string boardName, int columnOrdinal)
        {
            Response res;
            try
            {
                string result = kanbanFacade.GetColumnName(email, boardName, columnOrdinal);
                res = new Response(null, result);

            }

            catch (Exception e)
            {
                res = new Response(e.Message);

            }
            return JsonSerializer.Serialize(res);
        }
        /// <summary>
        /// this function calls for the GetColumn in kanbanFacade
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <returns>return the list of task that belong the specific column or error </returns>
        public string GetColumn(string email, string boardName, int columnOrdinal)
        {
            Response res;
            try
            {
                List<TaskBL> result = kanbanFacade.GetColumn(email, boardName, columnOrdinal);
                res = new Response(null, result);
            }
            catch (Exception e)
            {
                res = new Response(e.Message);
            }
            return JsonSerializer.Serialize(res);
        }
        
        public List<TaskBL> GetColumnTasksBL(string  email, string boardName, int columnOrdinal)
        {
            return kanbanFacade.GetColumn(email, boardName, columnOrdinal);
        }
    }
}
