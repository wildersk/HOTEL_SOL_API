using HOTEL_SOL_API.Datos;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using static HOTEL_SOL_API.Models.EMPLEADO.csEstructuraEmpleado;

namespace HOTEL_SOL_API.Models.EMPLEADO
{
    public class csEmpleado
    {
        public responseEmpleado insertarEmpleado(string EMP_PRIMER_NOMBRE, string EMP_SEGUNDO_NOMBRE, string EMP_PRIMER_APELLIDO, string EMP_SEGUNDO_APELLIDO, string EMP_CARGO, int H_ID_HOTEL)
        {
            // Implementación del método para insertar un empleado
            responseEmpleado respuesta = new responseEmpleado();

            OracleConnection conn = null;
            OracleCommand cmd = null;


            try
            {
                // 3. Obtenemos la instancia y creamos la conexión usando tu clase Conexion
                conn = Conexion.getInstancia().CrearConexion();

                if (conn == null)
                {
                    respuesta.codigoRespuesta = 0; // O el nombre de tu propiedad de error
                    respuesta.mensajeRespuesta = "No se pudo establecer la conexión con Oracle.";
                    return respuesta;
                }

                // 4. Abrimos la conexión
                conn.Open();

                // 5. Configuramos el comando (Nombre del SP en la base de datos)
                cmd = new OracleCommand("SP_INSERTAR_EMPLEADO", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // 6. Agregamos los parámetros SP de Oracle si usas BindByName = false, pero es mejor usar nombres explícitos
                // Nota: Asegúrate de que los tipos de datos (OracleDbType) coincidan con tu tabla
                cmd.Parameters.Add("CLI_PRIMER_NOMBRE", OracleDbType.Varchar2).Value = EMP_PRIMER_NOMBRE;
                cmd.Parameters.Add("CLI_SEGUNDO_NOMBRE", OracleDbType.Varchar2).Value = EMP_SEGUNDO_NOMBRE;
                cmd.Parameters.Add("CLI_PRIMER_APELLIDO", OracleDbType.Varchar2).Value = EMP_PRIMER_APELLIDO;
                cmd.Parameters.Add("CLI_SEGUNDO_APELLIDO", OracleDbType.Varchar2).Value = EMP_SEGUNDO_APELLIDO;
                cmd.Parameters.Add("CLI_EMAIL", OracleDbType.Varchar2).Value = EMP_CARGO;
                cmd.Parameters.Add("CLI_PASSWORD", OracleDbType.Varchar2).Value = H_ID_HOTEL;

                // 7. Ejecutamos el comando
                cmd.ExecuteNonQuery();

                // 8. Llenamos la respuesta de éxito
                respuesta.codigoRespuesta = 1; // Asumiendo que 1 es éxito
                respuesta.mensajeRespuesta = "Cliente insertado correctamente.";
            }
            catch (Exception ex)
            {
                // 9. Captura de errores
                respuesta.codigoRespuesta = 0; //ERROR
                respuesta.mensajeRespuesta = "Error al insertar nuevo empleado: " + ex.Message;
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

        public responseEmpleado actualizarEmpleado(int EMP_ID_EMPLEADO, string EMP_PRIMER_NOMBRE, string EMP_SEGUNDO_NOMBRE, string EMP_PRIMER_APELLIDO, string EMP_SEGUNDO_APELLIDO, string EMP_CARGO,  int H_ID_HOTEL)
        {
            // Implementación del método para actualizar un empleado
            responseEmpleado respuesta = new responseEmpleado();
            OracleConnection conn = null;
            OracleCommand cmd = null;


            try
            {
                conn = Datos.Conexion.getInstancia().CrearConexion();
                if (conn == null)
                {
                    respuesta.codigoRespuesta = 0;
                    respuesta.mensajeRespuesta = "No se pudo establecer la conexión con Oracle.";
                }
                conn.Open();

                // CAMBIO IMPORTANTE: Nombre del SP de Actualizar
                cmd = new OracleCommand("SP_ACTUALIZAR_EMPLEADO", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // Aquí SI enviamos el ID, porque el SP lo necesita para el WHERE
                cmd.Parameters.Add("P_EMP_ID_EMPLEADO", OracleDbType.Int32).Value = EMP_ID_EMPLEADO;
                cmd.Parameters.Add("P_EMP_PRIMER_NOMBRE", OracleDbType.Varchar2).Value = EMP_PRIMER_NOMBRE;
                cmd.Parameters.Add("P_EMP_SEGUNDO_NOMBRE", OracleDbType.Varchar2).Value = EMP_SEGUNDO_NOMBRE;
                cmd.Parameters.Add("P_EMP_PRIMER_APELLIDO", OracleDbType.Varchar2).Value = EMP_PRIMER_APELLIDO;
                cmd.Parameters.Add("P_EMP_SEGUNDO_APELLIDO", OracleDbType.Varchar2).Value = EMP_SEGUNDO_APELLIDO;
                cmd.Parameters.Add("P_EMP_CARGO", OracleDbType.Varchar2).Value = EMP_CARGO;
                cmd.Parameters.Add("P_H_ID_HOTEL", OracleDbType.Int32).Value = H_ID_HOTEL;

                OracleParameter paramFilas = new OracleParameter("P_FILAS", OracleDbType.Int32);
                paramFilas.Direction = ParameterDirection.Output; // Importante: Es de salida
                cmd.Parameters.Add(paramFilas);

                cmd.ExecuteNonQuery();

                int filasAfectadas = int.Parse(paramFilas.Value.ToString());

                if (filasAfectadas > 0)
                {
                    respuesta.codigoRespuesta = 1;
                    respuesta.mensajeRespuesta = "Cliente actualizado correctamente.";
                }
                else
                {
                    respuesta.codigoRespuesta = 0;
                    respuesta.mensajeRespuesta = "No se encontró el cliente con ese ID.";
                }
            }
            catch (Exception ex)
            {
                respuesta.codigoRespuesta = 0;
                respuesta.mensajeRespuesta = "Error al actualizar: " + ex.Message;


            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Dispose(); // Importante liberar recursos
                }
            }

            return respuesta;
        }

    }
}