using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace AppInscripcion.Models
{
    public class Beca
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int AlumnoId { get; set; }

        public int Porcentaje { get; set; }
    }
}
