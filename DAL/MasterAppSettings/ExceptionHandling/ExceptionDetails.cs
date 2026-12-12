using DAL.MasterAppSettings.ExceptionHandling.CustomExceptions;
using System.Net;

namespace DAL.MasterAppSettings.ExceptionHandling
{
    public class ExceptionDetails
    {
        public int StatusCode { get; set; }
        public string? ErrorMessage { get; set; }

        public ExceptionDetails GetExceptionDetails(Exception ex)
        {
            ErrorMessage = ex.Message;
            if (ex is InvalidOperationException || ex is NullReferenceException)
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.BadRequest);
            }
            else if (ex is RecordAlreadyExistsException || ex is CannotDeleteException)
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.Conflict);
            }
            else
            {
                StatusCode = Convert.ToInt32(HttpStatusCode.InternalServerError);
            }

            return new ExceptionDetails
            {
                StatusCode = StatusCode,
                ErrorMessage = ErrorMessage
            };
        }
    }
}
