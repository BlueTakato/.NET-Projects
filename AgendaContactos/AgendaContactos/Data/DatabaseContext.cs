using AgendaContactos.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace AgendaContactos.Data
{
    internal class DatabaseContext
    {
        private string _connectionString = "Data Source =agenda.db";

        public DatabaseContext()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText =
                @"
                    CREATE TABLE IF NOT EXISTS Contactos (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Email TEXT NOT NULL,
                        Phone TEXT NOT NULL
                    );
                ";
                command.ExecuteNonQuery();
            }
        }

        public async Task Insert(Contacto contacto)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = connection.CreateCommand();
                command.CommandText =
                @"
                    INSERT INTO Contactos (Name, Email, Phone)
                    VALUES ($name, $email, $phone);
                ";
                command.Parameters.AddWithValue("$name", contacto.Name);
                command.Parameters.AddWithValue("$email", contacto.Email);
                command.Parameters.AddWithValue("$phone", contacto.Phone);
                await command.ExecuteNonQueryAsync();
            }
        }

        public async Task<List<Contacto>> GetContactos()
        {
            var contactos = new List<Contacto>();
            using (var connection = new SqliteConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = connection.CreateCommand();
                command.CommandText =
                @"
                    SELECT Id, Name, Email, Phone
                    FROM Contactos;
                ";
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        contactos.Add(new Contacto
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Email = reader.GetString(2),
                            Phone = reader.GetString(3)
                        });
                    }
                }
            }
            return contactos;
        }
    }
}
