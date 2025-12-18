
//dotnet add package Dapper
//dotnet add package Npgsql

using System;
using System.Data;
using Npgsql;
using Dapper;

class Program
{
    static void Main()
    {
        string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=135509valeriiaHA13;Database=mydb";

        using (IDbConnection db = new NpgsqlConnection(connectionString))
        {
            db.Open();

            var users = db.Query<User>("SELECT id, name, email FROM users");

            foreach (var user in users)
            {
                Console.WriteLine($"{user.id} - {user.name} - {user.email}");
            }
        }
    }
}

class User
{
    public int id { get; set; }
    public string name { get; set; }
    public string email { get; set; }
}
