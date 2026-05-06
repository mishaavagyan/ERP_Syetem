using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Buisness.Models.ResponseModels
{
    public class ResponseModelWithBody<T>
    {
        public string Message { get; set; } = string.Empty;
        public T ?Body { get; set; }
        public HttpStatusCode StatusCode { get; set; }
            
    }
}
