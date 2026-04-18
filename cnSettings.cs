using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace InventoryManagementSystem
{
    internal class cnSettings
    {
        private readonly string _connStr;
        public const string InventoryDB = "InventoryDB";

        public cnSettings(IConfiguration config)
        {
            _connStr = config.GetConnectionString(InventoryDB);
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_connStr);
        }

        // ✅ TEST CONNECTION
        public bool TestConnection(out string message)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    message = "Connection successful!";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }

        // ✅ ADD STOCK
        public void AddStock(int productId, int quantity, string remarks, string createdBy)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_AddStock", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@productid", SqlDbType.Int).Value = productId;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
                cmd.Parameters.Add("@remarks", SqlDbType.NVarChar).Value = (object?)remarks ?? DBNull.Value;
                cmd.Parameters.Add("@createdby", SqlDbType.NVarChar).Value = (object?)createdBy ?? DBNull.Value;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ DEDUCT STOCK
        public void DeductStock(int productId, int quantity, string remarks, string createdBy)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_DeductStock", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@productid", SqlDbType.Int).Value = productId;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
                cmd.Parameters.Add("@remarks", SqlDbType.NVarChar).Value = (object?)remarks ?? DBNull.Value;
                cmd.Parameters.Add("@createdby", SqlDbType.NVarChar).Value = (object?)createdBy ?? DBNull.Value;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ RETURN STOCK
        public void ReturnStock(int productId, int quantity, string remarks, string createdBy)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_ReturnStock", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@productid", SqlDbType.Int).Value = productId;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
                cmd.Parameters.Add("@remarks", SqlDbType.NVarChar).Value = (object?)remarks ?? DBNull.Value;
                cmd.Parameters.Add("@createdby", SqlDbType.NVarChar).Value = (object?)createdBy ?? DBNull.Value;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ GET STOCK
        public DataTable GetStock()
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_GetStock", conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


        // ✅ GET STOCK
        public DataTable GetProducts()
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_GetProducts", conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ✅ GET STOCK HISTORY
        public DataTable GetStockHistory(int? productId = null)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand("sp_GetStockHistory", conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@productid", SqlDbType.Int).Value =
                    (object?)productId ?? DBNull.Value;

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


    }
}