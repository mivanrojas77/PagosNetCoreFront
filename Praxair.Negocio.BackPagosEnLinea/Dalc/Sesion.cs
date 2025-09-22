using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Dalc
{
    class Sesion
    {
        /// <summary>
        /// Si la validación es correcta, el método retorna el objeto sesión
        /// </summary>
        /// <param name="usuario">Usuario de la sesión(string)</param>
        /// <param name="password">Contraseña de la sesión(string)</param>
        /// <param name="token">Token de la sesión</param>
        /// <returns>El objeto sesión si la validación es correcta, de lo contrario retorna null</returns>
        public Objetos.Sesion ValidarSesion(string usuario, string password, string token) {
            return null;
        }

        public bool ValidaTokenSesionCorreo(string usuario, string token)
        {
            bool salida = false;
            string sql = "SELECT count(*) FROM PAH_SESION WHERE CORREO = :P0 AND TOKEN = :P1";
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
                    com.Parameters.Add("P1", token);
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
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

        /// <summary>
        /// Método que retorna si el token hace parte de los registros de la sesión del sistema
        /// </summary>
        /// <param name="token">El token asociado a la sesión(string)</param>
        /// <returns>True si la validación del token es correcta, false si no lo es</returns>
        public bool ValidaTokenSesion(string usuario, string token) {
            bool salida = false;
            string sql = "SELECT count(*) FROM PAH_SESION WHERE USUARIO = :P0 AND TOKEN = :P1";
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
                    com.Parameters.Add("P1", token);
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        salida = (d.GetInt32(0) > 0 );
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


        /// <summary>
        /// Listar las sesiones a partir deñ nombre de usuario
        /// </summary>
        /// <param name="usuario">Nombre del usuario</param>
        /// <returns>La lista de usuarios si el nonmbre de usuario es correcta</returns>
        private string ObtenerCorreo(string usuario) {
            string salida = "";
            string sql = "SELECT correo FROM PAH_SESION WHERE USUARIO = :P0";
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
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        salida = d.GetString(0);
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

        /// <summary>
        /// Método para actualizar el password de un usuario
        /// </summary>
        /// <param name="usuario">Objeto del tipo sesión</param>
        /// <param name="password">Nueva contraseña</param>
        /// <returns>true si la actualización es correcta de los contrario false</returns>
        public bool ActualizarPassword(string usuario, string password) {
            bool salida = false;
            //Negocio.BackPagosEnLinea.Utilidades.Log.EscribirLog("ActualizarPassword con el usuario:" + usuario);
            string sql = "UPDATE PAH_SESION SET PASSWORD = :P0, ULTIMO_ACCESO = SYSDATE WHERE USUARIO = :P1";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", password);
                    com.Parameters.Add("P1", usuario);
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
                return salida;
            }
            finally {
                new Dalc.CambioPassword().ActualizarEstado(usuario);
            }
        }

        public string AutenticarSesion(string usuario, string password, int pais) {
            string t = "";
            //usuario = ObtenerUsuario(usuario);
            if (Autenticar(usuario, password, pais))
            {
                t = new Utilidades.Token().GenerarToken();
                ActualizarSesion(usuario, password, t);
            }

            return t;
        }

        public string ObtenerUsuario(string correo) {
            string salida = "";
            string sql = "SELECT USUARIO AS USU FROM PAH_SESION WHERE CORREO = :P0 ";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", correo);
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        salida = d.GetString(0);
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

        private bool Autenticar(string usuario, string password, int pais) {
            bool salida = false;
            string sql = "SELECT COUNT(*) AS C FROM PAH_SESION WHERE USUARIO = :P0 AND PASSWORD = :P1 AND ID_PAIS = :P2";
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
                    com.Parameters.Add("P1", password);
                    com.Parameters.Add("P2", pais);
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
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

        private void ActualizarSesion(string usuario, string password, string token) {
            string sql = "UPDATE PAH_SESION SET TOKEN = :P0, ULTIMO_ACCESO = SYSDATE, ULTIMO_DESCESO = NULL WHERE USUARIO = :P1 AND PASSWORD = :P2";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add("P0", token);
                    com.Parameters.Add("P1", usuario);
                    com.Parameters.Add("P2", password);
                    int d = com.ExecuteNonQuery();
                    com.Dispose();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
            }
        }

        public string EnvioCorreoE(string usuario) {
            string salida = "";
            string usu = "";
            var correo = usuario;// ObtenerCorreo(usuario);
            usu = Servicios.ObtenerUsuarioCorreo(correo);

            if (usu.Equals(string.Empty))
                return "No fue posible enviar el correo electrónico con éxito a " + correo + " Por favor valide con el administrador.";


            if (!correo.Equals(string.Empty))
            {
                string link = Utilidades.CorreoElectronico.ObtenerLink(usuario);
                //string parteLink = System.Configuration.ConfigurationManager.AppSettings["007"].Replace("{mensaje}", link);
                string parteLink = System.Configuration.ConfigurationManager.AppSettings["007"].ToString();
                Utilidades.Log.EscribirLog("Token = " + link);
                Utilidades.Log.EscribirLog("parteLink = " + parteLink);

                parteLink = parteLink.Replace("{mensaje}", link);

                Utilidades.Log.EscribirLog("mensaje envio = " + parteLink);


                //if (Utilidades.CorreoElectronico.EnvioMail(correo, "Cambio de contraseña", parteLink))
                //Utilidades.CorreoElectronico.SendEmail();
                if (Utilidades.CorreoElectronico.SendEmail(correo, "Cambio de contraseña", parteLink))
                {
                    new Dalc.CambioPassword().Insertar(usuario, parteLink);
                    salida = "El correo electrónico se ha enviado con éxito a " + correo; 
                } 
                else
                    salida = "No fue posible enviar el correo electrónico con éxito a " + correo + " Por favor valide con el administrador.";

            }
            else {
                salida = System.Configuration.ConfigurationManager.AppSettings["001"];
                salida = salida.Replace("{usuario}", usuario);
            }
            return salida;
        }

        public Objetos.Sesion ObtenerSesion(string usuario) {
            Objetos.Sesion salida = null;
            string sql = "SELECT ID, USUARIO, CORREO, EMPID FROM PAH_SESION WHERE USUARIO = :P0";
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
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        salida = new Objetos.Sesion() {
                            Id = d.GetInt32(0),
                            Usuario = d.GetString(1),
                            CorreoElectronico = d.GetString(2),
                            EmpId = d.GetInt32(3)
                        };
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

        public string ObtenerToken(string usuario) {
            string salida = "";
            string sql = "SELECT TOKEN  FROM PAH_SESION WHERE USUARIO = :P0";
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
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        salida = d.GetString(0);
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

        public string ObtenerTokenCorreo(string usuario)
        {
            string salida = "";
            string sql = "SELECT TOKEN  FROM PAH_SESION WHERE CORREO = :P0";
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
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        salida = d.GetString(0);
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

        public bool Crear(string usuario, string password, int pais, string correo) {
            bool salida = false;
            var token = new Utilidades.Token().GenerarToken();
            string sql = "INSERT INTO PAH_SESION (ID, USUARIO, PASSWORD, TOKEN, ULTIMO_ACCESO, ID_PAIS, CORREO) VALUES(PAH_SESION_SEQ.NEXTVAL, :P0, :P1, :P2, SYSDATE, :P3, :P4 )";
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
                    com.Parameters.Add("P1", password);
                    com.Parameters.Add("P2", token);
                    com.Parameters.Add("P3", pais);
                    com.Parameters.Add("P4", correo);
                    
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

        public List<Objetos.Sesion> ListarSesiones() {
            List<Objetos.Sesion> salida = new List<Objetos.Sesion>(); ;
            string sql = "SELECT ID, USUARIO, EMPID  FROM PAH_SESION ORDER BY ID";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        var s = new Objetos.Sesion();
                        s.Id = d.GetInt32(0);
                        s.Usuario = d.GetString(1);
                        if (d[2].ToString() == string.Empty)
                            s.EmpId = -1;
                        else
                            s.EmpId = d.GetInt32(2);
                        salida.Add(s);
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

        public List<Objetos.Sesion> ListarSesiones(string usuario)
        {
            List<Objetos.Sesion> salida = new List<Objetos.Sesion>(); ;
            string sql = "SELECT ID, USUARIO, EMPID  FROM PAH_SESION  WHERE USUARIO = :P0 ORDER BY ID";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(":P0", usuario);
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        var s = new Objetos.Sesion();
                        s.Id = d.GetInt32(0);
                        s.Usuario = d.GetString(1);
                        s.EmpId = d.GetInt32(2);
                        salida.Add(s);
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

        public string ObtenerUsuarioCorreo(string correo) {
            var salida = "";
            string sql = "SELECT USUARIO FROM PAH_SESION WHERE CORREO = :P0 ";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(":P0", correo);
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        var s = new Objetos.Sesion();
                        salida = d.GetString(0);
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
