namespace DAL.MasterAppSettings.ExceptionHandling
{
    /// <summary>
    /// Stored procedures raise business errors as RAISERROR('Prefix : message').
    /// Those are converted to InvalidOperationException (-> HTTP 400 in ExceptionDetails) with the prefix removed.
    /// Any other exception is returned unchanged.
    /// </summary>
    public static class SqlErrorMessageHandler
    {
        private static readonly string[] Prefixes = { "Already exists :", "Not Found :", "Validation :" };

        public static Exception Translate(Exception ex)
        {
            foreach (var prefix in Prefixes)
            {
                if (ex.Message.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    return new InvalidOperationException(ex.Message.Substring(prefix.Length).Trim());
                }
            }
            return ex;
        }
    }
}
