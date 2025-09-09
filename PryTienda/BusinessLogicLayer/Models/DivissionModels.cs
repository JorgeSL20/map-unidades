using Newtonsoft.Json;

namespace PryTienda.BusinessLogicLayer.Models
{
    public class Divission
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}