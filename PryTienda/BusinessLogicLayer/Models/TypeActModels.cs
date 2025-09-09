using Newtonsoft.Json;

namespace PryTienda.BusinessLogicLayer.Models
{
    public class TypeAct
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}