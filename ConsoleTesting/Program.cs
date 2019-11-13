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
            try
            {
                client = new HttpClient();

                new Thread(async () => { await CalcularSalario(new Funcionario(150, 8)); }).Start();

                Console.ReadKey();
            }
            catch (Exception error)
            {
                Console.WriteLine(error.Message);
            }
        }

        static async Task CalcularSalario(Funcionario funcionario)
        {
            var stringContent = new StringContent(JsonConvert.SerializeObject(funcionario), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync("http://apifuncionario.azurewebsites.net/api/values", stringContent);

            response.EnsureSuccessStatusCode();
            Console.WriteLine(response.Content.ReadAsStringAsync().Result);

        }
    }
}


