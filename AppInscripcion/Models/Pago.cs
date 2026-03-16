using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppInscripcion.Models
{
    public class Pago
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int AlumnoId { get; set; }

        public int ReciboId { get; set; }

        public double Monto { get; set; }

        public DateTime Fecha { get; set; }

        public string MetodoPago { get; set; }
    }
}
