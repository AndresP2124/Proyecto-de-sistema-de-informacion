using System;
using System.Data.SQLite;
using System.IO;

namespace GimnasioAtlasGestionEmpleados.Data
{
    public static class DbHelper
    {
        public static string DbFileName => "gimnasio_gestion_v2.sqlite";
        public static string DbPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DbFileName);
        public static string ConnectionString => $"Data Source={DbPath};Version=3;foreign keys=true;";

        public static void EnsureDatabase()
        {
            var firstTime = !File.Exists(DbPath);
            if (firstTime) SQLiteConnection.CreateFile(DbPath);

            using var conn = new SQLiteConnection(ConnectionString);
            conn.Open();

            using var cmdFk = new SQLiteCommand("PRAGMA foreign_keys = ON;", conn);
            cmdFk.ExecuteNonQuery();

            // Esquema base (con todas las columnas necesarias desde el inicio)
            var schema = @"
CREATE TABLE IF NOT EXISTS Empleados (
    id_empleado INTEGER PRIMARY KEY AUTOINCREMENT,
    primer_nombre TEXT NOT NULL,
    segundo_nombre TEXT,
    primer_apellido TEXT NOT NULL,
    segundo_apellido TEXT,
    sexo TEXT,
    dia_entrada TEXT NOT NULL,
    pago_por_hora REAL NOT NULL DEFAULT 0.0
);

CREATE TABLE IF NOT EXISTS Huellas (
    id_huella INTEGER PRIMARY KEY AUTOINCREMENT,
    id_empleado INTEGER NOT NULL,
    dedo TEXT,
    template BLOB,
    fecha_registro TEXT,
    FOREIGN KEY (id_empleado) REFERENCES Empleados(id_empleado) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Asistencia (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdEmpleado INTEGER NOT NULL,
    Fecha TEXT NOT NULL,
    HoraEntrada TEXT,
    HoraSalida TEXT,
    FOREIGN KEY(IdEmpleado) REFERENCES Empleados(id_empleado) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Tareas (
    id_tarea INTEGER PRIMARY KEY AUTOINCREMENT,
    id_empleado INTEGER NOT NULL,
    descripcion TEXT NOT NULL,
    fecha TEXT NOT NULL,
    hora_inicio TEXT,
    hora_fin TEXT,
    estado TEXT,
    FOREIGN KEY (id_empleado) REFERENCES Empleados(id_empleado) ON DELETE CASCADE
);
";

            using var cmd = new SQLiteCommand(schema, conn);
            cmd.ExecuteNonQuery();

            // ✅ Índices para rendimiento
            using (var idx = new SQLiteCommand("CREATE INDEX IF NOT EXISTS idx_asist_emp_fecha ON Asistencia(IdEmpleado, Fecha);", conn))
                idx.ExecuteNonQuery();
        }

        /*private static void EnsureColumnExists(SQLiteConnection conn, string table, string column, string definition)
        {
            using var cmd = new SQLiteCommand($"PRAGMA table_info({table});", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var col = r["name"].ToString();
                if (string.Equals(col, column, StringComparison.OrdinalIgnoreCase)) return; // ya existe
            }

            using var add = new SQLiteCommand($"ALTER TABLE {table} ADD COLUMN {column} {definition};", conn);
            add.ExecuteNonQuery();
        }*/

        public static SQLiteConnection OpenConnection()
        {
            var conn = new SQLiteConnection(ConnectionString);
            conn.Open();
            using var cmdFk = new SQLiteCommand("PRAGMA foreign_keys = ON;", conn);
            cmdFk.ExecuteNonQuery();
            return conn;
        }
    }
}
