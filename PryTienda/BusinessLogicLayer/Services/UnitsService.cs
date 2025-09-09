using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PryTienda.BusinessLogicLayer.Interfaces;
using PryTienda.BusinessLogicLayer.Models;

namespace PryTienda.BusinessLogicLayer.Services
{
    public class UnitsService : IUnitsService // plural
    {
        private readonly string _apiBaseUrl;
        private readonly string _apiUnitsEndpoint;
        private readonly string _apiUnitsBatchEndpoint;

        public UnitsService()
        {
            _apiBaseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
            _apiUnitsEndpoint = ConfigurationManager.AppSettings["ApiUnitsEndpoint"];
            _apiUnitsBatchEndpoint = ConfigurationManager.AppSettings["ApiUnitsBatchEndpoint"];
        }

        public async Task<List<Unit>> GetAllUnitsAsync()
        {
            using (var client = CreateHttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(_apiUnitsEndpoint);

                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Error al obtener unidades: {response.StatusCode} - {errorContent}");
                }

                string responseContent = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<UnitApiResponse>(responseContent);

                if (!apiResponse.Success)
                {
                    throw new Exception($"Error en la respuesta de la API: {apiResponse.Message}");
                }

                return apiResponse.Data;
            }
        }

        // 🔹 Nuevo método para enviar unidades en batch
        public async Task<UnitBatchApiResponse> InsertUnitsBatchAsync(List<UnitBatch> unitsBatch)
        {
            using (var client = CreateHttpClient())
            {
                string jsonContent = JsonConvert.SerializeObject(unitsBatch);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(_apiUnitsBatchEndpoint, content);

                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Error al insertar batch de unidades: {response.StatusCode} - {errorContent}");
                }

                string responseContent = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<UnitBatchApiResponse>(responseContent);

                if (!apiResponse.Success)
                {
                    throw new Exception($"Error en la respuesta de la API: {apiResponse.Message}");
                }

                return apiResponse;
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
