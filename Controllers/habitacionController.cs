using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using static HOTEL_SOL_API.Models.HABITACION.csEstructuraHabitacion;

namespace HOTEL_SOL_API.Controllers
{
    public class habitacionController: ApiController
    {
        [HttpPost]
        [Route("rest/api/insertarHabitacion")]
        public IHttpActionResult insertarHabitacion(requestHabitacion model)

        { 
            return Ok(new Models.HABITACION.csHabitacion().insertarHabitacion(
                model.H_ID_HOTEL,
                model.HAB_NUMERO_HABITACION,
                model.TIPO_ID_HABITACION,
                model.HAB_PISO,
                model.HAB_ESTADO

            ));
        
            
        }

        [HttpPost]
        [Route("rest/api/actualizarHabitacion")]
        public IHttpActionResult actualizarHabitacion(requestHabitacion model)
        {
            return Ok(new Models.HABITACION.csHabitacion().actualizarHabitacion(
                model.ID_HABITACION,
                model.H_ID_HOTEL,
                model.HAB_NUMERO_HABITACION,
                model.TIPO_ID_HABITACION,
                model.HAB_PISO,
                model.HAB_ESTADO
            ));
        }
    }
}