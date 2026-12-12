namespace Model.Authentication
{
    public class AppSettings
    {
        public string Secret { get; set; }
        public string BaseUrl { get; set; }

        public AppSettings()
        {
            Secret = string.Empty;
            BaseUrl = string.Empty;
        }
    }
}
