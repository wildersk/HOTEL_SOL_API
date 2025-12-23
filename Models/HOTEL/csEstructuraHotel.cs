using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HOTEL_SOL_API.Models.HOTEL
{
    public class csEstructuraHotel
    {
        public class requestHotel
        {
            public int H_ID_HOTEL { get; set; }
            public string H_NOMBRE { get; set; }
            public string H_DESCRIPCION { get; set; }
            public string H_DIRECCION { get; set; }
            public string H_TELEFONO { get; set; }
            public string H_EMAIL { get; set; }
        }

        public class responseHotel // para devolver una respuesta de la operacion en la base de datos
        {
            public int codigoRespuesta { get; set; }
            public string mensajeRespuesta { get; set; }
        }
    }
}