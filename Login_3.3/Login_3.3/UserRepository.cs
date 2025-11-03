using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using Login_3._3.Models;
using System.Configuration;

namespace Login_3._3.Data
{
    public class UserRepository
    {
        private readonly string connectionString;

        public UserRepository()
        {
            connectionString = "server=localhost;database=Login;user=root;password=Root6033;";
        }

        private MySqlConnection GetConn() => new MySqlConnection(connectionString);

        public void AddUser(User u)
        {
            var conn = GetConn();
            conn.Open();
            string sql = "INSERT INTO usuarios (firstname, lastname, email, usuario, password_hash, salt) VALUES (@fn,@ln,@em,@us,@h,@s)";
            var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fn", u.FirstName);
            cmd.Parameters.AddWithValue("@ln", u.LastName);
            cmd.Parameters.AddWithValue("@em", u.Email);
            cmd.Parameters.AddWithValue("@us", u.Username);
            cmd.Parameters.AddWithValue("@h", u.PasswordHash);
            cmd.Parameters.AddWithValue("@s", u.Salt);
            cmd.ExecuteNonQuery();
        }

        public (string hash, string salt) GetHashAndSaltByUsername(string username)
        {
            using (var conn = GetConn())
            {
                conn.Open();
                string sql = "SELECT password_hash, salt FROM usuarios WHERE usuario = @u LIMIT 1";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);

                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            string hash = rdr.GetString("password_hash");
                            string salt = rdr.GetString("salt");
                            return (hash, salt);
                        }
                    }
                }
            }

            return (null, null);
        }


        public DataTable SearchUsersByUsername(string usernameExact)
        {
            var conn = GetConn();
            conn.Open();
            string sql = "SELECT id, firstname, lastname, email, usuario FROM usuarios WHERE usuario = @u";
            var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", usernameExact);
            var adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public DataTable GetAllUsers()
        {
            var conn = GetConn();
            conn.Open();
            string sql = "SELECT id, firstname, lastname, email, usuario FROM usuarios ORDER BY usuario";
            var cmd = new MySqlCommand(sql, conn);
            var adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }
}
