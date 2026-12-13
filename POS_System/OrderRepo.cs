using Microsoft.Data.SqlClient;
using System.Data;

namespace POS_System
{
    public class OrderRepo
    {
        private const string ConnStr =
            @"Server=(localdb)\MSSQLLocalDB;Database=Restaurant;Trusted_Connection=True;TrustServerCertificate=True;";

        public void SaveOrder(string custName, decimal total, string paymentMethod)
        {
            string sql = "INSERT INTO dbo.Orders (CustName, LineTotal, OrderDate, PaymentMethod) " +
                         "VALUES (@CustName, @LineTotal, @OrderDate, @PaymentMethod)";

            using (SqlConnection con = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@CustName", SqlDbType.VarChar, 50).Value =
                    custName == "" ? DBNull.Value : custName;
                cmd.Parameters.Add("@LineTotal", SqlDbType.Decimal).Value = total;
                cmd.Parameters.Add("@OrderDate", SqlDbType.Date).Value = DateTime.Today;
                cmd.Parameters.Add("@PaymentMethod", SqlDbType.VarChar, 20).Value = paymentMethod;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable GetAllOrders()
        {
            DataTable table = new DataTable();
            string sql = "SELECT OrderID, CustName, LineTotal, OrderDate, PaymentMethod " +
                         "FROM dbo.Orders ORDER BY OrderID DESC";

            using (SqlConnection con = new SqlConnection(ConnStr))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                da.Fill(table);
            }
            return table;
        }
    }
}