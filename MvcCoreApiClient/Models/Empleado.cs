using Newtonsoft.Json;

namespace MvcCoreApiClient.Models
{
    public class Empleado
    {
        [JsonProperty]
        public int IdEmpleado { get; set; }

        [JsonProperty]
        public string Apellido { get; set; }

        [JsonProperty]
        public string Oficio { get; set; }

        [JsonProperty]
        public string Salario { get; set; }

        [JsonProperty]
        public int Departamento { get; set; }
    }
}
