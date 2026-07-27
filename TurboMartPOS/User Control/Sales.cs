using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TurboMartPOS.User_Control
{
    public partial class Sales : UserControl
    {
        private readonly BindingSource bindingSource = new BindingSource();

        public Sales()
        {
            InitializeComponent();
            LoadProducts();
            UpdateChangeLabel();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }

            var selectedRow = dgvProducts.SelectedRows[0];
            string productName = selectedRow.Cells["ProductName"].Value?.ToString() ?? "";
            if (!decimal.TryParse(selectedRow.Cells["Price"].Value?.ToString(), out decimal productPrice))
            {
                MessageBox.Show("Invalid product price.");
                return;
            }

            if (!int.TryParse(nudQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Quantity must be a positive number.");
                return;
            }

            decimal total = productPrice * quantity;
            dgvCart.Rows.Add(productName, quantity, productPrice.ToString("0.00"), total.ToString("0.00"));
            nudQuantity.Text = "";
            UpdateTotals();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                dgvCart.Rows.RemoveAt(dgvCart.SelectedRows[0].Index);
                UpdateTotals();
            }
            else
            {
                MessageBox.Show("Please select an item to remove.");
            }
        }

        private void UpdateTotals()
        {
            decimal subtotal = 0;
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                if (row.IsNewRow) continue;
                if (decimal.TryParse(row.Cells[3].Value?.ToString(), out decimal rowTotal))
                {
                    subtotal += rowTotal;
                }
            }

            decimal vatRate = 0.13m;
            decimal vat = subtotal * vatRate;
            decimal grandTotal = subtotal + vat;

            lblSubtotal.Text = $"Subtotal: {subtotal:0.00}";
            lblTax.Text = $"VAT (13%): {vat:0.00}";
            lblGrandTotal.Text = $"GrandTotal: {grandTotal:0.00}";

            UpdateChangeLabel();
        }

        private void UpdateChangeLabel()
        {
            if (decimal.TryParse(txtReceivedAmount.Text, out decimal cashPaid) &&
                decimal.TryParse(lblGrandTotal.Text.Replace("GrandTotal:", "").Trim(), out decimal grandTotal))
            {
                decimal change = cashPaid - grandTotal;
                lblChange.Text = $"Change: {change:0.00}";
            }
            else
            {
                lblChange.Text = "Change: 0.00";
            }
        }

        private void txtCash_TextChanged(object sender, EventArgs e)
        {
            UpdateChangeLabel();
        }

        private void btnCompleteTransaction_Click(object sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Add products to the cart before completing the transaction.");
                return;
            }

            if (!decimal.TryParse(txtReceivedAmount.Text, out decimal receivedAmount))
            {
                MessageBox.Show("Please enter a valid received amount.");
                return;
            }

            if (!decimal.TryParse(lblSubtotal.Text.Replace("Subtotal:", "").Trim(), out decimal subtotal) ||
                !decimal.TryParse(lblTax.Text.Replace("VAT (13%):", "").Trim(), out decimal tax) ||
                !decimal.TryParse(lblGrandTotal.Text.Replace("GrandTotal:", "").Trim(), out decimal grandTotal))
            {
                MessageBox.Show("Invalid totals. Please check the cart.");
                return;
            }

            decimal change = receivedAmount - grandTotal;
            if (change < 0)
            {
                MessageBox.Show("Received amount is less than the total.");
                return;
            }

            lblChange.Text = $"Change: {change:0.00}";

            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    // Insert payment and get PaymentID
                    SqlCommand cmd = new SqlCommand(
                        @"INSERT INTO Payment (Subtotal, Tax, TotalAmount, CashReceived, ReturnedCash)
                          OUTPUT INSERTED.PaymentID
                          VALUES (@subtotal, @tax, @total, @received, @change)", con, transaction);

                    cmd.Parameters.AddWithValue("@subtotal", subtotal);
                    cmd.Parameters.AddWithValue("@tax", tax);
                    cmd.Parameters.AddWithValue("@total", grandTotal);
                    cmd.Parameters.AddWithValue("@received", receivedAmount);
                    cmd.Parameters.AddWithValue("@change", change);

                    object result = cmd.ExecuteScalar();
                    if (result == null)
                        throw new Exception("Transaction insertion failed.");

                    int paymentId = Convert.ToInt32(result);

                    // Insert payment details
                    foreach (DataGridViewRow row in dgvCart.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string productName = row.Cells[0].Value?.ToString() ?? "Unknown";
                        decimal price = 0;
                        if (!decimal.TryParse(row.Cells[2].Value?.ToString(), out price))
                            price = 0;

                        SqlCommand detailCmd = new SqlCommand(
                            @"INSERT INTO PaymentDetails (PaymentID, ProductName, Price)
                              VALUES (@paymentId, @productName, @price)", con, transaction);

                        detailCmd.Parameters.AddWithValue("@paymentId", paymentId);
                        detailCmd.Parameters.AddWithValue("@productName", productName);
                        detailCmd.Parameters.AddWithValue("@price", price);

                        detailCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show("Transaction completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear UI
                    dgvCart.Rows.Clear();
                    lblSubtotal.Text = "Subtotal: 0.00";
                    lblTax.Text = "VAT (13%): 0.00";
                    lblGrandTotal.Text = "GrandTotal: 0.00";
                    lblChange.Text = "Change: 0.00";
                    txtReceivedAmount.Text = "";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Transaction failed.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.ToLower();
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                    if (row.IsNewRow) continue;
                string productName = row.Cells["ProductName"].Value?.ToString()?.ToLower() ?? "";
                row.Visible = productName.Contains(searchTerm);
            }
        }

        public void LoadProducts()
        {
            dgvProducts.Rows.Clear();
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ProductName, Price FROM Products", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dgvProducts.Rows.Add(reader["ProductName"].ToString(),
                        Convert.ToDecimal(reader["Price"]).ToString("0.00"));
                }
                reader.Close();
            }
        }

        // Event handlers for label clicks and DataGridView cell clicks can remain empty or be implemented as needed.
        private void lblSubtotal_Click(object sender, EventArgs e) { }
        private void lblTax_Click(object sender, EventArgs e) { }
        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}