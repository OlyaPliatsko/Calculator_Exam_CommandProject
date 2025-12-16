using AnalaizerClassLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data.SqlClient;

namespace TestCurrency
{
    [TestClass]
    public class UnitTest1
    {
        private const string ConnectionString =
        "Data Source=.\\SQLEXPRESS;Initial Catalog=TestCheck;Integrated Security=True;TrustServerCertificate=True";
        [TestMethod]
        public void TestMethod1()
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                string sql = "SELECT Expression, IsCorrect, Id FROM Expression";

                using (var command = new SqlCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string input = reader["Expression"].ToString();
                        bool expected = (bool)reader["IsCorrect"];

                        AnalaizerClass.expression = input;

                        bool actual = AnalaizerClass.CheckCurrency();

                        Assert.AreEqual(expected, actual, $"Test failed for expression: {input}");
                    }
                }
            }
        }
    }
}
