using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data; // Necesario para CommandType
using Oracle.ManagedDataAccess.Client; // Necesario para OracleCommand y Connection
using HOTEL_SOL_API.Datos; // Importamos tu carpeta de Datos
using static HOTEL_SOL_API.Models.CLIENTE.csEstructuraCliente;

namespace HOTEL_SOL_API.Models.CLIENTE
{
    public class csCliente
    {
        public responseCliente InsertarCliente(string CLI_PRIMER_NOMBRE, string CLI_SEGUNDO_NOMBRE, string CLI_PRIMER_APELLIDO, string CLI_SEGUNDO_APELLIDO, string CLI_EMAIL, string CLI_PASSWORD, string CLI_TELEFONO)
        {
            // 1. Instanciamos la respuesta (Asumo que responseCliente tiene propiedades como 'codigo' y 'mensaje')
            responseCliente respuesta = new responseCliente();

            // 2. Definimos las variables de conexión y comando fuera del try para control
            OracleConnection conn = null;
            OracleCommand cmd = null;

            try
            {
                // 3. Obtenemos la instancia y creamos la conexión usando tu clase Conexion
                conn = Conexion.getInstancia().CrearConexion();

                if (conn == null)
                {
                    respuesta.codigoRespuesta = -1; // O el nombre de tu propiedad de error
                    respuesta.mensajeRespuesta = "No se pudo establecer la conexión con Oracle.";
                    return respuesta;
                }

                // 4. Abrimos la conexión
                conn.Open();

                // 5. Configuramos el comando (Nombre del SP en la base de datos)
                cmd = new OracleCommand("SP_INSERTAR_CLIENTE", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // 6. Agregamos los parámetros (El orden y nombre debe coincidir con el SP de Oracle si usas BindByName = false, pero es mejor usar nombres explícitos)
                // Nota: Asegúrate de que los tipos de datos (OracleDbType) coincidan con tu tabla
                cmd.Parameters.Add("CLI_PRIMER_NOMBRE", OracleDbType.Varchar2).Value = CLI_PRIMER_NOMBRE;
                cmd.Parameters.Add("CLI_SEGUNDO_NOMBRE", OracleDbType.Varchar2).Value = CLI_SEGUNDO_NOMBRE;
                cmd.Parameters.Add("CLI_PRIMER_APELLIDO", OracleDbType.Varchar2).Value = CLI_PRIMER_APELLIDO;
                cmd.Parameters.Add("CLI_SEGUNDO_APELLIDO", OracleDbType.Varchar2).Value = CLI_SEGUNDO_APELLIDO;
                cmd.Parameters.Add("CLI_EMAIL", OracleDbType.Varchar2).Value = CLI_EMAIL;
                cmd.Parameters.Add("CLI_PASSWORD", OracleDbType.Varchar2).Value = CLI_PASSWORD;
                cmd.Parameters.Add("CLI_TELEFONO", OracleDbType.Varchar2).Value = CLI_TELEFONO;

                // 7. Ejecutamos el comando
                cmd.ExecuteNonQuery();

                // 8. Llenamos la respuesta de éxito
                respuesta.codigoRespuesta = 1; // Asumiendo que 1 es éxito
                respuesta.mensajeRespuesta = "Cliente insertado correctamente.";
            }
            catch (Exception ex)
            {
                // 9. Captura de errores
                respuesta.codigoRespuesta = 0; // Asumiendo que 0 o negativo es error
                respuesta.mensajeRespuesta = "Error al insertar cliente: " + ex.Message;
            }
            finally
            {
                // 10. Cerrar conexión para liberar memoria
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                    conn.Dispose(); // Importante liberar recursos
                }
            }

            return respuesta;
        }
    }
}