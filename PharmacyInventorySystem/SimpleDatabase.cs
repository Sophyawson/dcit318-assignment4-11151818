using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace PharmacyInventorySystem
{
    public static class SimpleDatabase
    {
        private static List<Medicine> medicines = new List<Medicine>();
        private static List<Sale> sales = new List<Sale>();
        private static int nextMedicineId = 1;
        private static int nextSaleId = 1;

        public static void InitializeSampleData()
        {
            if (medicines.Count == 0)
            {
                medicines.Add(new Medicine { MedicineID = nextMedicineId++, Name = "Paracetamol 500mg", Category = "Pain Relief", Price = 5.50m, Quantity = 100 });
                medicines.Add(new Medicine { MedicineID = nextMedicineId++, Name = "Amoxicillin 250mg", Category = "Antibiotics", Price = 12.75m, Quantity = 50 });
                medicines.Add(new Medicine { MedicineID = nextMedicineId++, Name = "Ibuprofen 400mg", Category = "Pain Relief", Price = 8.25m, Quantity = 75 });
                medicines.Add(new Medicine { MedicineID = nextMedicineId++, Name = "Omeprazole 20mg", Category = "Gastric", Price = 15.00m, Quantity = 30 });
                medicines.Add(new Medicine { MedicineID = nextMedicineId++, Name = "Cetirizine 10mg", Category = "Allergy", Price = 7.50m, Quantity = 60 });
                medicines.Add(new Medicine { MedicineID = nextMedicineId++, Name = "Metformin 500mg", Category = "Diabetes", Price = 18.25m, Quantity = 40 });
                medicines.Add(new Medicine { MedicineID = nextMedicineId++, Name = "Amlodipine 5mg", Category = "Blood Pressure", Price = 22.50m, Quantity = 25 });
                medicines.Add(new Medicine { MedicineID = nextMedicineId++, Name = "Simvastatin 20mg", Category = "Cholesterol", Price = 28.75m, Quantity = 35 });
            }
        }

        public static DataTable GetAllMedicines()
        {
            var dt = new DataTable();
            dt.Columns.Add("MedicineID", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("Price", typeof(decimal));
            dt.Columns.Add("Quantity", typeof(int));

            foreach (var medicine in medicines.OrderBy(m => m.Name))
            {
                dt.Rows.Add(medicine.MedicineID, medicine.Name, medicine.Category, medicine.Price, medicine.Quantity);
            }

            return dt;
        }

        public static DataTable SearchMedicines(string searchTerm)
        {
            var dt = new DataTable();
            dt.Columns.Add("MedicineID", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("Price", typeof(decimal));
            dt.Columns.Add("Quantity", typeof(int));

            var results = medicines.Where(m => 
                m.Name.ToLower().Contains(searchTerm.ToLower()) || 
                m.Category.ToLower().Contains(searchTerm.ToLower()))
                .OrderBy(m => m.Name);

            foreach (var medicine in results)
            {
                dt.Rows.Add(medicine.MedicineID, medicine.Name, medicine.Category, medicine.Price, medicine.Quantity);
            }

            return dt;
        }

        public static bool AddMedicine(string name, string category, decimal price, int quantity)
        {
            try
            {
                medicines.Add(new Medicine 
                { 
                    MedicineID = nextMedicineId++, 
                    Name = name, 
                    Category = category, 
                    Price = price, 
                    Quantity = quantity 
                });
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool UpdateStock(int medicineId, int quantity)
        {
            try
            {
                var medicine = medicines.FirstOrDefault(m => m.MedicineID == medicineId);
                if (medicine != null)
                {
                    medicine.Quantity = quantity;
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public static bool RecordSale(int medicineId, int quantitySold)
        {
            try
            {
                var medicine = medicines.FirstOrDefault(m => m.MedicineID == medicineId);
                if (medicine != null && medicine.Quantity >= quantitySold)
                {
                    // Add sale record
                    sales.Add(new Sale 
                    { 
                        SaleID = nextSaleId++, 
                        MedicineID = medicineId, 
                        QuantitySold = quantitySold, 
                        SaleDate = DateTime.Now 
                    });

                    // Update stock
                    medicine.Quantity -= quantitySold;
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public static DataTable GetSales()
        {
            var dt = new DataTable();
            dt.Columns.Add("SaleID", typeof(int));
            dt.Columns.Add("MedicineName", typeof(string));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("QuantitySold", typeof(int));
            dt.Columns.Add("Price", typeof(decimal));
            dt.Columns.Add("TotalAmount", typeof(decimal));
            dt.Columns.Add("SaleDate", typeof(DateTime));

            foreach (var sale in sales.OrderByDescending(s => s.SaleDate))
            {
                var medicine = medicines.FirstOrDefault(m => m.MedicineID == sale.MedicineID);
                if (medicine != null)
                {
                    dt.Rows.Add(
                        sale.SaleID, 
                        medicine.Name, 
                        medicine.Category, 
                        sale.QuantitySold, 
                        medicine.Price, 
                        sale.QuantitySold * medicine.Price, 
                        sale.SaleDate
                    );
                }
            }

            return dt;
        }
    }

    public class Medicine
    {
        public int MedicineID { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    public class Sale
    {
        public int SaleID { get; set; }
        public int MedicineID { get; set; }
        public int QuantitySold { get; set; }
        public DateTime SaleDate { get; set; }
    }
}

