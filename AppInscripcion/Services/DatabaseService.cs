using System;
using SQLite;
using AppInscripcion.Models;
using System.Collections.Generic;
using System.Text;

namespace AppInscripcion.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        public async Task Init()
        {
            if (_database != null)
                return;

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "PagosDB.db");

           

            _database = new SQLiteAsyncConnection(databasePath);

            await _database.CreateTableAsync<Alumno>();
            await _database.CreateTableAsync<Beca>();
            await _database.CreateTableAsync<Adeudo>();
            await _database.CreateTableAsync<IntentoMateria>();
            await _database.CreateTableAsync<Pago>();
            await _database.CreateTableAsync<Recibo>();
        }
        public async Task SeedData()
        {
            var alumnos = await _database.Table<Alumno>().ToListAsync();

            if (alumnos.Count > 0)
                return;

            var alumno1 = new Alumno
            {
                Matricula = "1001",
                Nombre = "Juan Perez",
                Carrera = "Ingenieria Sistemas",
                Semestre = 5,
                TipoIngreso = "Reingreso"
            };

            var alumno2 = new Alumno
            {
                Matricula = "1002",
                Nombre = "Ana Lopez",
                Carrera = "Ingenieria Industrial",
                Semestre = 3,
                TipoIngreso = "Reingreso"
            };

            var alumno3 = new Alumno
            {
                Matricula = "1003",
                Nombre = "Carlos Ruiz",
                Carrera = "Ingenieria Sistemas",
                Semestre = 2,
                TipoIngreso = "NuevoIngreso"
            };

            await _database.InsertAsync(alumno1);
            await _database.InsertAsync(alumno2);
            await _database.InsertAsync(alumno3);
            await _database.InsertAsync(new Beca
            {
                AlumnoId = 1,
                Porcentaje = 30
            });

            await _database.InsertAsync(new Adeudo
            {
                AlumnoId = 2,
                Descripcion = "Adeudo Biblioteca"
            });

            await _database.InsertAsync(new IntentoMateria
            {
                AlumnoId = 3,
                NombreMateria = "Calculo",
                Intentos = 3
            });


        }
        public async Task<Alumno> GetAlumnoPorMatricula(string matricula)
        {
            return await _database.Table<Alumno>()
                                  .Where(a => a.Matricula == matricula)
                                  .FirstOrDefaultAsync();
        }
        public async Task<Beca> GetBecaAlumno(int alumnoId)
        {
            return await _database.Table<Beca>()
                                  .Where(b => b.AlumnoId == alumnoId)
                                  .FirstOrDefaultAsync();
        }

        public async Task<Adeudo> GetAdeudoAlumno(int alumnoId)
        {
            return await _database.Table<Adeudo>()
                                  .Where(a => a.AlumnoId == alumnoId)
                                  .FirstOrDefaultAsync();
        }

        public async Task<IntentoMateria> GetMateriaBloqueada(int alumnoId)
        {
            return await _database.Table<IntentoMateria>()
                                  .Where(m => m.AlumnoId == alumnoId && m.Intentos >= 3)
                                  .FirstOrDefaultAsync();
        }
        public async Task GuardarPago(Pago pago)
        {
            await _database.InsertAsync(pago);
        }

    }

}
