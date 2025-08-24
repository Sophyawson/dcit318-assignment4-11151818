-- Create PharmacyDB Database
CREATE DATABASE PharmacyDB;
GO

USE PharmacyDB;
GO

-- Create Medicines table
CREATE TABLE Medicines (
    MedicineID INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Category VARCHAR(50) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Quantity INT NOT NULL
);

-- Create Sales table
CREATE TABLE Sales (
    SaleID INT IDENTITY(1,1) PRIMARY KEY,
    MedicineID INT NOT NULL,
    QuantitySold INT NOT NULL,
    SaleDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MedicineID) REFERENCES Medicines(MedicineID)
);

-- Create stored procedure: AddMedicine
CREATE PROCEDURE AddMedicine
    @Name VARCHAR(100),
    @Category VARCHAR(50),
    @Price DECIMAL(10,2),
    @Quantity INT
AS
BEGIN
    INSERT INTO Medicines (Name, Category, Price, Quantity)
    VALUES (@Name, @Category, @Price, @Quantity);
END
GO

-- Create stored procedure: SearchMedicine
CREATE PROCEDURE SearchMedicine
    @SearchTerm VARCHAR(100)
AS
BEGIN
    SELECT MedicineID, Name, Category, Price, Quantity
    FROM Medicines
    WHERE Name LIKE '%' + @SearchTerm + '%' 
       OR Category LIKE '%' + @SearchTerm + '%'
    ORDER BY Name;
END
GO

-- Create stored procedure: UpdateStock
CREATE PROCEDURE UpdateStock
    @MedicineID INT,
    @Quantity INT
AS
BEGIN
    UPDATE Medicines
    SET Quantity = @Quantity
    WHERE MedicineID = @MedicineID;
END
GO

-- Create stored procedure: RecordSale
CREATE PROCEDURE RecordSale
    @MedicineID INT,
    @QuantitySold INT
AS
BEGIN
    BEGIN TRANSACTION;
    
    -- Insert sale record
    INSERT INTO Sales (MedicineID, QuantitySold, SaleDate)
    VALUES (@MedicineID, @QuantitySold, GETDATE());
    
    -- Update medicine quantity
    UPDATE Medicines
    SET Quantity = Quantity - @QuantitySold
    WHERE MedicineID = @MedicineID;
    
    COMMIT TRANSACTION;
END
GO

-- Create stored procedure: GetAllMedicines
CREATE PROCEDURE GetAllMedicines
AS
BEGIN
    SELECT MedicineID, Name, Category, Price, Quantity
    FROM Medicines
    ORDER BY Name;
END
GO

-- Insert sample data for Medicines
INSERT INTO Medicines (Name, Category, Price, Quantity) VALUES
('Paracetamol 500mg', 'Pain Relief', 5.50, 100),
('Amoxicillin 250mg', 'Antibiotics', 12.75, 50),
('Ibuprofen 400mg', 'Pain Relief', 8.25, 75),
('Omeprazole 20mg', 'Gastric', 15.00, 30),
('Cetirizine 10mg', 'Allergy', 7.50, 60),
('Metformin 500mg', 'Diabetes', 18.25, 40),
('Amlodipine 5mg', 'Blood Pressure', 22.50, 25),
('Simvastatin 20mg', 'Cholesterol', 28.75, 35);

-- Insert sample sales data
INSERT INTO Sales (MedicineID, QuantitySold, SaleDate) VALUES
(1, 5, '2024-01-15 10:30:00'),
(2, 2, '2024-01-15 11:15:00'),
(3, 3, '2024-01-15 14:20:00'),
(1, 2, '2024-01-16 09:45:00'),
(4, 1, '2024-01-16 16:30:00'),
(5, 4, '2024-01-17 12:00:00');

GO
