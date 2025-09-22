using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Dalc
{
    class Pago
    {
        public void ValoresComision(string documento, ref double porcentaje, ref double valor) {
            string sql = @"select car.comision_p, car.comision_v 
                            from pah_pago_detalle det2 INNER JOIN cargos_pago car on (det2.ID_METODOPAGO = car.id_pago)  
                            where det2.id in (
                                                    select max(det.id) as id
                                                    from pah_pago_detalle det
                                                    where id_pago in (select id 
                                                                    from pah_pago p
                                                                    where p.id_enlace = :P0)
                                                    group by det.id_pago)
                                   and DET2.ID_METODOPAGO != 0";

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", documento));

                    var d = com.ExecuteReader();

                    while (d.Read()) {
                        porcentaje = double.Parse(d["comision_p"].ToString());
                        valor = double.Parse(d["comision_v"].ToString());
                    }

                    com.Dispose();
                    con.Close();
                }
                return;
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                porcentaje = 0;
                valor = 0;
            }
            return;
        }

        public double ValorComisionReal(string documento)
        {
            double salida = 0;
            string sql = @"SELECT MONTO, ID_METODO,
CASE
    WHEN C.ID_PAGO = 2 THEN P.MONTO - ROUND(P.MONTO/ (1+COMISION_P),0)
    WHEN COMISION_P = 0  AND C.ID_PAGO = 1 THEN C.COMISION_V 
    WHEN COMISION_P = 0  AND C.ID_PAGO = 4 THEN C.COMISION_V 
    ELSE 0
END COMISION
FROM 
(
SELECT SUM(D.MONTO) MONTO, MAX(NVL(ID_METODOPAGO,0)) ID_METODO
FROM USR_PAYMENT.PAH_PAGO_DETALLE D
WHERE 1= 1 
AND ID IN (
SELECT MAX(ID) FROM USR_PAYMENT.PAH_PAGO_DETALLE 
WHERE 1=1
AND (ID_PAGO IN (SELECT ID FROM USR_PAYMENT.PAH_PAGO WHERE ID_ENLACE = :P0)
OR REFERENCIA LIKE :P0||'%')
GROUP BY ID_PAGO
)) P, USR_PAYMENT.CARGOS_PAGO C 
WHERE 1=1
AND P.ID_METODO = C.ID_PAGO(+)";

            Utilidades.Log.EscribirLog("ValorComisionReal " + documento + " Con SQL:"+ sql);

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", documento));

                    var d = com.ExecuteReader();

                    while (d.Read())
                    {
                        salida = double.Parse(d["COMISION"].ToString());
                    }

                    com.Dispose();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog("Error " + documento + ": \n" + ex.ToString());
            }
            return salida;
        }




        public bool ActualizaHuerfanos(int empId) {
            bool salida = false;
            string sql = @"UPDATE PAH_PAGO 
                            SET ID_ENLACE = NULL
                            WHERE ID_ENLACE IN ( 
                                                select C.DOCUMENTO 
                                                from USR_PAYMENT.PAH_PAGO C, USR_PAYMENT.PAH_PAGO_detalle D 
                                                where 1=1
                                                    AND C.ID = D.ID_PAGO(+)
                                                    AND C.ID_ENLACE IS NOT NULL
                                                    AND D.MONTO = 0 )";

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    var d = com.ExecuteNonQuery();

                    salida = (d >= 0);

                    com.Dispose();
                    con.Close();
                }
                return salida;
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                salida = false; 
            }

            return salida;
        }

        public List<Objetos.PagoGeneral> ListarPagosGenerales(int empId, string fInicial, string fFinal, string documento, string nit) {
            List<Objetos.PagoGeneral> salida = new List<Objetos.PagoGeneral>();
            string sql = "";
            if (empId != 0)
            {
                sql = @"select  VISTA.EMPID,
VISTA.DOCUMENTO, VISTA.VALOR AS MONTO, NVL((VISTA.VALOR - (CASE WHEN (PAGOS.porcentaje_pago)<0 THEN 0 ELSE (PAGOS.porcentaje_pago) END)), VISTA.VALOR) AS PORCENTAJE_PAGO, VISTA.FEC_EMI AS FECHA, DECODE(VISTA.EMPID,15200,  'Oxigenos de Colombia',DECODE(VISTA.EMPID, 15270, 'Líquido carbónico', 'Praxair Gases Industriales')) AS EMPRESA 
from SPV_CART_PAGOS_ONLINE VISTA
     LEFT JOIN (
                    select sesion.empid, pago.documento, monto, deta.valor-deta.comision  as porcentaje_pago, deta.comision as comision, pago.id_enlace  
                    from pah_sesion sesion 
                         left join pah_pago pago on (sesion.id = pago.id_sesion)
                         left join (select id_pago, sum(monto) as valor, sum(COMISION) as comision
                                    from pah_pago_detalle
                                    group by id_pago) deta on (pago.id = deta.id_pago) 
                    where sesion.empid is not null) PAGOS
                    ON (VISTA.EMPID = PAGOS.EMPID AND VISTA.DOCUMENTO = PAGOS.DOCUMENTO)
WHERE VISTA.EMPID = :P0 and IDENTIFICACION = :P1 AND ((VISTA.VALOR - PAGOS.porcentaje_pago) >0 OR (VISTA.VALOR - PAGOS.porcentaje_pago) IS NULL ) and PAGOS.id_enlace IS NULL";
            }
            else {
                sql = @"select  VISTA.EMPID,
VISTA.DOCUMENTO, VISTA.VALOR AS MONTO, NVL((VISTA.VALOR - (CASE WHEN (PAGOS.porcentaje_pago)<0 THEN 0 ELSE (PAGOS.porcentaje_pago) END)), VISTA.VALOR) AS PORCENTAJE_PAGO, VISTA.FEC_EMI AS FECHA, DECODE(VISTA.EMPID,15200,  'Oxigenos de Colombia',DECODE(VISTA.EMPID, 15270, 'Líquido carbónico', 'Praxair Gases Industriales')) AS EMPRESA 
from USR_PAYMENT.SPV_CART_PAGOS_ONLINE VISTA
     LEFT JOIN (
                    select sesion.empid, pago.documento, monto, deta.valor-deta.comision  as porcentaje_pago, deta.comision as comision, pago.id_enlace  
                    from pah_sesion sesion 
                         left join pah_pago pago on (sesion.id = pago.id_sesion)
                         left join (select id_pago, sum(monto) as valor, sum(COMISION) as comision  
                                    from pah_pago_detalle
                                    group by id_pago) deta on (pago.id = deta.id_pago) 
                    where sesion.empid is not null) PAGOS
                    ON (VISTA.EMPID = PAGOS.EMPID AND VISTA.DOCUMENTO = PAGOS.DOCUMENTO)
WHERE VISTA.EMPID <> :P0 and IDENTIFICACION = :P1 AND ((VISTA.VALOR - PAGOS.porcentaje_pago) >0 OR (VISTA.VALOR - PAGOS.porcentaje_pago) IS NULL ) and PAGOS.id_enlace IS NULL";

            }
            

            //if (documento != null || documento != "") {
            if (documento != "")
            {
                sql += " and VISTA.DOCUMENTO = :P3";
            }
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", empId));
                    com.Parameters.Add(new OracleParameter("P1", nit));
                    if (documento != "")
                    {
                        com.Parameters.Add(new OracleParameter("P3", documento));
                    }
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        double vValor = 0;
                        var s = new Objetos.PagoGeneral();
                        s.EmpId = int.Parse(d.GetString(0));
                        //s.EmpId = d.GetString(0);
                        s.Documento = d.GetString(1);
                        s.Monto = d.GetDouble(2);
                        vValor = d.GetDouble(3);
                        s.Porcentaje = vValor;
                        s.Empresa = d.GetString(5);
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

        public List<Objetos.PagoGeneral> ListarPagosGeneralesDoc(int empId, string documento)
        {
            List<Objetos.PagoGeneral> salida = new List<Objetos.PagoGeneral>();
            string sql = "";
            if (empId != 0)
            {
                sql = @"select  VISTA.EMPID,
VISTA.DOCUMENTO, VISTA.VALOR AS MONTO, NVL((VISTA.VALOR - (CASE WHEN (PAGOS.porcentaje_pago)<0 THEN 0 ELSE (PAGOS.porcentaje_pago) END)), VISTA.VALOR) AS PORCENTAJE_PAGO, VISTA.FEC_EMI AS FECHA, DECODE(VISTA.EMPID,15200,  'Oxigenos de Colombia',DECODE(VISTA.EMPID, 15270, 'Líquido carbónico', 'Praxair Gases Industriales')) AS EMPRESA 
from SPV_CART_PAGOS_ONLINE VISTA
     LEFT JOIN (
                    select sesion.empid, pago.documento, monto, deta.valor-deta.comision  as porcentaje_pago, deta.comision as comision, pago.id_enlace  
                    from pah_sesion sesion 
                         left join pah_pago pago on (sesion.id = pago.id_sesion)
                         left join (select id_pago, sum(monto) as valor, sum(COMISION) as comision
                                    from pah_pago_detalle
                                    group by id_pago) deta on (pago.id = deta.id_pago) 
                    where sesion.empid is not null) PAGOS
                    ON (VISTA.EMPID = PAGOS.EMPID AND VISTA.DOCUMENTO = PAGOS.DOCUMENTO)
WHERE VISTA.EMPID = :P0 AND ((VISTA.VALOR - PAGOS.porcentaje_pago) >0 OR (VISTA.VALOR - PAGOS.porcentaje_pago) IS NULL ) and PAGOS.id_enlace IS NULL";
            }
            else
            {
                sql = @"select  VISTA.EMPID,
VISTA.DOCUMENTO, VISTA.VALOR AS MONTO, NVL((VISTA.VALOR - (CASE WHEN (PAGOS.porcentaje_pago)<0 THEN 0 ELSE (PAGOS.porcentaje_pago) END)), VISTA.VALOR) AS PORCENTAJE_PAGO, VISTA.FEC_EMI AS FECHA, DECODE(VISTA.EMPID,15200,  'Oxigenos de Colombia',DECODE(VISTA.EMPID, 15270, 'Líquido carbónico', 'Praxair Gases Industriales')) AS EMPRESA 
from USR_PAYMENT.SPV_CART_PAGOS_ONLINE VISTA
     LEFT JOIN (
                    select sesion.empid, pago.documento, monto, deta.valor-deta.comision  as porcentaje_pago, deta.comision as comision, pago.id_enlace  
                    from pah_sesion sesion 
                         left join pah_pago pago on (sesion.id = pago.id_sesion)
                         left join (select id_pago, sum(monto) as valor, sum(COMISION) as comision  
                                    from pah_pago_detalle
                                    group by id_pago) deta on (pago.id = deta.id_pago) 
                    where sesion.empid is not null) PAGOS
                    ON (VISTA.EMPID = PAGOS.EMPID AND VISTA.DOCUMENTO = PAGOS.DOCUMENTO)
WHERE VISTA.EMPID <> :P0 AND ((VISTA.VALOR - PAGOS.porcentaje_pago) >0 OR (VISTA.VALOR - PAGOS.porcentaje_pago) IS NULL ) and PAGOS.id_enlace IS NULL";

            }


            //if (documento != null || documento != "") {
            if (documento != "")
            {
                sql += " and VISTA.DOCUMENTO = :P3";
            }
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", empId));
                    com.Parameters.Add(new OracleParameter("P3", documento));
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        double vValor = 0;
                        var s = new Objetos.PagoGeneral();
                        s.EmpId = int.Parse(d.GetString(0));
                        //s.EmpId = d.GetString(0);
                        s.Documento = d.GetString(1);
                        s.Monto = d.GetDouble(2);
                        vValor = d.GetDouble(3);
                        s.Porcentaje = vValor;
                        s.Empresa = d.GetString(5);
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

        public double ValorAPagar(string referencia, double valor) {
            double salida = 0;
            bool encontrado = false;
            string sql = @"select pago.monto - sum(detalle.monto - detalle.comision) as aPagar
from pah_pago pago
     inner
join pah_pago_detalle detalle on (pago.id = detalle.id_pago and pago.documento = :P0 AND pago.monto = :P1)
group by pago.monto";
                Utilidades.Conexion c = new Utilidades.Conexion();
            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", referencia));
                    com.Parameters.Add(new OracleParameter("P1", valor));
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        encontrado = true;
                        salida = d.GetDouble(0);
                        if (salida > valor)
                            salida = valor;
                    }
                    com.Dispose();
                    con.Close();

                    if (!encontrado) {
                        salida = ValorAPagarPorMonto(referencia, valor);
                    }
                }
                return salida;
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return valor;
            }
        }

        private double ValorAPagarPorMonto(string referencia, double valor) {
            double salida = 0;
            string sql = @"select valor
from USR_PAYMENT.SPV_CART_PAGOS_ONLINE VISTA
where DOCUMENTO = :P0  ";
            Utilidades.Conexion c = new Utilidades.Conexion();
            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", referencia));
                    //com.Parameters.Add(new OracleParameter("P1", valor));
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        salida = d.GetDouble(0);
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

        public int ConsecutivoValorAPagar(string referencia, double valor)
        {
            int salida = 0;
            bool encontrado = false;
            string sql = @"SELECT count(detalle.id)+1 FROM pah_pago pago inner join pah_pago_detalle detalle on (pago.id = detalle.id_pago) where pago.documento = :P0 ";
            Utilidades.Conexion c = new Utilidades.Conexion();
            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", referencia));
                    //com.Parameters.Add(new OracleParameter("P1", valor));
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        encontrado = true;
                        salida = d.GetInt32(0);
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

        public bool GuardarPagoYDetalle(string transaccion, string referencia, double monto) {
            //guardar o verificar el encabezado del pago
            string documento = referencia.Substring(0, referencia.IndexOf('_'));
            return true;
        }

        public bool VerificarPagoDetalle(string documento) {
            bool encontrado = false;
            string sql = @"SELECT count(detalle.id) as C FROM pah_pago_detalle detalle where referencia = :P0 ";
            Utilidades.Conexion c = new Utilidades.Conexion();
            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", documento));
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        encontrado = (d.GetInt32(0) > 0);
                    }
                    com.Dispose();
                    con.Close();
                }
                return encontrado;
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return encontrado;
            }
        }

        public bool GuardarPagoDetalle(string transaccion, string documento, double monto)
        {
            var doc = documento.Substring(0, documento.IndexOf('_'));
            bool salida = false;
            var objeto = BuscarPago(doc);
            if (objeto != null)
            {
                var idSesion = SesionId(objeto.EmpId);
                salida = InsertarPagoDetalle(objeto, idSesion, transaccion, documento, monto);
            }
            else
            {
                salida = true;
            }
            return salida;
        }

        public bool GuardarPagoPrincipal(string documento, bool esMultiPago = false, string maestro="") {
            bool salida = false;
            var objeto = BuscarPagoPrincipal(documento);
            if (!ValidarPagoPrincipal(objeto))
            {
                var idSesion = SesionId(objeto.EmpId);
                if (!esMultiPago)
                    salida = InsertarPagoPrincipal(objeto, idSesion);
                else
                    salida = InsertarPagoPrincipal(objeto, idSesion, true, maestro);
            }
            else {
                salida = ActualizaPagoPrincipal(objeto, maestro);
            }
            return salida;
        }

        public int ObtenerIdDocumento(string documento) {
            int salida = -1;
            string sql = @"select id_sesion from pah_sesion where documento = :P0";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", documento));

                    var d = com.ExecuteReader();
                    if (d.Read())
                    {
                        salida = d.GetInt32(0);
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


        private int SesionId(int empId) {
            int salida = -1;
            string sql = @"select id from pah_sesion where empid = :P0";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", empId));

                    var d = com.ExecuteReader();
                    if (d.Read())
                    {
                        salida = d.GetInt32(0);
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

        private bool InsertarPagoDetalle(Objetos.PagoDetalle pago, int sesion, string transaccion, string documento, double monto)
        {
            bool salida = false;
            string sql = @"insert into pah_pago_detalle(ID, ID_PAGO, FECHA, MONTO, REFERENCIA, TRANSACCION, ID_METODOPAGO, COMISION) values(PAH_PAGO_SESION_SEQ.nextval,:P0, sysdate, :P1, :P2, :P3,0,0)";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", pago.IdPago));
                    com.Parameters.Add(new OracleParameter("P1", monto));
                    com.Parameters.Add(new OracleParameter("P2", documento));
                    com.Parameters.Add(new OracleParameter("P3", transaccion));

                    var d = com.ExecuteNonQuery();

                    salida = d > -1;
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

        private int DiferenciaDocumental(string documento, string referencia) {
            int salida = 0;
            string sql = @"SELECT SUM(MONTOC) MONTOC, SUM(MONTOD) MONTOD FROM (SELECT P.ID, DOCUMENTO, EMPRESA, FECHA_VENCIMIENTO, P.MONTO MONTOC, ESTADO, ID_ENLACE, D.MONTO MONTOD, COMISION
                                                                               FROM PAH_PAGO P, PAH_PAGO_DETALLE D
                                                                               WHERE P.ID = D.ID_PAGO AND ID_ENLACE = :P0)";

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", documento));

                    var d = com.ExecuteReader();

                    while (d.Read()) {
                        int cabecera = int.Parse(d[0].ToString());
                        int detalle = int.Parse(d[1].ToString());

                        salida = detalle - cabecera;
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


            return 0;
        }

        public bool ActualizaPagoDetalle(string transaccion, string documento, double valor, int metodo, double comision) {
            bool salida = false;
            var elemento = Servicios.ListaCargoPago().Where(x => x.Id == metodo).ToList().First();
            var monto = elemento.ComisionV;
            var porce = elemento.ComisionP;

            var idx = -1;
            var vDoc = "";

            idx = documento.IndexOf("_");

            if (idx > 0)
            {
                vDoc = documento.Substring(0, idx);
            }
            else {
                vDoc = documento;
            }


            string sql = @"update pah_pago_detalle set monto = :P0, transaccion = :P1, id_metodopago = :P2, comision = :P3  WHERE REFERENCIA = :P4 ";


            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    var t = valor;// (valor - comision);
                    if (t < 0) 
                        com.Parameters.Add(new OracleParameter("P0", 0));
                    else
                        com.Parameters.Add(new OracleParameter("P0", valor));
                    //com.Parameters.Add(new OracleParameter("P0", valor - comision));

                    com.Parameters.Add(new OracleParameter("P1", transaccion));
                    com.Parameters.Add(new OracleParameter("P2", metodo));
                    com.Parameters.Add(new OracleParameter("P3", Math.Round(comision, 0)));
                    com.Parameters.Add(new OracleParameter("P4", documento));

                    var d = com.ExecuteNonQuery();

                    salida = d > -1;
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

        public bool ActualizaPagoDetalle(string documento, int metodo, double comision)
        {
            bool salida = false;
            /*var elemento = Servicios.ListaCargoPago().Where(x => x.Id == metodo).ToList().First();
            var monto = elemento.ComisionV;
            var porce = elemento.ComisionP;

            var idx = -1;
            var vDoc = "";

            idx = documento.IndexOf("_");

            if (idx > 0)
            {
                vDoc = documento.Substring(0, idx);
            }
            else
            {
                vDoc = documento;
            }
            */

            string sql = @"update pah_pago_detalle set comision = :P0  WHERE REFERENCIA = :P1 and comision = 0";
            Utilidades.Log.EscribirLog("ActualizaPagoDetalle documento: " + documento + ", sql:" + sql);

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", comision));
                    com.Parameters.Add(new OracleParameter("P1", documento));

                    var d = com.ExecuteNonQuery();

                    salida = d > -1;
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

        public bool ActualizaPagoDetalleResta(string documento, int metodo, double comision)
        {
            bool salida = false;
            /*var elemento = Servicios.ListaCargoPago().Where(x => x.Id == metodo).ToList().First();
            var monto = elemento.ComisionV;
            var porce = elemento.ComisionP;*/

            var idx = -1;
            var vDoc = "";

            idx = documento.IndexOf("_");

            if (idx > 0)
            {
                vDoc = documento.Substring(0, idx);
            }
            else
            {
                vDoc = documento;
            }


            string sql = @"update pah_pago_detalle set comision = :P0, monto = monto - :P0    WHERE REFERENCIA = :P1 ";


            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", comision));
                    com.Parameters.Add(new OracleParameter("P1", documento));

                    var d = com.ExecuteNonQuery();

                    salida = d > -1;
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


        private bool InsertarPagoPrincipal(Objetos.PagoGeneral pago, int sesion, bool esMultiPago = false, string maestro = "") {
            bool salida = false;
            string sql = "";
            if (!esMultiPago) 
                sql = @"insert into pah_pago values(PAH_PAGO_SEQ.nextval,:P0, :P1, :P2, :P3, :P4, 1, NULL, SYSDATE, null)";
            else
                sql = @"insert into pah_pago values(PAH_PAGO_SEQ.nextval,:P0, :P1, :P2, :P3, :P4, 1, NULL, SYSDATE, :P5)";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", sesion));
                    com.Parameters.Add(new OracleParameter("P1", pago.Documento));
                    com.Parameters.Add(new OracleParameter("P2", pago.EmpId));
                    com.Parameters.Add(new OracleParameter("P3", pago.FechaVencimiento));
                    com.Parameters.Add(new OracleParameter("P4", pago.Monto));

                    if (maestro != "")
                        com.Parameters.Add(new OracleParameter("P5", maestro));

                    var d = com.ExecuteNonQuery();

                    salida = d > -1;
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

        private bool ValidarPagoPrincipal(Objetos.PagoGeneral pago) {
            bool salida = false;
            string sql = @"select count(1) from pah_pago where empresa = :P0 and documento = :P2 AND MONTO = :P3";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", pago.EmpId));
                    com.Parameters.Add(new OracleParameter("P1", pago.Documento));
                    com.Parameters.Add(new OracleParameter("P2", pago.Monto));
                    var d = com.ExecuteReader();
                    if (d.Read())
                    {
                        salida = d.GetInt32(0) > 0;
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

        private bool ActualizaPagoPrincipal(Objetos.PagoGeneral pago, string maestro)
        {

            var s = EsMaestro(pago.Documento);

            if (maestro == "") {
                if (s)
                    maestro = pago.Documento;
            }
            

            bool salida = false;
            string sql = @"update pah_pago set id_enlace  = :P0 where empresa = :P1 and documento = :P2";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", maestro));
                    com.Parameters.Add(new OracleParameter("P1", pago.EmpId));
                    com.Parameters.Add(new OracleParameter("P2", pago.Documento));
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

        private Objetos.PagoGeneral BuscarPagoPrincipal(string documento) {
            Objetos.PagoGeneral salida = null;
            string sql = @"select VISTA.EMPID, VISTA.DOCUMENTO, VISTA.VALOR AS MONTO, VISTA.FEC_VTO AS VENCIMIENTO FROM SPV_CART_PAGOS_ONLINE VISTA WHERE VISTA.DOCUMENTO = :P0 " ;
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", documento.Substring(0, 14) ));
                    var d = com.ExecuteReader();
                    if (d.Read()) {
                        salida = new Objetos.PagoGeneral();
                        salida.EmpId = int.Parse(d.GetString(0));
                        //salida.EmpId = d.GetString(0);
                        salida.Documento = d.GetString(1);
                        salida.Monto = d.GetInt32(2);
                        salida.FechaVencimiento = d.GetDateTime(3);

                    }
                    com.Dispose();
                    con.Close();
                }
                return salida;
            }
            catch (Exception ex)
            {
                salida = null;
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
        }

        private Objetos.PagoDetalle BuscarPago(string documento)
        {
            Objetos.PagoDetalle salida = null;
            string sql = @"SELECT VISTA.ID, VISTA.EMPRESA  FROM PAH_PAGO VISTA WHERE VISTA.DOCUMENTO = :P0";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", documento));
                    var d = com.ExecuteReader();
                    if (d.Read())
                    {
                        salida = new Objetos.PagoDetalle();
                        salida.IdPago = int.Parse(d.GetString(0));
                        salida.EmpId = int.Parse(d.GetString(1));
                    }
                    com.Dispose();
                    con.Close();
                }
                return salida;
            }
            catch (Exception ex)
            {
                salida = null;
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
        }

        public bool BuscarMultipago(string documento)
        {
            bool salida = false;
            int idx = 0;
            idx = documento.IndexOf('_');

            if (idx > 0)
            {
                documento = documento.Substring(0, idx);
            }

            string sql = @"SELECT COUNT(*) AS C  FROM PAH_PAGO VISTA WHERE VISTA.ID_ENLACE = :P0";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", documento));
                    var d = com.ExecuteReader();
                    if (d.Read())
                    {
                        salida = d.GetInt32(0) > 0;
                    }
                    com.Dispose();
                    con.Close();
                }

                return salida;
            }
            catch (Exception ex)
            {
                salida = false;
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
        }
        
        public List<Objetos.CargoPago> ListaCargoPago() {
            List<Objetos.CargoPago> salida = new List<Objetos.CargoPago>();
            Objetos.CargoPago s = new Objetos.CargoPago();
            s.Id = -1;
            s.Tipo = "Seleccione...";
            s.ComisionP = 0;
            s.ComisionV = 0;
            salida.Add(s);
            string sql = @"select id_pago, tipo_pago, comision_p, comision_v from CARGOS_PAGO where activo_sn = 'S'";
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
                        s = new Objetos.CargoPago();
                        s.Id = d.GetInt32(0);
                        s.Tipo = d.GetString(1);
                        s.ComisionP = d.GetFloat(2);
                        s.ComisionV = d.GetInt32(3);
                        salida.Add(s);
                    }
                    com.Dispose();
                    con.Close();
                }
                return salida;
            }
            catch (Exception ex)
            {
                salida = null;
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
        }

        public double ListaValorCargoPago(int id, double valor)
        {
            double salida = valor;
            string sql = @"select comision_p, comision_v from CARGOS_PAGO where id_pago = :P0";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", id));
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        Objetos.CargoPago s = new Objetos.CargoPago();
                        s.ComisionP = d.GetFloat(0);
                        s.ComisionV = d.GetFloat(1);

                        string valorTexto = s.ComisionV.ToString();
                        var idx = -1;
                        idx = valorTexto.IndexOf(",");

                        if (idx > 0)
                        {
                            valorTexto = valorTexto.Substring(0, idx);
                            s.ComisionV = int.Parse(valorTexto); 
                        }


                        if (s.ComisionP > 0) {
                            salida = (salida * (1 + s.ComisionP) + int.Parse(s.ComisionV.ToString()));
                        }
                        else {
                            salida = salida + int.Parse(s.ComisionV.ToString());
                        }
                    }
                    com.Dispose();
                    con.Close();
                }
                return salida;
            }
            catch (Exception ex)
            {
                salida = valor;
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
        }

        public string ObtenerNit (string usuario)
        {
            string salida = "";
            string sql = @"select IDENTIFICACION from pah_sesion where usuario = :P0";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", usuario));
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
                salida = "";
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
        }


        public List<Objetos.PagoDetalle > ListaPagosPendientes()
        {
            List<Objetos.PagoDetalle> salida = new List<Objetos.PagoDetalle>();
            string sql = @"select id, id_pago, monto, referencia from pah_pago_detalle deta where transaccion is null order by id";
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
                        var s = new Objetos.PagoDetalle();
                        s.Id = d.GetInt32(0);
                        s.IdPago  = d.GetInt32(1);
                        s.Monto = d.GetFloat(2);
                        s.Referencia = d.GetString(3);
                        salida.Add(s);
                    }
                    com.Dispose();
                    con.Close();
                }
                return salida;
            }
            catch (Exception ex)
            {
                salida = null;
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
        }

        public bool EsMaestro(string referencia)
        {
            bool salida = false;
            string sql = @"select count(*) as c from pah_pago pago where pago.documento = :P0 and  pago.documento = pago.id_enlace";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", referencia));
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        salida = d.GetInt32(0) > 0;
                    }
                    com.Dispose();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                salida = false;
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
            return salida;
        }

        public bool EsReferencialPpal(string referencia) {
            bool salida = false;
            string sql = @"select count(*) as c from pah_pago_detalle deta  inner join pah_pago pago on (deta.id_pago = pago.id) where pago.documento = :P0 and  pago.documento = pago.id_enlace";
            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", referencia));
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        salida = d.GetInt32(0) > 0;
                    }
                    com.Dispose();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                salida = false;
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
            return salida;
        }


        public List<Objetos.Pago> ListarPagosMultipagos(string referencia) {
            int idx = 0;
            idx = referencia.IndexOf('_');

            if (idx > 0)
                referencia = referencia.Substring(0, idx);

            List<Objetos.Pago> salida = new List<Objetos.Pago>();

            string sql = @"select pago.id, pago.id_sesion, pago.documento, pago.empresa, pago.fecha_vencimiento, pago.monto, pago.estado, pago.reporte_pago, fecha_documento, id_enlace from pah_pago pago where pago.id_enlace = :P0 ORDER BY pago.id ";

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", referencia));
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        var p = new Objetos.Pago();
                        p.Id = d.GetInt32(0);
                        p.IdSesion = d.GetInt32(1);
                        p.Documento = d.GetString(2);
                        p.Empresa = d.GetInt32(3);
                        p.FechaVencimiento = d.GetDateTime(4);
                        p.MontoDocumento = d.GetInt64(5);
                        salida.Add(p);
                    }
                    com.Dispose();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(ex.ToString());
                return salida;
            }
            return salida;
        }

        public double TotalDocumentoDetalle(string documento) {
            string referencia = documento;

            double salida = 0;

            string sql = @"select sum(pago.monto) from pah_pago_detalle pago where pago.referencia like ('%' || :P0 || '%')";

            Utilidades.Conexion c = new Utilidades.Conexion();

            try
            {
                using (OracleConnection con = c.ObtenerConexion())
                {
                    OracleCommand com = new OracleCommand();
                    com.Connection = con;
                    com.CommandType = System.Data.CommandType.Text;
                    com.CommandText = sql;
                    com.Parameters.Add(new OracleParameter("P0", referencia));
                    var d = com.ExecuteReader();
                    while (d.Read())
                    {
                        salida = d.GetDouble(0);
                    }
                    com.Dispose();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Utilidades.Log.EscribirLog(documento + "\n" + ex.ToString());
                salida = 0;
            }
            return salida;

        }
    }
}
