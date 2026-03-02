using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using static HOTEL_SOL_API.Models.HOTEL.csEstructuraHotel;

namespace HOTEL_SOL_API.Models.HOTEL
{
    public class csHotel
    {
        public responseHotel insertarHotel(string H_HOTEL, string H_DESCRIPCION, string H_DIRECCION, string H_TELEFONO, string H_EMAIL)
        {
            responseHotel respuesta = new responseHotel();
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


                cmd = new OracleCommand("SP_INSERTAR_HOTEL", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("P_H_NOMBRE", OracleDbType.Varchar2).Value = H_HOTEL;
                cmd.Parameters.Add("P_H_DESCRIPCION", OracleDbType.Varchar2).Value = H_DESCRIPCION;
                cmd.Parameters.Add("P_H_DIRECCION", OracleDbType.Varchar2).Value = H_DIRECCION;
                cmd.Parameters.Add("P_H_TELEFONO", OracleDbType.Varchar2).Value = H_TELEFONO;
                cmd.Parameters.Add("P_H_EMAIL", OracleDbType.Varchar2).Value = H_EMAIL;
                cmd.ExecuteNonQuery();


                respuesta.codigoRespuesta = 1; // 1 es éxito
                respuesta.mensajeRespuesta = "Hotel insertado correctamente.";

            }
            catch (Exception ex)
            {

                respuesta.codigoRespuesta = 0;
                respuesta.mensajeRespuesta = "Error al insertar hotel: " + ex.Message;

            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                    conn.Dispose(); // Importante liberar recursos
                }
            }
            return respuesta;
        }

        public responseHotel actualizarHotel(int H_ID_HOTEL, string H_NOMBRE, string H_DESCRIPCION, string H_DIRECCION, string H_TELEFONO, string H_EMAIL)
        {
            responseHotel respuesta = new responseHotel();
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
                cmd = new OracleCommand("SP_ACTUALIZAR_HOTEL", conn);
                cmd.CommandType = CommandType.StoredProcedure;


                // Aquí SI enviamos el ID, porque el SP lo necesita para el WHERE
                cmd.Parameters.Add("P_H_ID_HOTEL", OracleDbType.Int32).Value = H_ID_HOTEL;

                cmd.Parameters.Add("P_H_NOMBRE", OracleDbType.Varchar2).Value = H_NOMBRE;
                cmd.Parameters.Add("P_H_DESCRIPCION", OracleDbType.Varchar2).Value = H_DESCRIPCION;
                cmd.Parameters.Add("P_H_DIRECCION", OracleDbType.Varchar2).Value = H_DIRECCION;
                cmd.Parameters.Add("P_H_TELEFONO", OracleDbType.Varchar2).Value = H_TELEFONO;
                cmd.Parameters.Add("P_H_EMAIL", OracleDbType.Varchar2).Value = H_EMAIL;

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
                    conn.Close();
                    conn.Dispose(); // Importante liberar recursos
                }
            }

            return respuesta;
        }
    }
}