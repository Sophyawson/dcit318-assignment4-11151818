-- Create MedicalDB Database
CREATE DATABASE MedicalDB;
GO

USE MedicalDB;
GO

-- Create Doctors table
CREATE TABLE Doctors (
    DoctorID INT IDENTITY(1,1) PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Specialty VARCHAR(50) NOT NULL,
    Availability BIT DEFAULT 1
);

-- Create Patients table
CREATE TABLE Patients (
    PatientID INT IDENTITY(1,1) PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL
);

-- Create Appointments table
CREATE TABLE Appointments (
    AppointmentID INT IDENTITY(1,1) PRIMARY KEY,
    DoctorID INT NOT NULL,
    PatientID INT NOT NULL,
    AppointmentDate DATETIME NOT NULL,
    Notes VARCHAR(500),
    FOREIGN KEY (DoctorID) REFERENCES Doctors(DoctorID),
    FOREIGN KEY (PatientID) REFERENCES Patients(PatientID)
);

-- Insert sample data for Doctors
INSERT INTO Doctors (FullName, Specialty, Availability) VALUES
('Dr. Samantha Aikins', 'Neurology', 1),
('Dr. Stephanie Gyekye', 'Orthopedics', 1),
('Dr. Henry Tackie', 'Oncology', 0),
('Dr. Princess Burland', 'Gynecology', 1),
('Dr. Sophia Kissi', 'Psychiatry', 1),
('Dr. Esther Boadiwaa', 'ENT', 0),
('Dr. Lordina Asante', 'Radiology', 1);

-- Insert sample data for Patients
INSERT INTO Patients (FullName, Email) VALUES
('Yaa Kwakye', 'yaa.kwakye@gmail.com'),
('Selim Fiagome', 'selim.fiagome@gmail.com'),
('Esther Tetteh', 'esther.tetteh@gmail.com'),
('Kodwo Annan', 'kodwo.annan@gmail.com'),
('Marian Otiwah', 'marian.otiwah@gmail.com'),
('Augustina Bugyei', 'augustina.bugyei@gmail.com'),
('Sophia Yawson', 'sophia.yawson@gmail.com');

-- Insert sample appointments
INSERT INTO Appointments (DoctorID, PatientID, AppointmentDate, Notes) VALUES
(1, 1, '2024-01-15 10:00:00', 'Regular checkup'),
(2, 2, '2024-01-16 14:30:00', 'Follow-up appointment'),
(4, 3, '2024-01-17 09:00:00', 'Initial consultation'),
(5, 4, '2024-01-18 11:00:00', 'Therapy session'),
(7, 5, '2024-01-19 15:00:00', 'X-ray examination');

GO
