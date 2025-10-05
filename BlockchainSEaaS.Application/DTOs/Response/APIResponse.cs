using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Lending.BLL.Contracts.Response
{
    public class APIResponse
    {
        public HttpStatusCode StatusCode;
        public string Status { get; set; }
        public string Message { get; set; }
        public string[] Errors { get; set; } = Array.Empty<string>();

        public APIResponse()
        {

        }

        public APIResponse(HttpStatusCode statusCode, string status, string message, string[] errors = null)
        {
            StatusCode = statusCode;
            Status = status;
            Message = message;
            Errors = errors ?? Array.Empty<string>();
        }

        public static APIResponse InvalidValidationResponse(ModelStateDictionary modelState)
        {
            return new APIResponse()
            {
                Status = Codes.InvalidInput,
                StatusCode = HttpStatusCode.BadRequest,
                Message = Messages.InValidInput,
                Errors = modelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(x => x != "").ToArray()
            };
        }

    }

    public class APIResponse<T> : APIResponse
    {

        public APIResponse()
        {

        }

        public T Result { get; set; }

        public APIResponse(HttpStatusCode statusCode, string status, string message, T result, string[] errors = null)
            : base(statusCode, status, message, errors)
        {
            Result = result;
        }
    }
}
