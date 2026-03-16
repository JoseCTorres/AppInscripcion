using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppInscripcion.Models
{
    public class Adeudo
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int AlumnoId { get; set; }

        public string Descripcion { get; set; }
    }
}
