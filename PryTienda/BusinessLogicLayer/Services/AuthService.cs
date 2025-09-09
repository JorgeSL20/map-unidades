using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using PryTienda.BusinessLogicLayer.Interfaces;
using PryTienda.BusinessLogicLayer.Models;

namespace PryTienda.BusinessLogicLayer.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;
        private readonly string _apiLoginEndpoint;

        public AuthService()
        {
            _apiBaseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
            _apiLoginEndpoint = ConfigurationManager.AppSettings["ApiLoginEndpoint"];

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(_apiBaseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<LoginModels.LoginResponse> LoginAsync(LoginModels.LoginRequest loginData)
        {
            string json = JsonConvert.SerializeObject(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync(_apiLoginEndpoint, content);

            if (!response.IsSuccessStatusCode)
            {
                string errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error en login: {response.StatusCode} - {errorContent}");
            }

            string responseContent = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<LoginModels.LoginResponse>(responseContent);
        }

        public void SetAuthToken(string token)
        {
            AppSession.AuthToken = token;
        }

        public string GetAuthToken()
        {
            return AppSession.AuthToken;
        }

        public void ClearAuthToken()
        {
            AppSession.AuthToken = null;
        }
    }
}