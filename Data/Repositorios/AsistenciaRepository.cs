using GimnasioAtlasGestionEmpleados.Models;
using GimnasioAtlasGestionEmpleados.Data;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace Gimnasio.GestionEmpleados.Data.Repositorios
{
    public class AsistenciaRepository
    {
        public Asistencia GetByEmpleadoAndDate(int idEmpleado, string fecha)
        {
            using var conn = DbHelper.OpenConnection();
            using var cmd = new SQLiteCommand(@"
                SELECT a.*, e.primer_nombre || ' ' || e.primer_apellido AS nombre_emp
                FROM Asistencia a
                JOIN Empleados e ON e.id_empleado = a.IdEmpleado
                WHERE a.IdEmpleado = @id AND a.Fecha = @fecha
                LIMIT 1;", conn);
            cmd.Parameters.AddWithValue("@id", idEmpleado);
            cmd.Parameters.AddWithValue("@fecha", fecha);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<Asistencia> GetByDateRange(DateTime start, DateTime end)
        {
            var list = new List<Asistencia>();
            using var conn = DbHelper.OpenConnection();
            using var cmd = new SQLiteCommand(@"
        SELECT a.Id, a.IdEmpleado, a.Fecha, a.HoraEntrada, a.HoraSalida,
               e.primer_nombre || ' ' || e.primer_apellido AS NombreEmpleado
        FROM Asistencia a
        INNER JOIN Empleados e ON e.id_empleado = a.IdEmpleado
        WHERE date(a.Fecha) BETWEEN date(@start) AND date(@end)
        ORDER BY e.primer_apellido, e.primer_nombre, a.Fecha;", conn);

            cmd.Parameters.AddWithValue("@start", start.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@end", end.ToString("yyyy-MM-dd"));

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Asistencia
                {
                    IdAsistencia = Convert.ToInt32(r["Id"]),
                    IdEmpleado = Convert.ToInt32(r["IdEmpleado"]),
                    Fecha = r["Fecha"].ToString(),
                    HoraEntrada = r["HoraEntrada"] == DBNull.Value ? null : r["HoraEntrada"].ToString(),
                    HoraSalida = r["HoraSalida"] == DBNull.Value ? null : r["HoraSalida"].ToString(),
                    NombreEmpleado = r["NombreEmpleado"].ToString()
                });
            }
            return list;
        }

        public void Insert(Asistencia a)
        {
            using var conn = DbHelper.OpenConnection();
            using var cmd = new SQLiteCommand(@"
                INSERT INTO Asistencia (IdEmpleado, Fecha, HoraEntrada, HoraSalida)
                VALUES (@id_empleado, @fecha, @hora_entrada, @hora_salida);", conn);
            cmd.Parameters.AddWithValue("@id_empleado", a.IdEmpleado);
            cmd.Parameters.AddWithValue("@fecha", a.Fecha);
            cmd.Parameters.AddWithValue("@hora_entrada", string.IsNullOrEmpty(a.HoraEntrada) ? (object)DBNull.Value : a.HoraEntrada);
            cmd.Parameters.AddWithValue("@hora_salida", string.IsNullOrEmpty(a.HoraSalida) ? (object)DBNull.Value : a.HoraSalida);
            cmd.ExecuteNonQuery();
        }

        public void Update(Asistencia a)
        {
            using var conn = DbHelper.OpenConnection();
            using var cmd = new SQLiteCommand(@"
                UPDATE Asistencia SET
                    HoraEntrada = @hora_entrada,
                    HoraSalida = @hora_salida
                WHERE Id = @id_asistencia;", conn);
            cmd.Parameters.AddWithValue("@hora_entrada", string.IsNullOrEmpty(a.HoraEntrada) ? (object)DBNull.Value : a.HoraEntrada);
            cmd.Parameters.AddWithValue("@hora_salida", string.IsNullOrEmpty(a.HoraSalida) ? (object)DBNull.Value : a.HoraSalida);
            cmd.Parameters.AddWithValue("@id_asistencia", a.IdAsistencia);
            cmd.ExecuteNonQuery();
        }

        public void InsertOrUpdate(Asistencia a)
        {
            if (a == null) return;
            if (a.IdAsistencia > 0)
            {
                Update(a);
                return;
            }

            var existing = GetByEmpleadoAndDate(a.IdEmpleado, a.Fecha);
            if (existing == null)
                Insert(a);
            else
            {
                a.IdAsistencia = existing.IdAsistencia;
                Update(a);
            }
        }

        private Asistencia Map(SQLiteDataReader r)
        {
            return new Asistencia
            {
                IdAsistencia = Convert.ToInt32(r["Id"]),
                IdEmpleado = Convert.ToInt32(r["IdEmpleado"]),
                Fecha = r["Fecha"].ToString(),
                HoraEntrada = r["HoraEntrada"] == DBNull.Value ? null : r["HoraEntrada"].ToString(),
                HoraSalida = r["HoraSalida"] == DBNull.Value ? null : r["HoraSalida"].ToString(),
                NombreEmpleado = r["nombre_emp"] == DBNull.Value ? "" : r["nombre_emp"].ToString()
            };
        }

        private Asistencia MapSimple(SQLiteDataReader r)
        {
            return new Asistencia
            {
                IdAsistencia = Convert.ToInt32(r["Id"]),
                IdEmpleado = Convert.ToInt32(r["IdEmpleado"]),
                Fecha = r["Fecha"].ToString(),
                HoraEntrada = r["HoraEntrada"] == DBNull.Value ? null : r["HoraEntrada"].ToString(),
                HoraSalida = r["HoraSalida"] == DBNull.Value ? null : r["HoraSalida"].ToString()
                // ❌ No asignes NombreEmpleado aquí
            };
        }

        // En AsistenciaRepository.cs
        public Asistencia GetUltimaEntradaSinSalida(int idEmpleado, string fecha)
        {
            using var conn = DbHelper.OpenConnection();
            using var cmd = new SQLiteCommand(@"
        SELECT * FROM Asistencia 
        WHERE IdEmpleado = @id AND Fecha = @fecha 
          AND HoraEntrada IS NOT NULL 
          AND HoraSalida IS NULL
        ORDER BY HoraEntrada DESC
        LIMIT 1;", conn);

            cmd.Parameters.AddWithValue("@id", idEmpleado);
            cmd.Parameters.AddWithValue("@fecha", fecha);

            using var r = cmd.ExecuteReader();
            return r.Read() ? MapSimple(r) : null;
        }
    }
}
