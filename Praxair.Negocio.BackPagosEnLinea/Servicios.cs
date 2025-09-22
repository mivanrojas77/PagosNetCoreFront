using Praxair.Negocio.BackPagosEnLinea.Wompi;

namespace Praxair.Negocio.BackPagosEnLinea
{
    public class Servicios
    {
        public static string Version()
        {
            /*  **************************************************************************
             *      VERSION      QUIEN      FECHA       DESCRIPCION
             *  **************************************************************************
             *      1.0.0.0     LEGION      01-09-2020   CREACION DEL PROYECTO
             *      1.0.0.1     LEGION      06-10-2020   COMPLETO LOS SERVICIOS DE MENSAJES Y SESIÓN
             *      1.0.0.2     LEGION      08-10-2020   COMPLETO LOS SERVICIOS DE CUENTA
             *  **************************************************************************
             */
            return "1.0.0.2";
        }

        /// <summary>
        /// Obtiene el token a partir del la validación de credenciales
        /// </summary>
        /// <param name="usuario">Usuario de la credencial</param>
        /// <param name="contraseña">Contraseña de la credencial</param>
        /// <returns></returns>
        public static string ObtenerToken(string usuario, string contraseña)
        {
            try
            {
                Utilidades.Token t = new Utilidades.Token();
                var s = t.ObtenerToken(usuario, contraseña);
                return s;
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.Message);
                return "Error";
            }

        }

        /// <summary>
        /// Método usado para validar la autenticidad del token
        /// </summary>
        /// <param name="token">valor textual del token</param>
        /// <returns>true su el token es correcto, false de no serlo </returns>
        public bool ValidarToken(string usuario)
        {
            return true;
            /*Utilidades.Log.EscribirLog("Validar Token con el usuario: " + usuario);
            var s =  new Dalc.CambioPassword().ValidarCambioContraseña(usuario);
            Utilidades.Log.EscribirLog("Respuesta validacion usuario: " + usuario + ". " + s);
            return s*/
            ;
        }

        /// <summary>
        /// Método que se usa para actualizar el password de un usuario
        /// </summary>
        /// <param name="usuario">Nombre del usuario</param>
        /// <param name="pass">Nuevo valor del password</param>
        /// <returns></returns>
        public bool ActualizarPassword(string usuario, string pass)
        {
            return new Dalc.Sesion().ActualizarPassword(usuario, pass);
        }

        /// <summary>
        /// Método que lista todas sesiones y usuarios del sistema
        /// </summary>
        /// <returns>Lista con la información de los usuarios</returns>
        public static List<Objetos.Sesion> ListarSesiones()
        {
            return new Dalc.Sesion().ListarSesiones();
        }

        public static List<Objetos.Sesion> ListarSesiones(string usuario)
        {
            Utilidades.Log.EscribirLog("ListarSesiones con el usuario: " + usuario);
            var s = new Dalc.Sesion().ListarSesiones(usuario);
            Utilidades.Log.EscribirLog("Respuesta ListarSesiones con el usuario: " + s.First().Id);
            return s;
        }

        /// <summary>
        /// Método que permite probar la conexión a la base de datos
        /// </summary>
        /// <returns>Retorna true si hay conectividad, de lo contrario false</returns>
        public static bool Ping()
        {
            bool s = false;
            Utilidades.Conexion c = new Utilidades.Conexion();
            var p = c.ObtenerConexion();

            if (p != null)
            {
                s = (p.State == System.Data.ConnectionState.Open);
                p.Close();
            }
            return s;
        }


        /// <summary>
        /// Método que retorna la lista de los paises existentes en el sistema
        /// </summary>
        /// <returns>Una Lista de tipo pais llena</returns>
        public static List<Objetos.Pais> ListarPaises()
        {
            Dalc.Pais p = new Dalc.Pais();
            return p.Listar();
        }

        /// <summary>
        /// Método usado para realizar la autenticación en el sistema
        /// </summary>
        /// <param name="usuario">Usuario del sistema</param>
        /// <param name="password">Contraseña de usuario</param>
        /// <param name="pais">Pais al cual pertenece</param>
        /// <returns>El token autorizaAdo</returns>
        public static Objetos.Token Autenticar(string usuario, string password, int pais)
        {
            Utilidades.Log.EscribirLog("Autenticar: Password->" + password);
            Objetos.Token t = new Objetos.Token();
            Dalc.Sesion s = new Dalc.Sesion();
            t.VToken = s.AutenticarSesion(usuario, password, pais);
            Utilidades.Log.EscribirLog("Autenticar: Respuesta->" + t.VToken);
            return t;
        }

