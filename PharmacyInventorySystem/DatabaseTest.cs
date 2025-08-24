using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PharmacyInventorySystem
{
    public static class DatabaseTest
    {
        public static void TestConnection()
        {
            try
            {
                string connectionString = "Data Source=.;Initial Catalog=master;Integrated Security=True;";
                
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    MessageBox.Show("Database connection successful!", "Test Result", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection failed: {ex.Message}", "Test Result", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void TestDatabaseCreation()
        {
            try
            {
                string connectionString = "Data Source=.;Initial Catalog=master;Integrated Security=True;";
                
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Test creating database
                    string createDbScript = @"
                        IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'PharmacyDB')
                        BEGIN
                            CREATE DATABASE PharmacyDB;
                        END";
                    
                    using (var command = new SqlCommand(createDbScript, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    
                    MessageBox.Show("Database creation test successful!", "Test Result", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database creation test failed: {ex.Message}", "Test Result", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void TestPharmacyDBConnection()
        {
            try
            {
                string connectionString = "Data Source=.;Initial Catalog=PharmacyDB;Integrated Security=True;";
                
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    MessageBox.Show("PharmacyDB connection successful!", "Test Result", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"PharmacyDB connection failed: {ex.Message}", "Test Result", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

