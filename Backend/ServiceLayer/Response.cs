using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanban.ServiceLayer
{
    public class Response
    {
        public string? ErrorMessage { get; set; }
        public object? ReturnValue { get; set; }
        public bool isError() { return ErrorMessage != null; }
        public Response()
        {
            ReturnValue = null;
            ErrorMessage = null;
        }
        public Response(string errorMessage)
        {
            ErrorMessage = errorMessage;
            ReturnValue = null;
        }


        public Response(string errorMessage, object returnValue)
        {
            ErrorMessage = errorMessage;
            ReturnValue = returnValue;
        }

    }
    }
