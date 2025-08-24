using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PharmacyInventorySystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadAllMedicines();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMedicineName = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtMedicineName = new System.Windows.Forms.TextBox();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnAddMedicine = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnUpdateStock = new System.Windows.Forms.Button();
            this.btnRecordSale = new System.Windows.Forms.Button();
            this.btnViewAll = new System.Windows.Forms.Button();
            this.dgvMedicines = new System.Windows.Forms.DataGridView();
            this.lblUpdateStock = new System.Windows.Forms.Label();
            this.txtUpdateQuantity = new System.Windows.Forms.TextBox();
            this.lblRecordSale = new System.Windows.Forms.Label();
            this.txtSaleQuantity = new System.Windows.Forms.TextBox();
            this.btnViewSales = new System.Windows.Forms.Button();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.btnTestDatabase = new System.Windows.Forms.Button();
            this.btnTestPharmacyDB = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(300, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(250, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Pharmacy Inventory System";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMedicineName
            // 
            this.lblMedicineName.AutoSize = true;
            this.lblMedicineName.Location = new System.Drawing.Point(50, 70);
            this.lblMedicineName.Name = "lblMedicineName";
            this.lblMedicineName.Size = new System.Drawing.Size(84, 13);
            this.lblMedicineName.TabIndex = 1;
            this.lblMedicineName.Text = "Medicine Name:";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(50, 100);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(52, 13);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "Category:";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(50, 130);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(34, 13);
            this.lblPrice.TabIndex = 3;
            this.lblPrice.Text = "Price:";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(50, 160);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(49, 13);
            this.lblQuantity.TabIndex = 4;
            this.lblQuantity.Text = "Quantity:";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(50, 200);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(44, 13);
            this.lblSearch.TabIndex = 5;
            this.lblSearch.Text = "Search:";
            // 
            // txtMedicineName
            // 
            this.txtMedicineName.Location = new System.Drawing.Point(150, 67);
            this.txtMedicineName.Name = "txtMedicineName";
            this.txtMedicineName.Size = new System.Drawing.Size(200, 20);
            this.txtMedicineName.TabIndex = 6;
            // 
            // txtCategory
            // 
            this.txtCategory.Location = new System.Drawing.Point(150, 97);
            this.txtCategory.Name = "txtCategory";
            this.txtCategory.Size = new System.Drawing.Size(200, 20);
            this.txtCategory.TabIndex = 7;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(150, 127);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(200, 20);
            this.txtPrice.TabIndex = 8;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(150, 157);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(200, 20);
            this.txtQuantity.TabIndex = 9;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(150, 197);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 20);
            this.txtSearch.TabIndex = 10;
            // 
            // btnAddMedicine
            // 
            this.btnAddMedicine.Location = new System.Drawing.Point(50, 230);
            this.btnAddMedicine.Name = "btnAddMedicine";
            this.btnAddMedicine.Size = new System.Drawing.Size(100, 30);
            this.btnAddMedicine.TabIndex = 11;
            this.btnAddMedicine.Text = "Add Medicine";
            this.btnAddMedicine.UseVisualStyleBackColor = true;
            this.btnAddMedicine.Click += new System.EventHandler(this.btnAddMedicine_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(160, 230);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 30);
            this.btnSearch.TabIndex = 12;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnUpdateStock
            // 
            this.btnUpdateStock.Location = new System.Drawing.Point(270, 230);
            this.btnUpdateStock.Name = "btnUpdateStock";
            this.btnUpdateStock.Size = new System.Drawing.Size(100, 30);
            this.btnUpdateStock.TabIndex = 13;
            this.btnUpdateStock.Text = "Update Stock";
            this.btnUpdateStock.UseVisualStyleBackColor = true;
            this.btnUpdateStock.Click += new System.EventHandler(this.btnUpdateStock_Click);
            // 
            // btnRecordSale
            // 
            this.btnRecordSale.Location = new System.Drawing.Point(380, 230);
            this.btnRecordSale.Name = "btnRecordSale";
            this.btnRecordSale.Size = new System.Drawing.Size(100, 30);
            this.btnRecordSale.TabIndex = 14;
            this.btnRecordSale.Text = "Record Sale";
            this.btnRecordSale.UseVisualStyleBackColor = true;
            this.btnRecordSale.Click += new System.EventHandler(this.btnRecordSale_Click);
            // 
            // btnViewAll
            // 
            this.btnViewAll.Location = new System.Drawing.Point(490, 230);
            this.btnViewAll.Name = "btnViewAll";
            this.btnViewAll.Size = new System.Drawing.Size(100, 30);
            this.btnViewAll.TabIndex = 15;
            this.btnViewAll.Text = "View All";
            this.btnViewAll.UseVisualStyleBackColor = true;
            this.btnViewAll.Click += new System.EventHandler(this.btnViewAll_Click);
            // 
            // lblUpdateStock
            // 
            this.lblUpdateStock.AutoSize = true;
            this.lblUpdateStock.Location = new System.Drawing.Point(50, 280);
            this.lblUpdateStock.Name = "lblUpdateStock";
            this.lblUpdateStock.Size = new System.Drawing.Size(80, 13);
            this.lblUpdateStock.TabIndex = 16;
            this.lblUpdateStock.Text = "Update Quantity:";
            // 
            // txtUpdateQuantity
            // 
            this.txtUpdateQuantity.Location = new System.Drawing.Point(150, 277);
            this.txtUpdateQuantity.Name = "txtUpdateQuantity";
            this.txtUpdateQuantity.Size = new System.Drawing.Size(100, 20);
            this.txtUpdateQuantity.TabIndex = 17;
            // 
            // lblRecordSale
            // 
            this.lblRecordSale.AutoSize = true;
            this.lblRecordSale.Location = new System.Drawing.Point(300, 280);
            this.lblRecordSale.Name = "lblRecordSale";
            this.lblRecordSale.Size = new System.Drawing.Size(75, 13);
            this.lblRecordSale.TabIndex = 18;
            this.lblRecordSale.Text = "Sale Quantity:";
            // 
            // txtSaleQuantity
            // 
            this.txtSaleQuantity.Location = new System.Drawing.Point(400, 277);
            this.txtSaleQuantity.Name = "txtSaleQuantity";
            this.txtSaleQuantity.Size = new System.Drawing.Size(100, 20);
            this.txtSaleQuantity.TabIndex = 19;
            // 
            // btnViewSales
            // 
            this.btnViewSales.Location = new System.Drawing.Point(600, 230);
            this.btnViewSales.Name = "btnViewSales";
            this.btnViewSales.Size = new System.Drawing.Size(100, 30);
            this.btnViewSales.TabIndex = 20;
            this.btnViewSales.Text = "View Sales";
            this.btnViewSales.UseVisualStyleBackColor = true;
            this.btnViewSales.Click += new System.EventHandler(this.btnViewSales_Click);
            // 
            // btnTestConnection
            // 
            this.btnTestConnection.Location = new System.Drawing.Point(50, 580);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(120, 30);
            this.btnTestConnection.TabIndex = 22;
            this.btnTestConnection.Text = "Test Connection";
            this.btnTestConnection.UseVisualStyleBackColor = true;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            // 
            // btnTestDatabase
            // 
            this.btnTestDatabase.Location = new System.Drawing.Point(180, 580);
            this.btnTestDatabase.Name = "btnTestDatabase";
            this.btnTestDatabase.Size = new System.Drawing.Size(120, 30);
            this.btnTestDatabase.TabIndex = 23;
            this.btnTestDatabase.Text = "Test Database";
            this.btnTestDatabase.UseVisualStyleBackColor = true;
            this.btnTestDatabase.Click += new System.EventHandler(this.btnTestDatabase_Click);
            // 
            // btnTestPharmacyDB
            // 
            this.btnTestPharmacyDB.Location = new System.Drawing.Point(310, 580);
            this.btnTestPharmacyDB.Name = "btnTestPharmacyDB";
            this.btnTestPharmacyDB.Size = new System.Drawing.Size(120, 30);
            this.btnTestPharmacyDB.TabIndex = 24;
            this.btnTestPharmacyDB.Text = "Test PharmacyDB";
            this.btnTestPharmacyDB.UseVisualStyleBackColor = true;
            this.btnTestPharmacyDB.Click += new System.EventHandler(this.btnTestPharmacyDB_Click);
            // 
            // dgvMedicines
            // 
            this.dgvMedicines.AllowUserToAddRows = false;
            this.dgvMedicines.AllowUserToDeleteRows = false;
            this.dgvMedicines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMedicines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicines.Location = new System.Drawing.Point(50, 320);
            this.dgvMedicines.Name = "dgvMedicines";
            this.dgvMedicines.ReadOnly = true;
            this.dgvMedicines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMedicines.Size = new System.Drawing.Size(700, 250);
            this.dgvMedicines.TabIndex = 21;
            this.dgvMedicines.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMedicines_CellClick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblMedicineName);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtMedicineName);
            this.Controls.Add(this.txtCategory);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnAddMedicine);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnUpdateStock);
            this.Controls.Add(this.btnRecordSale);
            this.Controls.Add(this.btnViewAll);
            this.Controls.Add(this.lblUpdateStock);
            this.Controls.Add(this.txtUpdateQuantity);
            this.Controls.Add(this.lblRecordSale);
            this.Controls.Add(this.txtSaleQuantity);
            this.Controls.Add(this.btnViewSales);
            this.Controls.Add(this.btnTestConnection);
            this.Controls.Add(this.btnTestDatabase);
            this.Controls.Add(this.btnTestPharmacyDB);
            this.Controls.Add(this.dgvMedicines);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pharmacy Inventory System";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMedicineName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtMedicineName;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnAddMedicine;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnUpdateStock;
        private System.Windows.Forms.Button btnRecordSale;
        private System.Windows.Forms.Button btnViewAll;
        private System.Windows.Forms.DataGridView dgvMedicines;
        private System.Windows.Forms.Label lblUpdateStock;
        private System.Windows.Forms.TextBox txtUpdateQuantity;
        private System.Windows.Forms.Label lblRecordSale;
        private System.Windows.Forms.TextBox txtSaleQuantity;
        private System.Windows.Forms.Button btnViewSales;
        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.Button btnTestDatabase;
        private System.Windows.Forms.Button btnTestPharmacyDB;

        private void LoadAllMedicines()
        {
            try
            {
                DataTable medicinesTable = SimpleDatabase.GetAllMedicines();
                dgvMedicines.DataSource = medicinesTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading medicines: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddMedicine_Click(object sender, EventArgs e)
        {
            if (ValidateAddMedicineForm())
            {
                try
                {
                    bool result = SimpleDatabase.AddMedicine(
                        txtMedicineName.Text.Trim(),
                        txtCategory.Text.Trim(),
                        Convert.ToDecimal(txtPrice.Text),
                        Convert.ToInt32(txtQuantity.Text)
                    );
                    
                    if (result)
                    {
                        MessageBox.Show("Medicine added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearAddMedicineForm();
                        LoadAllMedicines();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add medicine.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding medicine: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtSearch.Text.Trim();
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    LoadAllMedicines();
                    return;
                }

                DataTable searchResults = SimpleDatabase.SearchMedicines(searchTerm);
                dgvMedicines.DataSource = searchResults;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching medicines: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.SelectedRows.Count > 0 && ValidateUpdateStockForm())
            {
                try
                {
                    DataGridViewRow selectedRow = dgvMedicines.SelectedRows[0];
                    int medicineId = Convert.ToInt32(selectedRow.Cells["MedicineID"].Value);
                    int newQuantity = Convert.ToInt32(txtUpdateQuantity.Text);

                    bool result = SimpleDatabase.UpdateStock(medicineId, newQuantity);
                    
                    if (result)
                    {
                        MessageBox.Show("Stock updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtUpdateQuantity.Clear();
                        LoadAllMedicines();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating stock: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a medicine and enter a valid quantity.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRecordSale_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.SelectedRows.Count > 0 && ValidateRecordSaleForm())
            {
                try
                {
                    DataGridViewRow selectedRow = dgvMedicines.SelectedRows[0];
                    int medicineId = Convert.ToInt32(selectedRow.Cells["MedicineID"].Value);
                    int saleQuantity = Convert.ToInt32(txtSaleQuantity.Text);
                    int currentStock = Convert.ToInt32(selectedRow.Cells["Quantity"].Value);

                    if (saleQuantity > currentStock)
                    {
                        MessageBox.Show("Sale quantity cannot exceed current stock.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    bool result = SimpleDatabase.RecordSale(medicineId, saleQuantity);
                    
                    if (result)
                    {
                        MessageBox.Show("Sale recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtSaleQuantity.Clear();
                        LoadAllMedicines();
                    }
                    else
                    {
                        MessageBox.Show("Failed to record sale.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error recording sale: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a medicine and enter a valid sale quantity.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadAllMedicines();
            txtSearch.Clear();
        }

        private void btnViewSales_Click(object sender, EventArgs e)
        {
            ViewSalesForm viewSalesForm = new ViewSalesForm();
            viewSalesForm.ShowDialog();
        }

        private void dgvMedicines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle cell click events if needed
        }

        private bool ValidateAddMedicineForm()
        {
            if (string.IsNullOrWhiteSpace(txtMedicineName.Text))
            {
                MessageBox.Show("Please enter medicine name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                MessageBox.Show("Please enter category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrice.Text) || !decimal.TryParse(txtPrice.Text, out _))
            {
                MessageBox.Show("Please enter a valid price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtQuantity.Text) || !int.TryParse(txtQuantity.Text, out _))
            {
                MessageBox.Show("Please enter a valid quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool ValidateUpdateStockForm()
        {
            if (string.IsNullOrWhiteSpace(txtUpdateQuantity.Text) || !int.TryParse(txtUpdateQuantity.Text, out _))
            {
                MessageBox.Show("Please enter a valid quantity for stock update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool ValidateRecordSaleForm()
        {
            if (string.IsNullOrWhiteSpace(txtSaleQuantity.Text) || !int.TryParse(txtSaleQuantity.Text, out _))
            {
                MessageBox.Show("Please enter a valid sale quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearAddMedicineForm()
        {
            txtMedicineName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            DatabaseTest.TestConnection();
        }

        private void btnTestDatabase_Click(object sender, EventArgs e)
        {
            DatabaseTest.TestDatabaseCreation();
        }

        private void btnTestPharmacyDB_Click(object sender, EventArgs e)
        {
            DatabaseTest.TestPharmacyDBConnection();
        }
    }
}
