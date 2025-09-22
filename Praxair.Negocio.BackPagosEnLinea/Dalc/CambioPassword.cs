using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Dalc
{
    class CambioPassword
    {
        public bool Insertar(string usuario, string cadena) {
            bool salida = false;
            //var u = new Sesion().ObtenerSesion(usuario);
            string sql = "INSERT INTO PAH_CAMBIO_PASSWORD(ID, ID_SESION, FECHA, CADENA, ACTIVO) VALUES(PAH_CAMBIO_PASSWORD_SEQ.NEXTVAL, (select id from pah_sesion where upper(correo) = upper(:P0)), SYSDATE, :P1, 1)";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", usuario );
                    com.Parameters.Add("P1", cadena );
                    var d = com.ExecuteNonQuery();
                    salida = (d > 0);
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

        public bool ActualizarEstado(string usuario) {
            bool salida = false;
            var u = new Sesion().ObtenerSesion(usuario);
            string sql = "UPDATE PAH_CAMBIO_PASSWORD SET ACTIVO = 0 WHERE ID_SESION = :P0";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", u.Id);
                    var d = com.ExecuteNonQuery();
                    salida = (d > 0);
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

        public bool ValidarCambioContraseña(string usuario) {
            bool salida = false;
            //Negocio.BackPagosEnLinea.Utilidades.Log.EscribirLog("ValidarCambioContraseña usuario-> " + usuario);
            var u = new Sesion().ObtenerSesion(usuario);
            //Negocio.BackPagosEnLinea.Utilidades.Log.EscribirLog("ValidarCambioContraseña usuario obtenido -> " + u.Id);
            string sql = "SELECT COUNT(*) as C FROM PAH_CAMBIO_PASSWORD WHERE ID_SESION = :P0";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", u.Id);
                    var d = com.ExecuteReader();
                    while (d.Read()) {
                        salida = (d.GetInt32(0) > 0);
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


        public bool CrearUsuario(string mail, string usuario, string pais, string empresa, string identificacion) {
            bool salida = false;
            string sql = @"insert into pah_sesion(ID,USUARIO,ID_PAIS,CORREO,EMPID,IDENTIFICACION) values (pah_sesion_seq.nextval, :P0, :P1, :P2, :P3, :P4)";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", usuario);
                    com.Parameters.Add("P1", ObtienePais(pais));
                    com.Parameters.Add("P2", mail);
                    com.Parameters.Add("P3", ObtieneEmp(empresa));
                    com.Parameters.Add("P4", identificacion);

                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        salida = (d.GetInt32(0) > 0);
                    }

                    com.Dispose();
                    con.Close();
                }
                salida = true;
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                salida = false;
            }
            return salida;
        }

        private int ObtienePais(string nombre) {
            var p = new Dalc.Pais().Listar();
            return p.Where(x => x.Nombre.ToUpper() == nombre.ToUpper()).First().Id;
        }
        private int ObtieneEmp(string nombre)
        {
            int salida = -1;
            if (nombre == "Oxígenos de Colombia")
                salida = 15200;
            else if (nombre == "Liquido Carbónico")
                salida = 15270;
            else
                salida = 15290;
            return salida;
        }


    }
}
