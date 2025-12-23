using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HOTEL_SOL_API.Models.CLIENTE
{
    // para recibir la estructura del cliente parametros
    public class csEstructuraCliente
    {
        public class requestCliente
        {
            public int CLI_ID_CLIENTE { get; set; } // para actualizar cliente
            public string CLI_PRIMER_NOMBRE { get; set; }
            public string CLI_SEGUNDO_NOMBRE { get; set; }
            public string CLI_PRIMER_APELLIDO { get; set; }
            public string CLI_SEGUNDO_APELLIDO { get; set; }
            public string CLI_EMAIL { get; set; }
            public string CLI_PASSWORD { get; set; }
            public string CLI_TELEFONO { get; set; }

          

        }

        public class responseCliente // para devolver una respuesta de la operacion
        {
            public int codigoRespuesta { get; set; }
            public string mensajeRespuesta { get; set; }
        }

    }
}