using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        [HttpPost]
        public decimal PostCalcularSalario([FromBody]Funcionario funcionario)
        {
            return funcionario.CalcularDescontoSalario();
        }

        //[HttpGet]
        //public decimal GetCalcularSalario(decimal salario, decimal pDesc)
        //{
        //    return salario - ((salario * pDesc) / 100);
        //}
    }
}



public class Funcionario
{
    public decimal Salario { get; set; }
    public decimal PDesc { get; set; }

    public Funcionario(decimal salario, decimal pDesc)
    {
        Salario = salario;
        PDesc = pDesc;
    }
    public decimal CalcularDescontoSalario()
    {
        return this.Salario - ((this.Salario * this.PDesc) / 100);
    }

}
