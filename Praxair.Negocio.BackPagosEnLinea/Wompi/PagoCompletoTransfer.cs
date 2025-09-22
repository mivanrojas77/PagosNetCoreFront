using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Wompi
{
    class PagoCompletoTransfer
    {
         public class PagoCompleto
        {
            public string acceptance_token { get; set; }
            public double amount_in_cents { get; set; }
            public string currency { get; set; }
            public string customer_email { get; set; }
            public PaymentMethod payment_method { get; set; }
            //public int payment_source_id { get; set; }
            public string redirect_url { get; set; }
            public string reference { get; set; }
            public CustomerData customer_data { get; set; }
            public ShippingAddress shipping_address { get; set; }
        }

        public class PaymentMethod
        {
            public string type { get; set; }
            public String user_type { get; set; }
            public string user_legal_id_type { get; set; }
            public string user_legal_id { get; set; }
            public string financial_institution_code { get; set; }
            public string payment_description { get; set; }
            public string sandbox_status { get; set; }
        }

        public class CustomerData
        {
            public string phone_number { get; set; }
            public string full_name { get; set; }
        }

        public class ShippingAddress
        {
            public string address_line_1 { get; set; }
            public string address_line_2 { get; set; }
            public string country { get; set; }
            public string region { get; set; }
            public string city { get; set; }
            public string name { get; set; }
            public string phone_number { get; set; }
            public string postal_code { get; set; }
        }

        public class Root
        {

        }
    }
}
