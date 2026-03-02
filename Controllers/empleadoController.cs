using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;


namespace HOTEL_SOL_API.Controllers
{
    public class empleadoController: ApiController
    {
        [HttpPost]
        [Route("rest/api/insertarEmpleado")]

        public IHttpActionResult insertarEmpleado(Models.EMPLEADO.csEstructuraEmpleado.requestEmpleado model)
        {
            return Ok(new Models.EMPLEADO.csEmpleado().insertarEmpleado(
                model.EMP_PRIMER_NOMBRE,
                model.EMP_SEGUNDO_NOMBRE,
                model.EMP_PRIMER_APELLIDO,
                model.EMP_SEGUNDO_APELLIDO,
                model.EMP_CARGO,
                model.H_ID_HOTEL
            ));
        }

        [HttpPost]
        [Route("rest/api/actualizarEmpleado")]

        public IHttpActionResult actualizarEmpleado(Models.EMPLEADO.csEstructuraEmpleado.requestEmpleado model)
        {
            return Ok(new Models.EMPLEADO.csEmpleado().actualizarEmpleado(
                model.EMP_ID_EMPLEADO,
                model.EMP_PRIMER_NOMBRE,
                model.EMP_SEGUNDO_NOMBRE,
                model.EMP_PRIMER_APELLIDO,
                model.EMP_SEGUNDO_APELLIDO,
                model.EMP_CARGO,
                model.H_ID_HOTEL
            ));
        }

    }
}