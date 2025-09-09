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
    public class BrandService : IBrandService
    {
        private readonly string _apiBaseUrl;
        private readonly string _apiBrandEndpoint;

        public BrandService()
        {
            _apiBaseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
            _apiBrandEndpoint = ConfigurationManager.AppSettings["ApiBrandEndpoint"];
        }

        public async Task<List<Brand>> GetAllBrandsAsync()
        {
            using (var client = CreateHttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(_apiBrandEndpoint);

                if (!response.IsSuccessStatusCode)
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Error al obtener marcas: {response.StatusCode} - {errorContent}");
                }

                string responseContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Brand>>(responseContent);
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