        public static string ObtenerUsuarioPorCorreo(string correo)
        {
            return new Dalc.Sesion().ObtenerUsuario(correo);
        }

        /// <summary>
        /// Gestiona el proceso de envío de correo, con el link de cambio de contraseña
        /// </summary>
        /// <param name="usuario">Usuario al cual se le enviará el mensaje</param>
        /// <returns>Cadena del retorno del método, correcto o incorrecto</returns>
        public static string ReenviarLinkCambioPass(string usuario)
        {
            return new Dalc.Sesion().EnvioCorreoE(usuario);
        }

        /// <summary>
        /// Método que retorna un mensaje cifrado en texto plano
        /// </summary>
        /// <param name="mensaje">Mensaje en formato base64</param>
        /// <returns>texto plano</returns>
        public static string Mensaje(string mensaje)
        {
            string base64Encoded = mensaje;
            string base64Decoded;
            byte[] data = System.Convert.FromBase64String(base64Encoded);
            base64Decoded = System.Text.ASCIIEncoding.ASCII.GetString(data);
            return base64Decoded;
        }



        /// <summary>
        /// Método que valida la veracidad del token
        /// </summary>
        /// <param name="usuario">CORREO del usuario</param>
        /// <param name="token">el token</param>
        /// <returns>true si el token es correcto, false si no lo es</returns>
        public static bool ValidarToken(string usuario, string token)
        {
            return new Dalc.Sesion().ValidaTokenSesionCorreo(usuario, token);

        }

        /// <summary>
        /// Método usado para crear sesiones
        /// </summary>
        /// <param name="usuario"></param>
        /// <param name="password"></param>
        /// <param name="pais"></param>
        /// <param name="correo"></param>
        /// <returns>True si la sesión fue creada de lo contrario false</returns>
        public static bool CrearSesion(string usuario, string password, int pais, string correo)
        {
            return new Dalc.Sesion().Crear(usuario, password, pais, correo);
        }

        /// <summary>
        /// Método para crear un mensaje
        /// </summary>
        /// <param name="idSesion">Identificador de la sesión al cual se le enviará el mensaje</param>
        /// <param name="asunto">texto del asunto del mensaje</param>
        /// <param name="mensaje">texto del mensaje enviado</param>
        /// <param name="usuarioLinde">Usuario de linde que envia el mensaje</param>
        /// <returns>True si el mensaje fué enviado, de lo contrario false</returns>
        public static bool CrearMensaje(int idSesion, string asunto, string mensaje, string usuarioLinde)
        {
            return new Dalc.Mensaje().Crear(idSesion, asunto, mensaje, usuarioLinde);
        }

        /// <summary>
        /// Método para crear un mensaje
        /// </summary>
        /// <param name="idSesion">Identificador de la sesión al cual se le enviará el mensaje</param>
        /// <param name="asunto">texto del asunto del mensaje</param>
        /// <param name="mensaje">texto del mensaje enviado</param>
        /// <param name="adjunto">Ubicación temporal del archivo adjunto</param>
        /// <param name="usuarioLinde">Usuario quien desarrolla la operción</param>
        /// <returns></returns>
        public static bool CrearMensaje(int idSesion, string asunto, string mensaje, string adjunto, string usuarioLinde)
        {
            return new Dalc.Mensaje().Crear(idSesion, asunto, mensaje, adjunto, usuarioLinde);
        }

        public static bool CrearMensaje(string asunto, string mensaje, string usuarioLinde)
        {
            return new Dalc.Mensaje().Crear(asunto, mensaje, usuarioLinde);
        }

        /// <summary>
        /// Método para cambiar el estado de un mensaje a leido
        /// </summary>
        /// <param name="idMensaje">Id del mensaje a cambiar el estado</param>
        /// <returns>True si el estado es cambiado de lo contrario False</returns>
        public static bool LeerMensaje(int idMensaje)
        {
            return new Dalc.Mensaje().ActualizarEstado(idMensaje);
        }

