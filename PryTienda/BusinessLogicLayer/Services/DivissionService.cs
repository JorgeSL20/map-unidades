using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PryTienda.BusinessLogicLayer.Interfaces;
using PryTienda.BusinessLogicLayer.Models;

namespace PryTienda.BusinessLogicLayer.Services
{
    public class DivissionService : IDivissionService
    {
        private readonly string _apiBaseUrl;
        private readonly string _apiDivisionEndpoint;

        public DivissionService()
        {
            _apiBaseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
            _apiDivisionEndpoint = ConfigurationManager.AppSettings["ApiDivissionEndpoint"];
        }

        public async Task<List<Divission>> GetAllDivissionsAsync() // Cambiado a "Divissions" con doble "s"
        {
            using (var client = CreateHttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(_apiDivisionEndpoint);

                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Error al obtener divisiones: {response.StatusCode} - {errorContent}");
                }

                string responseContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Divission>>(responseContent);
            }
        }

        private HttpClient CreateHttpClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri(_apiBaseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };

            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

            if (!string.IsNullOrEmpty(AppSession.AuthToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", AppSession.AuthToken);
            }

            return client;
        }
    }
}