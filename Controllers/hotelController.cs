using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace HOTEL_SOL_API.Controllers
{
    public class hotelController: ApiController
    {
        //controller va el metodo post, get, delete, put

        [HttpPost]
        [Route("rest/api/insertarHotel")]
        public IHttpActionResult insertarHotel(Models.HOTEL.csEstructuraHotel.requestHotel model)
        {
            return Ok(new Models.HOTEL.csHotel().insertarHotel(
                model.H_NOMBRE,
                model.H_DESCRIPCION,
                model.H_DIRECCION,
                model.H_TELEFONO,
                model.H_EMAIL
            ));
        }
        [HttpPost]
        [Route("rest/api/actualizarHotel")]
        public IHttpActionResult actualizarHotel(Models.HOTEL.csEstructuraHotel.requestHotel model)
        {
            return Ok(new Models.HOTEL.csHotel().actualizarHotel(
                model.H_ID_HOTEL,
                model.H_NOMBRE,
                model.H_DESCRIPCION,
                model.H_DIRECCION,
                model.H_TELEFONO,
                model.H_EMAIL
            ));
        }
    }
}