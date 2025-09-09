using System.Threading.Tasks;
using PryTienda.BusinessLogicLayer.Models;

namespace PryTienda.BusinessLogicLayer.Interfaces
{
    public interface IAuthService  // Cambiar de internal a public
    {
        Task<LoginModels.LoginResponse> LoginAsync(LoginModels.LoginRequest loginData);
        void SetAuthToken(string token);
        string GetAuthToken();
        void ClearAuthToken();
    }
}