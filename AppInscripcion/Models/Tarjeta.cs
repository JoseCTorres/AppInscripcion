using System;
using System.Collections.Generic;
using System.Text;

namespace AppInscripcion.Models
{
    internal class Tarjeta
    {
        public string NumeroTarjeta { get; set; }

        public string NombreTitular { get; set; }

        public string FechaExpiracion { get; set; }

        public string CVV { get; set; }
    }
}
