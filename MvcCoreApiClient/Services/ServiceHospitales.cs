using MvcCoreApiClient.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace MvcCoreApiClient.Services
{
    public class ServiceHospitales
    {
        private string url;

        //necesitamos indicar el tipo de datos que vamos a leer
        private MediaTypeWithQualityHeaderValue header;

        public ServiceHospitales(IConfiguration conf)
        {
            url = conf.GetValue<string>("ApiUrls:ApiHospitales");
            header = new MediaTypeWithQualityHeaderValue("application/json");
        }

        public async Task<List<Hospital>> GetHospitalesAsync()
        {
            List<Hospital> hospitales = new List<Hospital>();

            //se utiliza la clase HttpClient para las peticiones
            using (HttpClient client = new HttpClient())
            {
                string request = "api/hospitales";
                //indicamos el host
                client.BaseAddress = new Uri(url);
                //indicamos los datos que vamos a consumir
                //limpiamos las cabeceras por norma
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(header);
                //realizamos la  peticion y capturamos la respuesta
                HttpResponseMessage response = await client.GetAsync(request);
                //en la respuesta tenemos la clave si deseamos personalizar errores
                if (response.IsSuccessStatusCode)
                {
                    //recuperamos el contenido en json
                    string json = await response.Content.ReadAsStringAsync();
                    //mediante newton serializamos
                    hospitales = JsonConvert.DeserializeObject<List<Hospital>>(json);
                    return hospitales;
                }
                else
                {
                    return null;
                }
            }
        }

        public async Task<Hospital> FindHospitalAsync(int idHospital)
        {
            Hospital hospital = new Hospital();

            using (HttpClient client = new HttpClient())
            {
                string request = "api/hospitales/" + idHospital;
                client.BaseAddress = new Uri(url);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(header);
                HttpResponseMessage response = await client.GetAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    //si las propiedades del model y del josn se llaman igual
                    //no es necesario decorar con [JsonProperty] ni usar JsonConvert
                    hospital = await response.Content.ReadAsAsync<Hospital>();
                    return hospital;
                }
                else
                {
                    return null;
                }
            }
        }
    }
}
