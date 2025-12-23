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

    }
}