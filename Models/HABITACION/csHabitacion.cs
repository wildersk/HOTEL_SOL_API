using HOTEL_SOL_API.Datos;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using static HOTEL_SOL_API.Models.HABITACION.csEstructuraHabitacion;

namespace HOTEL_SOL_API.Models.HABITACION
{
    public class csHabitacion
    {
        public responseHabitacion insertarHabitacion(int H_ID_HOTEL,string HAB_NUMERO_HABITACION,int TIPO_ID_HABITACION,int HAB_PISO, string HAB_ESTADO)
        {
            //Intanciamos la clase respuesta de csEstructuraHabitacion responseHabitacion
            responseHabitacion respuesta = new responseHabitacion();

            // 2. Definimos las variables de conexión y comando fuera del try para control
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
                cmd = new OracleCommand("SP_INSERTAR_HABITACION", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                
                cmd.Parameters.Add("H_ID_HOTEL", OracleDbType.Varchar2).Value = H_ID_HOTEL;
                cmd.Parameters.Add("HAB_NUMERO_HABITACION", OracleDbType.Varchar2).Value = HAB_NUMERO_HABITACION;
                cmd.Parameters.Add("TIPO_ID_HABITACION", OracleDbType.Int32).Value = TIPO_ID_HABITACION;
                cmd.Parameters.Add("HAB_PISO", OracleDbType.Int32).Value = HAB_PISO;
                cmd.Parameters.Add("HAB_ESTADO", OracleDbType.Varchar2).Value = HAB_ESTADO;


                // 7. Ejecutamos el comando
                cmd.ExecuteNonQuery();

                // 8. Llenamos la respuesta de éxito
                respuesta.codigoRespuesta = 1; // 1 es éxito
                respuesta.mensajeRespuesta = "Habitacion insertado correctamente.";
            }
            catch (Exception ex)
            {
                // 9. Captura de errores
                respuesta.codigoRespuesta = 0; // Asumiendo que 0 o negativo es error
                respuesta.mensajeRespuesta = "Error al insertar habitacion: " + ex.Message;

            }
            finally
            {
                // Cerramos la conexión y el comando si no son nulos
                // 10. Cerrar conexión para liberar memoria
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                    conn.Dispose(); // Importante liberar recursos
                }
            }

            return respuesta;

        }

        public responseHabitacion actualizarHabitacion(int ID_HABITACION, int H_ID_HOTEL, string HAB_NUMERO_HABITACION, int TIPO_ID_HABITACION, int HAB_PISO, string HAB_ESTADO)
        {
            responseHabitacion respuesta = new responseHabitacion();
            OracleConnection conn = null;
            OracleCommand cmd = null;

            try
            {
                conn = Conexion.getInstancia().CrearConexion();
                if (conn == null)
                {
                    respuesta.codigoRespuesta = 0;
                    respuesta.mensajeRespuesta = "No se pudo establecer la conexión con Oracle.";
                    return respuesta;
                }

                conn.Open();

                cmd = new OracleCommand("SP_ACTUALIZAR_HABITACION", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("P_ID_HABITACION", OracleDbType.Int32).Value = ID_HABITACION;
                
                cmd.Parameters.Add("P_H_ID_HOTEL", OracleDbType.Int32).Value = H_ID_HOTEL;
                cmd.Parameters.Add("P_HAB_NUMERO_HABITACION", OracleDbType.Varchar2).Value = HAB_NUMERO_HABITACION;
                cmd.Parameters.Add("P_TIPO_ID_HABITACION", OracleDbType.Int32).Value = TIPO_ID_HABITACION;
                cmd.Parameters.Add("P_HAB_PISO", OracleDbType.Int32).Value = HAB_PISO;
                cmd.Parameters.Add("P_HAB_ESTADO", OracleDbType.Varchar2).Value = HAB_ESTADO;

                OracleParameter paramFilas = new OracleParameter("P_FILAS", OracleDbType.Int32);
                paramFilas.Direction = ParameterDirection.Output; // Importante: Es de salida
                cmd.Parameters.Add(paramFilas);

                
                cmd.ExecuteNonQuery();

                int filasAfectadas = int.Parse(paramFilas.Value.ToString());

                if (filasAfectadas > 0)
                {
                    respuesta.codigoRespuesta = 1;
                    respuesta.mensajeRespuesta = "habitacion actualizado correctamente.";
                }
                else
                {
                    respuesta.codigoRespuesta = 0;
                    respuesta.mensajeRespuesta = "No se encontró la habitacion con ese ID.";
                }
            }
            catch (Exception ex)
            {
                respuesta.codigoRespuesta = 0;
                respuesta.mensajeRespuesta = "Error al actualizar habitación: " + ex.Message;
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                    conn.Dispose();
                }
            }

            return respuesta;
        }

    }
}