        /// <summary>
        /// Método que retorna los mensajes no leidos del usuario
        /// </summary>
        /// <param name="idSesion"></param>
        /// <returns>La listade mensajes del usuario que no han sido leido aún</returns>
        public static List<Objetos.Mensaje> ListarMensajes(int idSesion)
        {
            Utilidades.Log.EscribirLog("Listar Mensajes. id Sesion -> " + idSesion);
            return new Dalc.Mensaje().ListarMensajes(idSesion);
        }

        /// <summary>
        /// Método que retorna los mensajes no leidos del usuario
        /// </summary>
        /// <param name="idSesion"></param>
        /// <returns>La listade mensajes del usuario que no han sido leido aún</returns>
        public static Objetos.Sesion ObtenerUsuarioIdMensaje(int idMensaje)
        {
            return new Dalc.Mensaje().ObtenerUsuarioIdMensaje(idMensaje);
        }

        /// <summary>
        /// Método que retorna los pagos asignados a una empresa
        /// </summary>
        /// <param name="idEmp">Entero que representa el ide de una empresa</param>
        /// <returns>Listado del general de pagos</returns>
        public static List<Objetos.PagoGeneral> ObtenerGeneralDePagos(int idEmp, string fInicial, string fFinal, string documento, string nit)
        {
            Dalc.Pago pago = new Dalc.Pago();
            //pago.ActualizaHuerfanos(idEmp);
            return pago.ListarPagosGenerales(idEmp, fInicial, fFinal, documento, nit);
        }

        /// <summary>
        /// Método que retorna los pagos asignados a una empresa
        /// </summary>
        /// <param name="idEmp">Entero que representa el ide de una empresa</param>
        /// <returns>Listado del general de pagos</returns>
        public static List<Objetos.PagoGeneral> ObtenerGeneralDePagosDoc(int idEmp, string documento)
        {
            Dalc.Pago pago = new Dalc.Pago();
            //pago.ActualizaHuerfanos(idEmp);
            return pago.ListarPagosGeneralesDoc(idEmp, documento);
        }






        /// <summary>
        /// Obtiene el valor del pago 
        /// </summary>
        /// <param name="referencia">Referencia de pago del sistema</param>
        /// <param name="monto">Monto original de la referencia</param>
        /// <returns></returns>
        public static double ObtenerValorAPagar(string referencia, double monto)
        {
            return new Dalc.Pago().ValorAPagar(referencia, monto);
        }

        /// <summary>
        /// Obtiene el consecutivo del detalle del pago
        /// </summary>
        /// <param name="referencia">Referencia del pago</param>
        /// <param name="monto">Monto de la referencia del pago</param>
        /// <returns></returns>
        public static int ObtenerConsecutivo(string referencia, double monto)
        {
            return new Dalc.Pago().ConsecutivoValorAPagar(referencia, monto);
        }

        public static bool RegistrarPagoPrincipal(string referencia, double monto)
        {
            bool salida = false;
            salida = new Dalc.Pago().GuardarPagoPrincipal(referencia);
            return salida;
        }

        public static bool RegistrarPagoPrincipalMultipago(string referencia, double monto, string maestro = "")
        {
            bool salida = false;
            salida = new Dalc.Pago().GuardarPagoPrincipal(referencia, true, maestro);
            return salida;
        }

        public static bool EsDocumentoMultipago(string documento)
        {
            bool salida = false;
            salida = new Dalc.Pago().BuscarMultipago(documento);
            return salida;
        }


        public static bool RegistrarPagoDetalle(string transaccion, string referencia, double monto, int metodo = 1)
        {
            bool salida = false;

            var pag = new Dalc.Pago();

            if (pag.VerificarPagoDetalle(referencia))
            {

                double comision = 0;
                double xValor = monto;
                //comision = Utilidades.Calculo.Calcular(xValor, metodo);
                string doc = referencia.Substring(0, referencia.IndexOf("_"));

                comision = pag.ValorComisionReal(doc);

                Utilidades.Log.EscribirLog("Referencia: " + referencia + ",  xValor:" + xValor.ToString() + ", metodo:" + metodo + ", comision:" + comision.ToString());

                salida = pag.ActualizaPagoDetalle(transaccion, referencia, monto, metodo, comision);
            }
            else
            {
                salida = pag.GuardarPagoDetalle(transaccion, referencia, monto);
            }

            return salida;
        }

