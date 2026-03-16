using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppInscripcion.Models
{
    public class Recibo
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int AlumnoId { get; set; }

        public double MontoBase { get; set; }

        public int PorcentajeBeca { get; set; }

        public double Total { get; set; }

        public DateTime Fecha { get; set; }
    }
}

