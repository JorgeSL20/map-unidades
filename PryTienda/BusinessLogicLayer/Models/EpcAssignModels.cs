using Newtonsoft.Json;

namespace PryTienda.BusinessLogicLayer.Models
{
    public class EpcAssign
    {
        [JsonProperty("epc")]
        public string Epc { get; set; }

        [JsonProperty("economicNumber")]
        public string EconomicNumber { get; set; }
    }
}