        public static List<Objetos.CargoPago> ListaCargoPago()
        {
            return new Dalc.Pago().ListaCargoPago();
        }

        public static Objetos.ObjetoNit ObtenerNit(string usuario)
        {
            //string quote = "\"";
            string quote = "'";
            var salida = new Dalc.Pago().ObtenerNit(usuario);

            Objetos.ObjetoNit oNit = new Objetos.ObjetoNit()
            {
                Nit = salida,
            };
            //Use of JsonConvert.SerializeObject()
            //string jsonString = JsonConvert.SerializeObject(oNit);

            //salida = jsonString;
            return oNit;
        }

        public static double ObtenerNuevoValor(int id, double valor)
        {
            return new Dalc.Pago().ListaValorCargoPago(id, valor);
        }

        public static int ObtenerIdSesionDocumento(string documento)
        {
            return new Dalc.Pago().ObtenerIdDocumento(documento);
        }

        public static bool ActualizarPagos()
        {
            //1. Traer lista de pagos pendientes
            var lista = new Dalc.Pago().ListaPagosPendientes();
            return true;
        }

        public static void ListaEntidadesPSE()
        {
            new EntidadesPSE().ListarEntidades();
        }


        public static bool RealizarPagoTDC(string correo, string tdc, int cvc, int mes, int anho, string nombre, int cuotas, string monto, string referencia)
        {
            bool salida = false;
            double _monto = double.Parse(monto);
            var token = new Wompi.Token().GenerarToken();
            var tTdc = new Wompi.Tdc().TokenTDC(correo, tdc, cvc, mes, anho, nombre);
            if (tTdc == "")
            {
                Utilidades.Log.EscribirLog("No se pudo generar token para la TDC " + tdc + ".");
                return false;
            }
            var mPago = new Wompi.PagoTdc().MetodoDePago(tTdc, cuotas);
            var idPago = new Wompi.OrigenPago().IdOrigenPago("CARD", token, tTdc, correo);

            var objetoPagoCompleto = new Wompi.PagoCompleto();

            objetoPagoCompleto.acceptance_token = new Wompi.Token().GenerarToken();
            objetoPagoCompleto.amount_in_cents = _monto;
            objetoPagoCompleto.currency = "COP";
            objetoPagoCompleto.customer_email = correo;

            PaymentMethod p = new PaymentMethod();
            p.type = "CARD";
            p.token = new Wompi.Tdc().TokenTDC(correo, tdc, cvc, mes, anho, nombre);
            p.installments = cuotas;

            objetoPagoCompleto.payment_method = p;

            objetoPagoCompleto.payment_source_id = int.Parse(idPago);
            objetoPagoCompleto.redirect_url = "https://mitienda.com.co/pago/resultado";
            objetoPagoCompleto.reference = referencia;

            Wompi.CompletarTDC pag = new Wompi.CompletarTDC();
            pag.CompletartDatos(ref objetoPagoCompleto);

            salida = pag.RealizarPago(objetoPagoCompleto);
            if (salida)
            {
                CompletarMultipagosTDC(referencia, "CARD", correo, tdc, cvc, mes, anho, nombre, cuotas, monto);
                int idx = -1;
                idx = referencia.IndexOf("_");
                var refe = referencia;
                if (idx > 0)
                {
                    refe = referencia.Substring(0, idx);
                }
                bool esMultipago = new Dalc.Pago().BuscarMultipago(referencia);
                if (esMultipago)
                {

                    //se debe hacer un bucle con las referencias
                    List<Utilidades.Calculo.Datos> info = new List<Utilidades.Calculo.Datos>();
                    info = Utilidades.Calculo.ObtenerMetodosPagoMultipago(refe);
                    int inicio = 0;
                    double vCom = 0;
                    foreach (var inf in info)
                    {

                        Utilidades.Log.EscribirLog("Analisis Multipago " + inf.Referencia + ", Monto: $" + inf.MontoPago + ", TipoPago:" + inf.TipoPago + ", inicio:" + inicio);

                        if (inicio == 0)
                        {
                            var porc = Servicios.ListaCargoPago().Where(x => x.Id == 2).ToList().First();
                            vCom = porc.ComisionP;
                            inicio++;
                        }
                        double valorTDC = 0;// Math.Round(inf.MontoPago * vCom, 0);
                        Utilidades.Log.EscribirLog("Analisis Multipago ---> Comision:" + valorTDC.ToString());

                        new Dalc.Pago().ActualizaPagoDetalle(inf.Referencia, 2, valorTDC);
                        Utilidades.Log.EscribirLog("Analisis Multipago " + inf.Referencia + ", Monto: $" + inf.MontoPago + ", comision: $" + valorTDC);
                    }

                }

            }


            return salida;
        }

