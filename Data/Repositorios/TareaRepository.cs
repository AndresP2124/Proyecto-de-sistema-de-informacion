using GimnasioAtlasGestionEmpleados.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GimnasioAtlasGestionEmpleados.Data.Repositorios
{
    public class TareaRepository
    {
        public void Insert(Tarea tarea)
        {
            using var conn = DbHelper.OpenConnection();
            string sql = @"INSERT INTO Tareas (id_empleado, descripcion, fecha, hora_inicio, hora_fin, estado) 
                           VALUES (@id_empleado, @descripcion, @fecha, @hora_inicio, @hora_fin, @estado)";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id_empleado", tarea.IdEmpleado);
            cmd.Parameters.AddWithValue("@descripcion", tarea.Descripcion);
            cmd.Parameters.AddWithValue("@fecha", tarea.Fecha);
            cmd.Parameters.AddWithValue("@hora_inicio", tarea.HoraInicio);
            cmd.Parameters.AddWithValue("@hora_fin", tarea.HoraFin);
            cmd.Parameters.AddWithValue("@estado", tarea.Estado);
            cmd.ExecuteNonQuery();
        }

        public List<Tarea> GetByWeek(DateTime start, DateTime end)
        {
            var tareas = new List<Tarea>();
            using var conn = DbHelper.OpenConnection();
            string sql = @"SELECT t.*, e.primer_nombre || ' ' || e.primer_apellido AS NombreEmpleado
                           FROM Tareas t
                           JOIN Empleados e ON e.id_empleado = t.id_empleado
                           WHERE date(t.fecha) BETWEEN @start AND @end
                           ORDER BY t.fecha, t.hora_inicio";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@start", start.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@end", end.ToString("yyyy-MM-dd"));
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                tareas.Add(new Tarea
                {
                    IdTarea = Convert.ToInt32(reader["id_tarea"]),
                    IdEmpleado = Convert.ToInt32(reader["id_empleado"]),
                    Descripcion = reader["descripcion"].ToString(),
                    Fecha = reader["fecha"].ToString(),
                    HoraInicio = reader["hora_inicio"].ToString(),
                    HoraFin = reader["hora_fin"].ToString(),
                    Estado = reader["estado"].ToString(),
                    NombreEmpleado = reader["NombreEmpleado"].ToString()
                });
            }
            return tareas;
        }

        public void UpdateEstado(int idTarea, string nuevoEstado)
        {
            using var conn = DbHelper.OpenConnection();
            string sql = "UPDATE Tareas SET estado = @estado WHERE id_tarea = @id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@estado", nuevoEstado);
            cmd.Parameters.AddWithValue("@id", idTarea);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int idTarea)
        {
            using var conn = DbHelper.OpenConnection();
            string sql = "DELETE FROM Tareas WHERE id_tarea = @id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idTarea);
            cmd.ExecuteNonQuery();
        }
    }
}
