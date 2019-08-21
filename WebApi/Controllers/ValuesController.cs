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

        [HttpGet]
        public decimal GetCalcularSalario(decimal salario, decimal pDesc)
        {
            return salario - ((salario * pDesc) / 100);
        }
    }
}



