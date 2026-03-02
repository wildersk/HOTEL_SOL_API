using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HOTEL_SOL_API.Models.EMPLEADO
{
    public class csEstructuraEmpleado
    {

        public class requestEmpleado
        {
            public int EMP_ID_EMPLEADO { get; set; } // para actualizar empleado
            public string EMP_PRIMER_NOMBRE { get; set; }
            public string EMP_SEGUNDO_NOMBRE { get; set; }
            public string EMP_PRIMER_APELLIDO { get; set; }
            public string EMP_SEGUNDO_APELLIDO { get; set; }
            public string EMP_CARGO { get; set; }
            public int H_ID_HOTEL { get; set; }

        }
        public class responseEmpleado // para devolver una respuesta de la operacion
        {
            public int codigoRespuesta { get; set; }
            public string mensajeRespuesta { get; set; }
        }
    }
}