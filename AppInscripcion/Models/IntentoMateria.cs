using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppInscripcion.Models
{
    public class IntentoMateria
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int AlumnoId { get; set; }

        public string NombreMateria { get; set; }

        public int Intentos { get; set; }
    }
}
