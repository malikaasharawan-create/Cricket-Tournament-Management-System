using App.Core.Contracts;
using App.Core.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace App.Core.Services
{
    public class DbPlayerService : IPlayerService
    {
        private readonly string _connectionString;

        public DbPlayerService(string connString)
        {
            _connectionString = connString;
        }

        public void Add(Player player)
        {
                

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = @"INSERT INTO Players (PlayerId, Name, TeamId)
                               VALUES (@PlayerId, @Name, @TeamId)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@PlayerId", player.PlayerId);
                cmd.Parameters.AddWithValue("@Name", player.Name);
                cmd.Parameters.AddWithValue("@TeamId", player.TeamId ?? "");

                cmd.ExecuteNonQuery();
            }
        }

        public List<Player> GetAll()
        {
            List<Player> players = new List<Player>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = @"SELECT PlayerId, Name, TeamId
                               FROM Players
                               ORDER BY Name";

                SqlCommand cmd = new SqlCommand(sql, conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        players.Add(new Player
                        {
                            PlayerId = reader["PlayerId"].ToString(),
                            Name = reader["Name"].ToString(),
                            TeamId = reader["TeamId"].ToString()
                        });
                    }
                }
            }

            return players;
        }

        public Player GetById(string id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = @"SELECT PlayerId, Name, TeamId
                               FROM Players
                               WHERE PlayerId = @id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Player
                        {
                            PlayerId = reader["PlayerId"].ToString(),
                            Name = reader["Name"].ToString(),
                            TeamId = reader["TeamId"].ToString()
                        };
                    }
                }
            }

            return null;
        }

        public void Update(Player player)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = @"UPDATE Players
                               SET Name = @Name,
                                   TeamId = @TeamId
                               WHERE PlayerId = @PlayerId";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Name", player.Name);
                cmd.Parameters.AddWithValue("@TeamId", player.TeamId ?? "");
                cmd.Parameters.AddWithValue("@PlayerId", player.PlayerId);

                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(string id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = "DELETE FROM Players WHERE PlayerId = @id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }

        public List<Player> Search(string keyword)
        {
            List<Player> players = new List<Player>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = @"SELECT PlayerId, Name, TeamId
                               FROM Players
                               WHERE Name LIKE @keyword
                               ORDER BY Name";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        players.Add(new Player
                        {
                            PlayerId = reader["PlayerId"].ToString(),
                            Name = reader["Name"].ToString(),
                            TeamId = reader["TeamId"].ToString()
                        });
                    }
                }
            }

            return players;
        }
    }
}