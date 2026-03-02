using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HOTEL_SOL_API.Models.RESERVACION
{
    public class csEstructuraReservacion
    {
        public class requestReservacion
        {
            public int RE_ID_RESERVACION { get; set; }
            public int RE_ID_CLIENTE { get; set; }
            public int RE_ID_HABITACION { get; set; }
            public int RE_EMP_ID_EMPLEADO { get; set; }
            public DateTime RE_FECHA_RESERVACION { get; set; }
            public DateTime RE_FECHA_ENTRADA { get; set; }
            public DateTime RE_FECHA_SALIDA { get; set; }
            public int RE_TOTAL_RESERVACION { get; set; }
            public string RE_ESTADO { get; set; }
            public string RE_CODIGO_RESERVA { get; set; }

        }
        public class responseReservacion // para devolver una respuesta de la operacion
        {
            public int codigoRespuesta { get; set; }
            public string mensajeRespuesta { get; set; }
        }
    }
}