        public static bool RealizarPagoTDD(string correo, string tdc, int cvc, int mes, int anho, string nombre, int cuotas, string monto, string referencia)
        {
            bool salida = false;
            double _monto = double.Parse(monto);
            var token = new Wompi.Token().GenerarToken();
            var tTdc = new Wompi.Tdc().TokenTDC(correo, tdc, cvc, mes, anho, nombre);
            if (tTdc == "")
            {
                Utilidades.Log.EscribirLog("No se pudo generar token para la TDC " + tdc + ".");
                return false;
            }
            var mPago = new Wompi.PagoTdc().MetodoDePago(tTdc, cuotas);
            var idPago = new Wompi.OrigenPago().IdOrigenPago("CARD", token, tTdc, correo);

            var objetoPagoCompleto = new Wompi.PagoCompleto();

            objetoPagoCompleto.acceptance_token = new Wompi.Token().GenerarToken();
            objetoPagoCompleto.amount_in_cents = _monto;
            objetoPagoCompleto.currency = "COP";
            objetoPagoCompleto.customer_email = correo;

            PaymentMethod p = new PaymentMethod();
            p.type = "CARD";
            p.token = new Wompi.Tdc().TokenTDC(correo, tdc, cvc, mes, anho, nombre);
            p.installments = cuotas;

            objetoPagoCompleto.payment_method = p;

            objetoPagoCompleto.payment_source_id = int.Parse(idPago);
            objetoPagoCompleto.redirect_url = "https://mitienda.com.co/pago/resultado";
            objetoPagoCompleto.reference = referencia;

            Wompi.CompletarTDC pag = new Wompi.CompletarTDC();
            pag.CompletartDatos(ref objetoPagoCompleto);

            salida = pag.RealizarPago(objetoPagoCompleto);
            if (salida)
            {
                CompletarMultipagosTDC(referencia, "CARD", correo, tdc, cvc, mes, anho, nombre, cuotas, monto);
                int idx = -1;
                idx = referencia.IndexOf("_");
                var refe = referencia;
                if (idx > 0)
                {
                    refe = referencia.Substring(0, idx);
                }
                bool esMultipago = new Dalc.Pago().BuscarMultipago(referencia);
                if (esMultipago)
                {

                    //se debe hacer un bucle con las referencias
                    List<Utilidades.Calculo.Datos> info = new List<Utilidades.Calculo.Datos>();
                    info = Utilidades.Calculo.ObtenerMetodosPagoMultipago(refe);
                    int inicio = 0;
                    double vCom = 0;
                    foreach (var inf in info)
                    {

                        Utilidades.Log.EscribirLog("Analisis Multipago " + inf.Referencia + ", Monto: $" + inf.MontoPago + ", TipoPago:" + inf.TipoPago + ", inicio:" + inicio);

                        if (inicio == 0)
                        {
                            var porc = Servicios.ListaCargoPago().Where(x => x.Id == 2).ToList().First();
                            vCom = porc.ComisionP;
                            inicio++;
                        }
                        double valorTDC = 0;// Math.Round(inf.MontoPago * vCom, 0);
                        Utilidades.Log.EscribirLog("Analisis Multipago ---> Comision:" + valorTDC.ToString());

                        new Dalc.Pago().ActualizaPagoDetalle(inf.Referencia, 2, valorTDC);
                        Utilidades.Log.EscribirLog("Analisis Multipago " + inf.Referencia + ", Monto: $" + inf.MontoPago + ", comision: $" + valorTDC);
                    }

                }

            }


            return salida;
        }

