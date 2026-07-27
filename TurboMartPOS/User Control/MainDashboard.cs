using System;
using System.Drawing;
using System.Windows.Forms;

namespace TurboMartPOS.User_Control
{
    public partial class MainDashboard : Form
    {
        public MainDashboard()
        {
            InitializeComponent();
            sales1 = new Sales();
            sales1.Dock = DockStyle.Fill;
            panel2.Controls.Add(sales1);
        }

        private void MainDashboard_Load(object sender, EventArgs e)
        {
            ShowSales();
        }

        private void btnManageProducts_Click(object sender, EventArgs e)
        {
            ShowManageProducts();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            ShowSales();
        }

        private void btnSalesReport_Click(object sender, EventArgs e)
        {
            ShowSalesReport();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Close the dashboard and show the login form
            this.Close();
            var loginForm = new LoginForm();
            loginForm.Show();
        }

        private void ShowSales()
        {
            if (sales1 != null)
            {
                sales1.Visible = true;
                sales1.BringToFront();
            }
            if (manageProduct1 != null)
                manageProduct1.Visible = false;
            if (salesReport1 != null)
                salesReport1.Visible = false;
        }

        private void ShowManageProducts()
        {
            if (manageProduct1 != null)
            {
                manageProduct1.Visible = true;
                manageProduct1.BringToFront();
            }
            if (sales1 != null)
                sales1.Visible = false;
            if (salesReport1 != null)
                salesReport1.Visible = false;
        }

        private void ShowSalesReport()
        {
            if (salesReport1 != null)
            {
                salesReport1.Visible = true;
                salesReport1.BringToFront();
            }
            if (sales1 != null)
                sales1.Visible = false;
            if (manageProduct1 != null)
                manageProduct1.Visible = false;
        }

        // Optional: Empty event handlers can be removed or left for designer compatibility
        private void guna2HtmlLabel1_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void salesReport1_Load(object sender, EventArgs e) { }

        private void manageProduct1_Load(object sender, EventArgs e)
        {

        }
    }
}