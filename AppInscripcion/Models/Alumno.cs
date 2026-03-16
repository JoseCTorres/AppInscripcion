using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
namespace AppInscripcion.Models
{
    public class Alumno
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Matricula { get; set; }

        public string Nombre { get; set; }

        public string Carrera { get; set; }

        public int Semestre { get; set; }

        public string TipoIngreso { get; set; }


    }
}