        private int ValidarTel(string tel)
        {
            try
            {
                return int.Parse(tel);
            }
            catch
            {
                return 3607000;
            }
        }

        public static bool RealizarPagoNequi(string telefono, string monto, string referencia)
        {
            bool salida = false;
            double _monto = double.Parse(monto);

            var p = new Wompi.Nequi(telefono);
            string token = p.TokenNequi();



            //var c = .Contenido();
            //p.phone_number = telefono;

            //objetoPagoCompleto.payment_method = p;

            //objetoPagoCompleto.redirect_url = "https://mitienda.com.co/pago/resultado";
            //objetoPagoCompleto.reference = referencia;

            //Wompi.CompletarTDC pag = new Wompi.CompletarTDC();
            //pag.CompletartDatos(ref objetoPagoCompleto);
            //salida = pag.RealizarPago(objetoPagoCompleto);
            //if (salida)
            //{
            //    CompletarMultipagosPSE(referencia, "PSE", correo, tipoUsuario, tipoId, identificacion, banco, observacion, monto);
            //    int idx = -1;
            //    idx = referencia.IndexOf("_");
            //    var refe = referencia;
            //    if (idx > 0)
            //    {
            //        refe = referencia.Substring(0, idx);
            //    }
            //    bool esMultipago = new Dalc.Pago().BuscarMultipago(referencia);
            //    if (esMultipago)
            //    {

            //        //se debe hacer un bucle con las referencias
            //        List<Utilidades.Calculo.Datos> info = new List<Utilidades.Calculo.Datos>();
            //        info = Utilidades.Calculo.ObtenerMetodosPagoMultipago(refe);
            //        double inicio = 0;
            //        double vCom = 0;
            //        foreach (var inf in info)
            //        {
            //            if (inicio == 0)
            //            {
            //                var porc = Servicios.ListaCargoPago().Where(x => x.Id == 1).ToList().First();
            //                vCom = porc.ComisionV;
            //                inicio++;
            //            }

            //            //double valorTDC = inf.MontoPago + vCom;
            //            double valorTDC = 0;
            //            new Dalc.Pago().ActualizaPagoDetalle(inf.Referencia, 1, valorTDC);
            //            Utilidades.Log.EscribirLog("Analisis Multipago " + inf.Referencia + ", Monto: $" + inf.MontoPago + ", comision: $" + valorTDC);
            //        }
            //    }
            //}

            return salida;
        }

        public static bool RealizarPagoPSE(string correo, int tipoUsuario, string tipoId, string identificacion, string banco, string observacion, string monto, string referencia)
        {
            bool salida = false;
            double _monto = double.Parse(monto);
            var mPago = new Wompi.PagoTdc();

            var objetoPagoCompleto = new Wompi.PSE.PagoCompleto();


            objetoPagoCompleto.acceptance_token = new Wompi.Token().GenerarToken();
            objetoPagoCompleto.amount_in_cents = _monto;
            objetoPagoCompleto.currency = "COP";
            objetoPagoCompleto.customer_email = correo;

            var p = new Wompi.PSE.PaymentMethod();
            p.type = "PSE";
            p.user_type = tipoUsuario.ToString();
            p.user_legal_id_type = tipoId;
            p.user_legal_id = identificacion;
            p.financial_institution_code = banco;
            p.payment_description = observacion;

            objetoPagoCompleto.payment_method = p;

            objetoPagoCompleto.redirect_url = "https://mitienda.com.co/pago/resultado";
            objetoPagoCompleto.reference = referencia;

            Wompi.CompletarTDC pag = new Wompi.CompletarTDC();
            pag.CompletartDatos(ref objetoPagoCompleto);
            salida = pag.RealizarPago(objetoPagoCompleto);
            if (salida)
            {
                CompletarMultipagosPSE(referencia, "PSE", correo, tipoUsuario, tipoId, identificacion, banco, observacion, monto);
                int idx = -1;
                idx = referencia.IndexOf("_");
                var refe = referencia;
                if (idx > 0)
                {
                    refe = referencia.Substring(0, idx);
                }
                bool esMultipago = new Dalc.Pago().BuscarMultipago(referencia);
                if (esMultipago)
                {

                    //se debe hacer un bucle con las referencias
                    List<Utilidades.Calculo.Datos> info = new List<Utilidades.Calculo.Datos>();
                    info = Utilidades.Calculo.ObtenerMetodosPagoMultipago(refe);
                    double inicio = 0;
                    double vCom = 0;
                    foreach (var inf in info)
                    {
                        if (inicio == 0)
                        {
                            var porc = Servicios.ListaCargoPago().Where(x => x.Id == 1).ToList().First();
                            vCom = porc.ComisionV;
                            inicio++;
                        }

                        //double valorTDC = inf.MontoPago + vCom;
                        double valorTDC = 0;
                        new Dalc.Pago().ActualizaPagoDetalle(inf.Referencia, 1, valorTDC);
                        Utilidades.Log.EscribirLog("Analisis Multipago " + inf.Referencia + ", Monto: $" + inf.MontoPago + ", comision: $" + valorTDC);
                    }
                }
            }

            return salida;
        }

