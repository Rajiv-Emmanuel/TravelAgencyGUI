using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;

namespace GUITravel
{
    public class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper()
        {
            connectionString = "Server=localhost;Database=travel_agency;Uid=root;Pwd=XXXXXXXXXXX;";
        }


        public int ExecuteParameterizedQuery(string query, Dictionary<string, object> parameters)
        {
            int rowsAffected = 0;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    // Add parameters
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value);
                    }
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected;
        }



        public DataTable ExecuteQuery(string query)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public int ExecuteNonQuery(string query)
        {
            int rowsAffected = 0;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected;
        }

        public object ExecuteScalar(string query)
        {
            object result = null;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    result = cmd.ExecuteScalar();
                }
            }
            return result;
        }

        public Dictionary<string, object> CheckTourAvailability(int tourId)
        {
            var results = new Dictionary<string, object>();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand("sp_check_tour_availability", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("p_tour_id", tourId);
                    cmd.Parameters.Add("p_available_seats", MySqlDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_tour_name", MySqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_start_date", MySqlDbType.Date).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_end_date", MySqlDbType.Date).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_is_available", MySqlDbType.Int32).Direction = ParameterDirection.Output;

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // Safe conversions with null checks
                    results.Add("AvailableSeats", cmd.Parameters["p_available_seats"].Value != DBNull.Value
                        ? Convert.ToInt32(cmd.Parameters["p_available_seats"].Value) : 0);

                    results.Add("TourName", cmd.Parameters["p_tour_name"].Value?.ToString() ?? "N/A");

                    results.Add("StartDate", cmd.Parameters["p_start_date"].Value != DBNull.Value
                        ? Convert.ToDateTime(cmd.Parameters["p_start_date"].Value) : DateTime.MinValue);

                    results.Add("EndDate", cmd.Parameters["p_end_date"].Value != DBNull.Value
                        ? Convert.ToDateTime(cmd.Parameters["p_end_date"].Value) : DateTime.MinValue);

                    results.Add("IsAvailable", cmd.Parameters["p_is_available"].Value != DBNull.Value
                        && Convert.ToInt32(cmd.Parameters["p_is_available"].Value) == 1);
                }
            }
            return results;
        }

            }
}