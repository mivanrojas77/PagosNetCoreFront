using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Dalc
{
    class Mensaje
    {

        public bool Crear(string asunto, string mensaje, string usuarioLinde)
        {
            bool salida = false;
            string sql = @"INSERT INTO PAH_MENSAJE(ID, FECHA_MENSAJE, USUARIO_LINDE, ASUNTO, MENSAJE, LEIDO, ID_SESION)  
SELECT PAH_MENSAJE_SEQ.NEXTVAL, SYSDATE, :P0, :P1, :P2, 0, P.ID FROM PAH_SESION P WHERE 1=1";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", usuarioLinde);
                    com.Parameters.Add("P1", asunto);
                    com.Parameters.Add("P2", mensaje);

                    int d = com.ExecuteNonQuery();
                    salida = (d > 0);
                    com.Dispose();
                    con.Close();
                }
                return salida;

            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return false;
            }
        }
        public bool Crear(int idSesion, string asunto, string mensaje, string usuarioLinde) {
            bool salida = false;
            string sql = "INSERT INTO PAH_MENSAJE(ID, FECHA_MENSAJE, USUARIO_LINDE, ASUNTO, MENSAJE, LEIDO, ID_SESION ) VALUES(PAH_MENSAJE_SEQ.NEXTVAL, SYSDATE, :P0, :P1, :P2, 0, :P3)";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", usuarioLinde);
                    com.Parameters.Add("P1", asunto);
                    com.Parameters.Add("P2", mensaje);
                    com.Parameters.Add("P3", idSesion);

                    int d = com.ExecuteNonQuery();
                    salida = (d > 0);
                    com.Dispose();
                    con.Close();
                }
                return salida;

            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return false;
            }
        }

        private byte[] ContenidoArchivo(string archivo)
        {
            byte[] byteArray = null;

            using (FileStream fs = new FileStream(archivo, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                byteArray = new byte[fs.Length];
                int iBytesRead = fs.Read(byteArray, 0, (int)fs.Length);
            }
            return byteArray;
        }


        public bool Crear(int idSesion, string asunto, string mensaje, string adjunto, string usuarioLinde)
        {

            bool salida = false;
            string sql = "INSERT INTO PAH_MENSAJE(ID, FECHA_MENSAJE, USUARIO_LINDE, ASUNTO, MENSAJE, LEIDO, ID_SESION, ADJUNTO ) VALUES(PAH_MENSAJE_SEQ.NEXTVAL, SYSDATE, :P0, :P1, :P2, 0, :P3, :P4)";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                var contenido = ContenidoArchivo(adjunto);
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", usuarioLinde);
                    com.Parameters.Add("P1", asunto);
                    com.Parameters.Add("P2", mensaje);
                    com.Parameters.Add("P3", idSesion);
                    com.Parameters.Add("P4", OracleDbType.Blob, contenido, ParameterDirection.Input);


                    int d = com.ExecuteNonQuery();
                    salida = (d > 0);
                    com.Dispose();
                    con.Close();
                }
                return salida;

            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return false;
            }
        }

        public bool ActualizarEstado(int id) {
            bool salida = false;
            string sql = "UPDATE PAH_MENSAJE SET LEIDO = 1 WHERE ID = :P0";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", id);

                    int d = com.ExecuteNonQuery();
                    salida = (d > 0);
                    com.Dispose();
                    con.Close();
                }
                return salida;

            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return false;
            }
        }

        public List<Objetos.Mensaje> ListarMensajes(int idSesion)
        {
            List<Objetos.Mensaje> salida = new List<Objetos.Mensaje>();
            string sql = "SELECT ID, FECHA_MENSAJE, USUARIO_LINDE, ASUNTO, MENSAJE, LEIDO, ID_SESION, ADJUNTO FROM PAH_MENSAJE WHERE ID_SESION = :P0 AND LEIDO = 0";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", idSesion);

                    var d = com.ExecuteReader();
                    while (d.Read()) {
                        Objetos.Mensaje m = new Objetos.Mensaje();
                        m.Id = d.GetInt32(0);
                        m.FechaMensaje = d.GetDateTime(1);
                        m.UsuarioLinde = d.GetString(2);
                        m.Asunto = d.GetString(3);
                        m.ContenidoMensaje = d.GetString(4);
                        m.Leido = false;
                        m.IdSesion = idSesion;
                        if (d[7].ToString() != "")
                            m.Adjunto = d.GetOracleBlob(7).Value;

                        salida.Add(m);
                    }
                    com.Dispose();
                    con.Close();
                }
                return salida;

            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
        }

        public Objetos.Sesion ObtenerUsuarioIdMensaje(int idMensaje)
        {
            Objetos.Sesion salida = new Objetos.Sesion();
            string sql = "SELECT SESI.USUARIO FROM PAH_MENSAJE MENS inner JOIN PAH_SESION SESI ON(MENS.ID_SESION = SESI.ID) WHERE MENS.ID = :P0 ";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", idMensaje);

                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        salida = new Objetos.Sesion();
                        salida.Id = 0;
                        salida.Usuario = d.GetString(0);
                    }
                    com.Dispose();
                    con.Close();
                }
                return salida;

            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
        }
    }
}
