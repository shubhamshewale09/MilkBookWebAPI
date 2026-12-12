namespace DAL.MasterAppSettings.ExceptionHandling.CustomExceptions
{
    public class CannotDeleteException : Exception
    {
        public CannotDeleteException() : base() { }

        public CannotDeleteException(string message) : base(message) { }

        public CannotDeleteException(string message, Exception inner) : base(message, inner) { }
    }
}
