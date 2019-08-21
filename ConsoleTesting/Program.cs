using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleTesting
{
    class Program
    {
        static HttpClient client = null;

        static void Main(string[] args)
        {

            client = new HttpClient();

            new Thread(async () => { await CalcularSalario(new Funcionario(100, 5)); }).Start();

            Console.ReadKey();
        }

        static async Task<Uri> CalcularSalario(Funcionario funcionario)
        {
            var stringContent = new StringContent(JsonConvert.SerializeObject(funcionario), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync("https://localhost:44318/api/values", stringContent);

            response.EnsureSuccessStatusCode();

            // return URI of the created resource.
            return response.Headers.Location;
        }
    }
}
