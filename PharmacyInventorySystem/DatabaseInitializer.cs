using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PharmacyInventorySystem
{
    public static class DatabaseInitializer
    {
        private static string masterConnectionString = "Data Source=.;Initial Catalog=master;Integrated Security=True;";

        public static void InitializeDatabase()
        {
            try
            {
                using (var connection = new SqlConnection(masterConnectionString))
                {
                    connection.Open();
                    
                    // Create database if it doesn't exist
                    string createDatabaseScript = @"
                        IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'PharmacyDB')
                        BEGIN
                            CREATE DATABASE PharmacyDB;
                        END";
                    
                    using (var command = new SqlCommand(createDatabaseScript, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                // Now connect to PharmacyDB and create tables
                string pharmacyConnectionString = "Data Source=.;Initial Catalog=PharmacyDB;Integrated Security=True;";
                using (var connection = new SqlConnection(pharmacyConnectionString))
                {
                    connection.Open();

                    // Create Medicines table
                    string createMedicinesTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Medicines')
                        BEGIN
                            CREATE TABLE Medicines (
                                MedicineID INT IDENTITY(1,1) PRIMARY KEY,
                                Name VARCHAR(100) NOT NULL,
                                Category VARCHAR(50) NOT NULL,
                                Price DECIMAL(10,2) NOT NULL,
                                Quantity INT NOT NULL
                            );
                        END";

                    using (var command = new SqlCommand(createMedicinesTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Create Sales table
                    string createSalesTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Sales')
                        BEGIN
                            CREATE TABLE Sales (
                                SaleID INT IDENTITY(1,1) PRIMARY KEY,
                                MedicineID INT NOT NULL,
                                QuantitySold INT NOT NULL,
                                SaleDate DATETIME DEFAULT GETDATE(),
                                FOREIGN KEY (MedicineID) REFERENCES Medicines(MedicineID)
                            );
                        END";

                    using (var command = new SqlCommand(createSalesTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Create stored procedures
                    CreateStoredProcedures(connection);

                    // Insert sample data if tables are empty
                    InsertSampleData(connection);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void CreateStoredProcedures(SqlConnection connection)
        {
            // AddMedicine stored procedure
            string addMedicineSP = @"
                IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'AddMedicine')
                BEGIN
                    EXEC('CREATE PROCEDURE AddMedicine
                        @Name VARCHAR(100),
                        @Category VARCHAR(50),
                        @Price DECIMAL(10,2),
                        @Quantity INT
                    AS
                    BEGIN
                        INSERT INTO Medicines (Name, Category, Price, Quantity)
                        VALUES (@Name, @Category, @Price, @Quantity);
                    END');
                END";

            // SearchMedicine stored procedure
            string searchMedicineSP = @"
                IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SearchMedicine')
                BEGIN
                    EXEC('CREATE PROCEDURE SearchMedicine
                        @SearchTerm VARCHAR(100)
                    AS
                    BEGIN
                        SELECT MedicineID, Name, Category, Price, Quantity
                        FROM Medicines
                        WHERE Name LIKE ''%'' + @SearchTerm + ''%'' 
                           OR Category LIKE ''%'' + @SearchTerm + ''%''
                        ORDER BY Name;
                    END');
                END";

            // UpdateStock stored procedure
            string updateStockSP = @"
                IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateStock')
                BEGIN
                    EXEC('CREATE PROCEDURE UpdateStock
                        @MedicineID INT,
                        @Quantity INT
                    AS
                    BEGIN
                        UPDATE Medicines
                        SET Quantity = @Quantity
                        WHERE MedicineID = @MedicineID;
                    END');
                END";

            // RecordSale stored procedure
            string recordSaleSP = @"
                IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'RecordSale')
                BEGIN
                    EXEC('CREATE PROCEDURE RecordSale
                        @MedicineID INT,
                        @QuantitySold INT
                    AS
                    BEGIN
                        BEGIN TRANSACTION;
                        
                        INSERT INTO Sales (MedicineID, QuantitySold, SaleDate)
                        VALUES (@MedicineID, @QuantitySold, GETDATE());
                        
                        UPDATE Medicines
                        SET Quantity = Quantity - @QuantitySold
                        WHERE MedicineID = @MedicineID;
                        
                        COMMIT TRANSACTION;
                    END');
                END";

            // GetAllMedicines stored procedure
            string getAllMedicinesSP = @"
                IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllMedicines')
                BEGIN
                    EXEC('CREATE PROCEDURE GetAllMedicines
                    AS
                    BEGIN
                        SELECT MedicineID, Name, Category, Price, Quantity
                        FROM Medicines
                        ORDER BY Name;
                    END');
                END";

            using (var command = new SqlCommand(addMedicineSP, connection))
            {
                command.ExecuteNonQuery();
            }
            using (var command = new SqlCommand(searchMedicineSP, connection))
            {
                command.ExecuteNonQuery();
            }
            using (var command = new SqlCommand(updateStockSP, connection))
            {
                command.ExecuteNonQuery();
            }
            using (var command = new SqlCommand(recordSaleSP, connection))
            {
                command.ExecuteNonQuery();
            }
            using (var command = new SqlCommand(getAllMedicinesSP, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private static void InsertSampleData(SqlConnection connection)
        {
            // Check if Medicines table is empty
            string checkMedicines = "SELECT COUNT(*) FROM Medicines";
            using (var command = new SqlCommand(checkMedicines, connection))
            {
                int count = (int)command.ExecuteScalar();
                if (count == 0)
                {
                    // Insert sample medicines
                    string insertMedicines = @"
                        INSERT INTO Medicines (Name, Category, Price, Quantity) VALUES
                        ('Paracetamol 500mg', 'Pain Relief', 5.50, 100),
                        ('Amoxicillin 250mg', 'Antibiotics', 12.75, 50),
                        ('Ibuprofen 400mg', 'Pain Relief', 8.25, 75),
                        ('Omeprazole 20mg', 'Gastric', 15.00, 30),
                        ('Cetirizine 10mg', 'Allergy', 7.50, 60),
                        ('Metformin 500mg', 'Diabetes', 18.25, 40),
                        ('Amlodipine 5mg', 'Blood Pressure', 22.50, 25),
                        ('Simvastatin 20mg', 'Cholesterol', 28.75, 35)";

                    using (var insertCommand = new SqlCommand(insertMedicines, connection))
                    {
                        insertCommand.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}

