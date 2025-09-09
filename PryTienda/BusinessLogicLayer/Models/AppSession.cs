using PryTienda.BusinessLogicLayer.Models;

namespace PryTienda.BusinessLogicLayer.Models
{
    public static class AppSession
    {
        public static string AuthToken { get; set; }
        public static LoginModels.UserData CurrentUser { get; set; }
    }
}