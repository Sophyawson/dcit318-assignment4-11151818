# DCIT 318: Programming II - Assignment 4

This repository contains two Windows Forms applications for DCIT 318 Assignment 4:

## Question 1: Medical Appointment Booking System

A Windows Forms application that allows patients to book appointments, view available doctors, search and filter appointments, and manage existing bookings.

## Question 2: Pharmacy Inventory System

A Windows Forms application for pharmacy inventory management with medicine tracking, sales recording, and stock updates using stored procedures.

## Prerequisites

- Visual Studio 2019 or later
- SQL Server (Express, Developer, or Enterprise)
- .NET Framework 4.7.2 or later

## Setup Instructions

### 1. Database Setup

#### For Medical Appointment System (Question 1)

1. Open SQL Server Management Studio
2. Connect to your SQL Server instance
3. Open and execute the script: `MedicalAppointmentSystem/Database/MedicalDB.sql`
4. This will create the `MedicalDB` database with tables and sample data

#### For Pharmacy Inventory System (Question 2)

1. Open SQL Server Management Studio
2. Connect to your SQL Server instance
3. Open and execute the script: `PharmacyInventorySystem/Database/PharmacyDB.sql`
4. This will create the `PharmacyDB` database with tables, stored procedures, and sample data

### 2. Connection String Configuration

#### Medical Appointment System

- Open `MedicalAppointmentSystem/App.config`
- Update the connection string if needed:

```xml
<connectionString="Data Source=YOUR_SERVER_NAME;Initial Catalog=MedicalDB;Integrated Security=True;" />
```

#### Pharmacy Inventory System

- Open `PharmacyInventorySystem/App.config`
- Update the connection string if needed:

```xml
<connectionString="Data Source=YOUR_SERVER_NAME;Initial Catalog=PharmacyDB;Integrated Security=True;" />
```

### 3. Building and Running the Applications

#### Medical Appointment System

1. Open `MedicalAppointmentSystem/MedicalAppointmentSystem.csproj` in Visual Studio
2. Build the solution (Ctrl+Shift+B)
3. Run the application (F5)

### Pharmacy Inventory System

1. Open `PharmacyInventorySystem/PharmacyInventorySystem.csproj` in Visual Studio
2. Build the solution (Ctrl+Shift+B)
3. Run the application (F5)

## Features Implemented

### Medical Appointment System (Question 1)

#### Database Design

- **Doctors Table**: DoctorID, FullName, Specialty, Availability
- **Patients Table**: PatientID, FullName, Email
- **Appointments Table**: AppointmentID, DoctorID, PatientID, AppointmentDate, Notes

#### Windows Forms

- **MainForm**: Landing page with navigation buttons
- **DoctorListForm**: Displays all doctors using DataGridView
- **AppointmentForm**: Allows booking appointments with validation
- **ManageAppointmentForm**: View, search, update, and delete appointments
- **UpdateAppointmentForm**: Modify existing appointment details

#### ADO.NET Implementation

- SqlConnection for database connectivity
- SqlCommand with parameters for CRUD operations
- SqlDataReader for data retrieval
- SqlDataAdapter and DataSet for appointment management
- Proper exception handling with try-catch blocks

### Pharmacy Inventory System (Question 2)

#### Database Design

- **Medicines Table**: MedicineID, Name, Category, Price, Quantity
- **Sales Table**: SaleID, MedicineID, QuantitySold, SaleDate

#### Stored Procedures

- `AddMedicine(@Name, @Category, @Price, @Quantity)`
- `SearchMedicine(@SearchTerm)`
- `UpdateStock(@MedicineID, @Quantity)`
- `RecordSale(@MedicineID, @QuantitySold)`
- `GetAllMedicines()`

#### Windows Forms

- **MainForm**: Complete inventory management interface
- **ViewSalesForm**: Display recorded sales with calculations

#### Features

- Add new medicines with validation
- Search medicines by name or category
- Update stock levels
- Record sales with automatic stock reduction
- View all medicines and sales records
- Input validation and error handling

## Technical Implementation

### ADO.NET Components Used

- **Data Providers**: SqlClient for SQL Server
- **Data Readers**: SqlDataReader for efficient data retrieval
- **DataSets**: For managing appointment data
- **DataAdapters**: SqlDataAdapter for DataSet operations
- **Command Objects**: SqlCommand with parameters
- **Event-Driven Logic**: Button clicks, form events, validation

### Windows Forms Controls

- TextBox, ComboBox, Button, DateTimePicker, DataGridView
- Event handlers for Click, SelectedIndexChanged, TextChanged
- Partial classes for UI and logic separation

### Database Operations

- **CommandType.Text**: For direct SQL queries
- **CommandType.StoredProcedure**: For stored procedure calls
- **ExecuteReader()**: For data retrieval
- **ExecuteNonQuery()**: For INSERT, UPDATE, DELETE operations
- **ExecuteScalar()**: For single value returns

### Exception Handling

- Try-catch blocks around all database operations
- User-friendly error messages using MessageBox.Show
- Proper connection disposal in finally blocks

## Sample Data

### Medical Appointment System

- 7 doctors with various specialties
- 7 patients with email addresses
- 5 sample appointments

### Pharmacy Inventory System

- 8 sample medicines across different categories
- 6 sample sales records

## Screenshots

The application includes comprehensive functionality for:

- Booking appointments
- Managing doctor and patient information
- Searching and filtering data
- Updating and deleting records
- Inventory management
- Sales tracking

## Notes

- Both applications use Windows Authentication for SQL Server
- Connection strings are stored in App.config files
- All database operations include proper error handling
- Forms are implemented as partial classes
- Event handlers are properly wired up for all controls
- Input validation is implemented for all user inputs

## Troubleshooting

1. **Connection Error**: Ensure SQL Server is running and connection string is correct
2. **Database Not Found**: Execute the SQL scripts to create databases
3. **Build Errors**: Ensure .NET Framework 4.7.2 is installed
4. **Permission Errors**: Ensure Windows Authentication is enabled for SQL Server

## Submission Requirements

- Complete Visual Studio project folders for both applications
- Screenshots of all working features
- Database scripts with sample data
- Proper documentation and comments in code