        public static bool RealizarPagoTrasnfer(string correo, int tipoUsuario, string tipoId, string identificacion, string banco, string observacion, string monto, string referencia)
        {
            bool salida = false;
            double _monto = double.Parse(monto);
            var mPago = new Wompi.PagoTdc();

            var objetoPagoCompleto = new Wompi.PagoCompletoTransfer.PagoCompleto();


            objetoPagoCompleto.acceptance_token = new Wompi.Token().GenerarToken();
            objetoPagoCompleto.amount_in_cents = _monto;
            objetoPagoCompleto.currency = "COP";
            objetoPagoCompleto.customer_email = correo;

            var p = new Wompi.PagoCompletoTransfer.PaymentMethod();
            p.type = "BANCOLOMBIA_TRANSFER";
            p.user_type = "PERSON";
            p.user_legal_id_type = tipoId;
            p.user_legal_id = identificacion;
            p.financial_institution_code = banco;
            p.payment_description = observacion;
            p.sandbox_status = "APPROVED";

            objetoPagoCompleto.payment_method = p;

            objetoPagoCompleto.redirect_url = "https://mitienda.com.co/pago/resultado";
            objetoPagoCompleto.reference = referencia;

            Wompi.CompletarTDC pag = new Wompi.CompletarTDC();
            pag.CompletartDatos(ref objetoPagoCompleto);
            salida = pag.RealizarPago(objetoPagoCompleto);


            if (salida)
            {
                CompletarMultipagosPSE(referencia, "PSE", correo, tipoUsuario, tipoId, identificacion, banco, observacion, monto);
                int idx = -1;
                idx = referencia.IndexOf("_");
                var refe = referencia;
                if (idx > 0)
                {
                    refe = referencia.Substring(0, idx);
                }
                bool esMultipago = new Dalc.Pago().BuscarMultipago(referencia);
                if (esMultipago)
                {

                    //se debe hacer un bucle con las referencias
                    List<Utilidades.Calculo.Datos> info = new List<Utilidades.Calculo.Datos>();
                    info = Utilidades.Calculo.ObtenerMetodosPagoMultipago(refe);

                    double inicio = 0;
                    double vCom = 0;
                    foreach (var inf in info)
                    {


                        if (inicio == 0)
                        {
                            var porc = Servicios.ListaCargoPago().Where(x => x.Id == 4).ToList().First();
                            vCom = porc.ComisionV;
                            inicio++;
                        }

                        //double valorTDC = inf.MontoPago + vCom;
                        double valorTDC = 0;// inf.MontoPago + vCom;

                        new Dalc.Pago().ActualizaPagoDetalle(inf.Referencia, 4, valorTDC);
                        Utilidades.Log.EscribirLog("Analisis Multipago " + inf.Referencia + ", Monto: $" + inf.MontoPago + ", comision: $" + valorTDC);
                    }

                    //double v = Utilidades.Calculo.ObtenerValorMultipago(4, refe);
                    //new Dalc.Pago().ActualizaPagoDetalle(referencia, 4, v);

                    //List<Utilidades.Calculo.Datos> info = new List<Utilidades.Calculo.Datos>();
                    //info = Utilidades.Calculo.ObtenerMetodosPagoMultipago(refe);
                    //double comisionN = 0;

                    //foreach (var i in info)
                    //{
                    //    if (i.TipoPago != 0)
                    //    {
                    //        var elemento = Servicios.ListaCargoPago().Where(x => x.Id == i.TipoPago).ToList().First();

                    //        var montoN = elemento.ComisionV;
                    //        var porceN = elemento.ComisionP;
                    //        comisionN = (i.MontoPagp / (1 + porceN)) + montoN;

                    //        Utilidades.Log.EscribirLog("Informacion pago con  " + i.MontoPagp);
                    //        if (i.MontoPagp != 0)
                    //        {
                    //            Utilidades.Calculo.FixComision(comisionN, i.Referencia, i.MontoPagp - comisionN);
                    //            Utilidades.Calculo.FixComision(i.MontoPagp - comisionN, i.Referencia, comisionN);
                    //        }
                    //    }

                    //}
                }

            }
            return salida;
        }

