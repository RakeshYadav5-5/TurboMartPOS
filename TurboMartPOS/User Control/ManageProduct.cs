using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TurboMartPOS.User_Control
{
    public partial class ManageProduct : UserControl
    {
        public ManageProduct()
        {
            InitializeComponent();
        }

             private void LoadProducts()
        {
            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Products", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvProducts.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
               MessageBox.Show("Error loading products: " + ex.Message);
            }
                       }
       

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Products (ProductName, Price) VALUES (@name, @price)", con);
                cmd.Parameters.AddWithValue("@name", txtProductName.Text);
                cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Product added successfully.");
            // Removed Owner reference, as UserControl does not have Owner
            LoadProducts();
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
                return;

            int productId = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ProductID"].Value);
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Products SET ProductName = @name, Price = @price WHERE ProductID = @id", con);
                cmd.Parameters.AddWithValue("@name", txtProductName.Text);
                cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@id", productId);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Product updated successfully.");
            // Removed Owner reference, as UserControl does not have Owner
            LoadProducts();
            ClearInputs();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
                return;
            int productId = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ProductID"].Value);
            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Products WHERE ProductID = @id", con);
                cmd.Parameters.AddWithValue("@id", productId);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Product deleted successfully.");
            // Removed Owner reference, as UserControl does not have Owner
            LoadProducts();
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtProductName.Text = "";
            txtPrice.Text = "";
        }

        private void ManageProducts_Leave(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ManageProducts_Load(object sender, EventArgs e)
        {
            LoadProducts();
            dgvProducts.ClearSelection(); // Clear selection on load
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
            }
        }

    }

}