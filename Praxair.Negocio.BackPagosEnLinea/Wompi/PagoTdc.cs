using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Praxair.Negocio.BackPagosEnLinea.Wompi
{
    class PagoTdc
    {
        class Contenido {
            public Payment_method payment_method { get; set; }
        }

        class Payment_method {
            public string type { get; set; }
            public string token { get; set; }
            public string installments {get;set;}
        }

        public string MetodoDePago(string tokenTDC, int cuotas) {
            var p = new Payment_method()
            {
                type = "CARD",
                token = tokenTDC,
                installments = cuotas.ToString()
            };

            var c = new Contenido()
            {
                payment_method = p
            };

            string json = JsonSerializer.Serialize(c);

            return json;
        } 

//        {
//  "acceptance_token": "eyJhbGciOiJIUzI1NiJ9.eyJjb250cmFjdF9pZCI6MSwicGVybWFsaW5rIjoiaHR0cHM6Ly93b21waS5jby93cC1jb250ZW50L3VwbG9hZHMvMjAxOS8wOS9URVJNSU5PUy1ZLUNPTkRJQ0lPTkVTLURFLVVTTy1VU1VBUklPUy1XT01QSS5wZGYiLCJmaWxlX2hhc2giOiIzZGNkMGM5OGU3NGFhYjk3OTdjZmY3ODExNzMxZjc3YiIsImppdCI6IjE2MTkwODYzNDYtOTk4MzciLCJleHAiOjE2MTkwODk5NDZ9.CtGrQibQjenCf2b_OJ6BEaFfk9uO0Cc1lkd3HGQvWXU",
//  "amount_in_cents": 3000000,
//  "currency": "COP",
//  "customer_email": "example@wompi.co",
//  "payment_method": {
//    "type": "CARD",
//    "token": "tok_test_9902_d486de3EF51c2C06ba98693c36c1e2C5",
//    "installments": 2
//  },
//  "payment_source_id": 10939,
//  "redirect_url": "https://mitienda.com.co/pago/resultado",
//  "reference": "TUPtdnVugyU40XlkhixhhGE6uYV2gh89",
//  "customer_data": {
//    "phone_number": "573307654321",
//    "full_name": "Juan Alfonso Pérez Rodríguez"
//  },
//  "shipping_address": {
//    "address_line_1": "Calle 34 # 56 - 78",
//    "address_line_2": "Apartamento 502, Torre I",
//    "country": "CO",
//    "region": "Cundinamarca",
//    "city": "Bogotá",
//    "name": "Pepe Perez",
//    "phone_number": "573109999999",
//    "postal_code": "111111"
//  }
//}
     }
}
