using GimnasioAtlasGestionEmpleados.Models;
using GimnasioAtlasGestionEmpleados.Data;
using GimnasioAtlasGestionEmpleados.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace GimnasioAtlasGestionEmpleados.Data.Repositorios
{
    public class EmpleadoRepository
    {
        private readonly string _cs = DbHelper.ConnectionString;

        public List<Empleado> GetAll()
        {
            var list = new List<Empleado>();
            using var conn = DbHelper.OpenConnection();
            using var cmd = new SQLiteCommand("SELECT * FROM Empleados ORDER BY primer_apellido, primer_nombre;", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Empleado
                {
                    IdEmpleado = Convert.ToInt32(r["id_empleado"]),
                    PrimerNombre = r["primer_nombre"].ToString(),
                    SegundoNombre = r["segundo_nombre"] == DBNull.Value ? "" : r["segundo_nombre"].ToString(),
                    PrimerApellido = r["primer_apellido"].ToString(),
                    SegundoApellido = r["segundo_apellido"] == DBNull.Value ? "" : r["segundo_apellido"].ToString(),
                    Sexo = r["sexo"] == DBNull.Value ? "" : r["sexo"].ToString(),
                    FechaIngreso = r["dia_entrada"].ToString(),
                    Pago = r["pago_por_hora"] == DBNull.Value ? 0.0 : Convert.ToDouble(r["pago_por_hora"])
                });
            }
            return list;
        }

        public Empleado GetById(int id)
        {
            using var conn = DbHelper.OpenConnection();
            using var cmd = new SQLiteCommand("SELECT * FROM Empleados WHERE id_empleado = @id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                return new Empleado
                {
                    IdEmpleado = Convert.ToInt32(r["id_empleado"]),
                    PrimerNombre = r["primer_nombre"].ToString(),
                    SegundoNombre = r["segundo_nombre"] == DBNull.Value ? "" : r["segundo_nombre"].ToString(),
                    PrimerApellido = r["primer_apellido"].ToString(),
                    SegundoApellido = r["segundo_apellido"] == DBNull.Value ? "" : r["segundo_apellido"].ToString(),
                    Sexo = r["sexo"] == DBNull.Value ? "" : r["sexo"].ToString(),
                    FechaIngreso = r["dia_entrada"].ToString(),
                    Pago = r["pago_por_hora"] == DBNull.Value ? 0.0 : Convert.ToDouble(r["pago_por_hora"])
                };
            }
            return null;
        }

        public void Insert(Empleado e)
        {
            using var conn = DbHelper.OpenConnection();
            using var cmd = new SQLiteCommand(@"
                INSERT INTO Empleados 
                    (primer_nombre, segundo_nombre, primer_apellido, segundo_apellido, sexo, dia_entrada, pago_por_hora)
                VALUES 
                    (@pn, @sn, @pa, @sa, @sexo, @dia, @pago);", conn);

            cmd.Parameters.AddWithValue("@pn", e.PrimerNombre);
            cmd.Parameters.AddWithValue("@sn", e.SegundoNombre ?? "");
            cmd.Parameters.AddWithValue("@pa", e.PrimerApellido);
            cmd.Parameters.AddWithValue("@sa", e.SegundoApellido ?? "");
            cmd.Parameters.AddWithValue("@sexo", e.Sexo ?? "");
            cmd.Parameters.AddWithValue("@dia", e.FechaIngreso);
            cmd.Parameters.AddWithValue("@pago", e.Pago);

            cmd.ExecuteNonQuery();
        }

        public void Update(Empleado e)
        {
            using var conn = DbHelper.OpenConnection();
            using var cmd = new SQLiteCommand(@"
                UPDATE Empleados SET
                    primer_nombre=@pn,
                    segundo_nombre=@sn,
                    primer_apellido=@pa,
                    segundo_apellido=@sa,
                    sexo=@sexo,
                    dia_entrada=@dia,
                    pago_por_hora=@pago
                WHERE id_empleado=@id;", conn);

            cmd.Parameters.AddWithValue("@pn", e.PrimerNombre);
            cmd.Parameters.AddWithValue("@sn", e.SegundoNombre ?? "");
            cmd.Parameters.AddWithValue("@pa", e.PrimerApellido);
            cmd.Parameters.AddWithValue("@sa", e.SegundoApellido ?? "");
            cmd.Parameters.AddWithValue("@sexo", e.Sexo ?? "");
            cmd.Parameters.AddWithValue("@dia", e.FechaIngreso);
            cmd.Parameters.AddWithValue("@pago", e.Pago);
            cmd.Parameters.AddWithValue("@id", e.IdEmpleado);

            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DbHelper.OpenConnection();
            using var cmd = new SQLiteCommand("DELETE FROM Empleados WHERE id_empleado=@id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
