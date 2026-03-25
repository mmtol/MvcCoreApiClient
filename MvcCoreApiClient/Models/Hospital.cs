using Newtonsoft.Json;

namespace MvcCoreApiClient.Models
{
    public class Hospital
    {
        [JsonProperty]
        public int IdHospital { get; set; }

        [JsonProperty]
        public string Nombre { get; set; }

        [JsonProperty]
        public string Direccion { get; set; }

        [JsonProperty]
        public string Telefono { get; set; }

        [JsonProperty]
        public int Camas { get; set; }
    }
}
