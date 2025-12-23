using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using static HOTEL_SOL_API.Models.CLIENTE.csEstructuraCliente;

namespace HOTEL_SOL_API.Controllers
{
    public class ClienteController : ApiController // IDE1006: Corregido a PascalCase
    {
        [HttpPost]
        [Route("rest/api/insertarCliente")]
        public IHttpActionResult InsertarCliente(requestCliente model) // IDE1006: Corregido a PascalCase, IDE0060: el parámetro es necesario para la API
        {
            return Ok(new Models.CLIENTE.csCliente().InsertarCliente(
                model.CLI_PRIMER_NOMBRE,
                model.CLI_SEGUNDO_NOMBRE,
                model.CLI_PRIMER_APELLIDO,
                model.CLI_SEGUNDO_APELLIDO,
                model.CLI_EMAIL,
                model.CLI_PASSWORD,
                model.CLI_TELEFONO
            ));
        }


        [HttpPost]
        [Route("rest/api/actualizarCliente")]

        public IHttpActionResult ActualizarCliente(requestCliente model)        {
            return Ok(new Models.CLIENTE.csCliente().actualizarCliente(
                model.CLI_ID_CLIENTE,
                model.CLI_PRIMER_NOMBRE,
                model.CLI_SEGUNDO_NOMBRE,
                model.CLI_PRIMER_APELLIDO,
                model.CLI_SEGUNDO_APELLIDO,
                model.CLI_EMAIL,
                model.CLI_PASSWORD,
                model.CLI_TELEFONO
            ));
        }

    }
}