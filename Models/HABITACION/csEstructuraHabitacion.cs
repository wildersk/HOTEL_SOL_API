using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HOTEL_SOL_API.Models.HABITACION
{
    public class csEstructuraHabitacion
    {

        public class requestHabitacion
        {
            public int ID_HABITACION { get; set; }
            public int H_ID_HOTEL { get; set; }
            public string HAB_NUMERO_HABITACION { get; set; }
            public int TIPO_ID_HABITACION { get; set; }
            public int HAB_PISO { get; set; }
            public string HAB_ESTADO { get; set; }

        }

        public class responseHabitacion // para devolver una respuesta de la operacion en la base de datos
        {
            public int codigoRespuesta { get; set; }
            public string mensajeRespuesta { get; set; }
        }
    }
}