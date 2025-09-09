using Newtonsoft.Json;
using System.Collections.Generic;

namespace PryTienda.BusinessLogicLayer.Models
{
    public class Unit
    {
        [JsonProperty("ID")]
        public int Id { get; set; }

        [JsonProperty("No. ECONOMICO (ID)")]
        public string EconomicNumber { get; set; }

        [JsonProperty("EMPRESA")]
        public string Company { get; set; }

        [JsonProperty("MARCA")]
        public string Brand { get; set; }

        [JsonProperty("MODELO")]
        public string Model { get; set; }

        [JsonProperty("TIPO")]
        public string Type { get; set; }

        [JsonProperty("DIVISION")]
        public string Division { get; set; }

        [JsonProperty("AÑO")]
        public int Year { get; set; }

        [JsonProperty("No. SERIE")]
        public string SerialNumber { get; set; }

        [JsonProperty("BASE")]
        public string Base { get; set; }

        [JsonProperty("ESTATUS")]
        public string Status { get; set; }

        [JsonProperty("RFID")]
        public string Rfid { get; set; }

        [JsonProperty("MOVIMIENTO")]
        public string Movement { get; set; }
    }

    public class UnitApiResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public List<Unit> Data { get; set; }
    }
}