        public static void CompletarMultipagosTDC(string referencia, string metodoPago, string correo, string tdc, int cvc, int mes, int anho, string nombre, int cuotas, string monto)
        {
            //1. Valida si es Multipago referencia
            var pag = new Dalc.Pago();
            var esMultipago = false;

            try
            {
                esMultipago = pag.BuscarMultipago(referencia);
                if (esMultipago)
                {
                    //2. Debe listar a todos las las referencias hijas y anviar el pago 
                    var lista = pag.ListarPagosMultipagos(referencia);
                    double dd = 0;
                    foreach (var l in lista)
                    {
                        var com = referencia.Substring(0, 14);
                        if (com != l.Documento)
                        {
                            var det = new Objetos.PagoDetalle();
                            var conse = ObtenerConsecutivo(l.Documento, l.MontoDocumento);
                            double pago = 0;
                            pago = ObtenerValorAPagar(l.Documento, l.MontoDocumento);
                            if (pago == 0)
                                pago = l.MontoDocumento;
                            RegistrarPagoDetalle("", l.Documento.ToString() + "_" + conse, pago, 2);
                            dd += pago;
                        }
                    }
                    RegistrarPagoDetalle("", referencia, (double.Parse(monto) / 100) - dd, 2);
                }
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog("Completar Multipago: " + ex.ToString());
            }
        }

        public static void CompletarMultipagosPSE(string referencia, string metodoPago, string correo, int tipoUsuario, string tipoId, string identificacion, string banco, string observacion, string monto)
        {
            //1. Valida si es Multipago referencia
            var pag = new Dalc.Pago();
            var esMultipago = false;

            try
            {
                esMultipago = pag.BuscarMultipago(referencia);
                if (esMultipago)
                {
                    //2. Debe listar a todos las las referencias hijas y anviar el pago 
                    var lista = pag.ListarPagosMultipagos(referencia);
                    double dd = 0;
                    foreach (var l in lista)
                    {
                        var com = referencia.Substring(0, 14);
                        if (com != l.Documento)
                        {
                            var det = new Objetos.PagoDetalle();
                            var conse = ObtenerConsecutivo(l.Documento, l.MontoDocumento);
                            double pago = 0;
                            pago = ObtenerValorAPagar(l.Documento, l.MontoDocumento);
                            if (pago == 0)
                                pago = l.MontoDocumento;
                            RegistrarPagoDetalle("", l.Documento.ToString() + "_" + conse, pago, 1);
                            dd += pago;
                        }
                    }
                    RegistrarPagoDetalle("", referencia, (double.Parse(monto) / 100) - dd, 1);
                }
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog("Completar Multipago: " + ex.ToString());
            }
        }

        public static string ObtenerUsuarioCorreo(string correo)
        {
            var usu = new Dalc.Sesion().ObtenerUsuarioCorreo(correo);
            return usu;
        }

        public static bool CrearUsuario(string mail, string usuario, string pais, string empresa, string identificacion)
        {
            return new Dalc.CambioPassword().CrearUsuario(mail, usuario, pais, empresa, identificacion);

        }

        public static double TotalPagosDetalle(string documento)
        {
            double s = 0;
            s = new Dalc.Pago().TotalDocumentoDetalle(documento);
            return s;
        }
    }
}
