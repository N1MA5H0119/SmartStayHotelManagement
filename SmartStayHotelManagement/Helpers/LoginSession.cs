namespace SmartStayHotelManagement.Helpers
{
    public static class LoginSession
    {
        public static int userId { get; set; }
        public static string username { get; set; } = string.Empty;
        public static string name { get; set; } = string.Empty;
        public static string role { get; set; } = string.Empty;

        public static void Clear()
        {
            userId = 0;
            username = string.Empty;
            name = string.Empty;
            role = string.Empty;
        }
    }
}
