namespace TurboMartPOS.User_Control
{
    partial class SalesReport
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            RevenueChart = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            SalesChart = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            btnLoadChart = new Guna.UI2.WinForms.Guna2Button();
            cmbFilterType = new Guna.UI2.WinForms.Guna2ComboBox();
            lblRevenue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblSalesCount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblProductName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblManageProducts = new Guna.UI2.WinForms.Guna2HtmlLabel();
            cartesianChart1 = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            cartesianChart2 = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            guna2ComboBox1 = new Guna.UI2.WinForms.Guna2ComboBox();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            ElipseSalesReport = new Guna.UI2.WinForms.Guna2Elipse(components);
            SuspendLayout();
            // 
            // RevenueChart
            // 
            RevenueChart.BorderStyle = BorderStyle.Fixed3D;
            RevenueChart.Location = new Point(755, 428);
            RevenueChart.Margin = new Padding(6);
            RevenueChart.MatchAxesScreenDataRatio = false;
            RevenueChart.Name = "RevenueChart";
            RevenueChart.Size = new Size(628, 606);
            RevenueChart.TabIndex = 14;
            // 
            // SalesChart
            // 
            SalesChart.BorderStyle = BorderStyle.Fixed3D;
            SalesChart.Location = new Point(37, 428);
            SalesChart.Margin = new Padding(6);
            SalesChart.MatchAxesScreenDataRatio = false;
            SalesChart.Name = "SalesChart";
            SalesChart.Size = new Size(628, 606);
            SalesChart.TabIndex = 13;
            // 
            // btnLoadChart
            // 
            btnLoadChart.BorderRadius = 15;
            btnLoadChart.Cursor = Cursors.Hand;
            btnLoadChart.CustomizableEdges = customizableEdges1;
            btnLoadChart.DisabledState.BorderColor = Color.DarkGray;
            btnLoadChart.DisabledState.CustomBorderColor = Color.DarkGray;
            btnLoadChart.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnLoadChart.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnLoadChart.FillColor = Color.CadetBlue;
            btnLoadChart.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoadChart.ForeColor = Color.White;
            btnLoadChart.Location = new Point(541, 238);
            btnLoadChart.Margin = new Padding(6);
            btnLoadChart.Name = "btnLoadChart";
            btnLoadChart.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnLoadChart.Size = new Size(217, 83);
            btnLoadChart.TabIndex = 12;
            btnLoadChart.Text = "Load Chart";
            // 
            // cmbFilterType
            // 
            cmbFilterType.BackColor = Color.Transparent;
            cmbFilterType.CustomizableEdges = customizableEdges3;
            cmbFilterType.DrawMode = DrawMode.OwnerDrawFixed;
            cmbFilterType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterType.FocusedColor = Color.FromArgb(94, 148, 255);
            cmbFilterType.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cmbFilterType.Font = new Font("Segoe UI", 10F);
            cmbFilterType.ForeColor = Color.FromArgb(64, 64, 64);
            cmbFilterType.ItemHeight = 30;
            cmbFilterType.Location = new Point(413, 169);
            cmbFilterType.Margin = new Padding(6);
            cmbFilterType.Name = "cmbFilterType";
            cmbFilterType.ShadowDecoration.CustomizableEdges = customizableEdges4;
            cmbFilterType.Size = new Size(461, 36);
            cmbFilterType.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            cmbFilterType.TabIndex = 11;
            // 
            // lblRevenue
            // 
            lblRevenue.BackColor = Color.Transparent;
            lblRevenue.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRevenue.ForeColor = Color.FromArgb(64, 64, 64);
            lblRevenue.Location = new Point(1068, 373);
            lblRevenue.Margin = new Padding(6);
            lblRevenue.Name = "lblRevenue";
            lblRevenue.Size = new Size(121, 43);
            lblRevenue.TabIndex = 8;
            lblRevenue.Text = "Revenue";
            // 
            // lblSalesCount
            // 
            lblSalesCount.BackColor = Color.Transparent;
            lblSalesCount.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSalesCount.ForeColor = Color.FromArgb(64, 64, 64);
            lblSalesCount.Location = new Point(220, 373);
            lblSalesCount.Margin = new Padding(6);
            lblSalesCount.Name = "lblSalesCount";
            lblSalesCount.Size = new Size(164, 43);
            lblSalesCount.TabIndex = 9;
            lblSalesCount.Text = "Sales Count";
            // 
            // lblProductName
            // 
            lblProductName.BackColor = Color.Transparent;
            lblProductName.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductName.ForeColor = Color.FromArgb(64, 64, 64);
            lblProductName.Location = new Point(512, 109);
            lblProductName.Margin = new Padding(6);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(246, 43);
            lblProductName.TabIndex = 10;
            lblProductName.Text = "Weekly / Monthly";
            // 
            // lblManageProducts
            // 
            lblManageProducts.BackColor = Color.Transparent;
            lblManageProducts.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            lblManageProducts.ForeColor = Color.CadetBlue;
            lblManageProducts.Location = new Point(498, -114);
            lblManageProducts.Margin = new Padding(6);
            lblManageProducts.Name = "lblManageProducts";
            lblManageProducts.Size = new Size(251, 51);
            lblManageProducts.TabIndex = 7;
            lblManageProducts.Text = "Sales Report";
            // 
            // cartesianChart1
            // 
            cartesianChart1.BorderStyle = BorderStyle.Fixed3D;
            cartesianChart1.Location = new Point(847, 434);
            cartesianChart1.Margin = new Padding(6);
            cartesianChart1.MatchAxesScreenDataRatio = false;
            cartesianChart1.Name = "cartesianChart1";
            cartesianChart1.Size = new Size(713, 712);
            cartesianChart1.TabIndex = 14;
            // 
            // cartesianChart2
            // 
            cartesianChart2.BorderStyle = BorderStyle.Fixed3D;
            cartesianChart2.Location = new Point(35, 434);
            cartesianChart2.Margin = new Padding(6);
            cartesianChart2.MatchAxesScreenDataRatio = false;
            cartesianChart2.Name = "cartesianChart2";
            cartesianChart2.Size = new Size(731, 712);
            cartesianChart2.TabIndex = 13;
            // 
            // guna2Button1
            // 
            guna2Button1.BorderRadius = 15;
            guna2Button1.Cursor = Cursors.Hand;
            guna2Button1.CustomizableEdges = customizableEdges5;
            guna2Button1.DisabledState.BorderColor = Color.DarkGray;
            guna2Button1.DisabledState.CustomBorderColor = Color.DarkGray;
            guna2Button1.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            guna2Button1.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            guna2Button1.FillColor = Color.CadetBlue;
            guna2Button1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2Button1.ForeColor = Color.White;
            guna2Button1.Location = new Point(613, 197);
            guna2Button1.Margin = new Padding(6);
            guna2Button1.Name = "guna2Button1";
            guna2Button1.ShadowDecoration.CustomizableEdges = customizableEdges6;
            guna2Button1.Size = new Size(217, 83);
            guna2Button1.TabIndex = 12;
            guna2Button1.Text = "Load Chart";
            guna2Button1.Click += btnLoadChart_Click;
            // 
            // guna2ComboBox1
            // 
            guna2ComboBox1.BackColor = Color.Transparent;
            guna2ComboBox1.CustomizableEdges = customizableEdges7;
            guna2ComboBox1.DrawMode = DrawMode.OwnerDrawFixed;
            guna2ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            guna2ComboBox1.FocusedColor = Color.FromArgb(94, 148, 255);
            guna2ComboBox1.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2ComboBox1.Font = new Font("Segoe UI", 10F);
            guna2ComboBox1.ForeColor = Color.FromArgb(64, 64, 64);
            guna2ComboBox1.ItemHeight = 30;
            guna2ComboBox1.Items.AddRange(new object[] { "Weekly", "Monthly" });
            guna2ComboBox1.Location = new Point(481, 108);
            guna2ComboBox1.Margin = new Padding(6);
            guna2ComboBox1.Name = "guna2ComboBox1";
            guna2ComboBox1.ShadowDecoration.CustomizableEdges = customizableEdges8;
            guna2ComboBox1.Size = new Size(461, 36);
            guna2ComboBox1.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            guna2ComboBox1.TabIndex = 11;
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.ForeColor = Color.FromArgb(64, 64, 64);
            guna2HtmlLabel1.Location = new Point(1160, 379);
            guna2HtmlLabel1.Margin = new Padding(6);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(121, 43);
            guna2HtmlLabel1.TabIndex = 8;
            guna2HtmlLabel1.Text = "Revenue";
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel2.ForeColor = Color.FromArgb(64, 64, 64);
            guna2HtmlLabel2.Location = new Point(307, 379);
            guna2HtmlLabel2.Margin = new Padding(6);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(164, 43);
            guna2HtmlLabel2.TabIndex = 9;
            guna2HtmlLabel2.Text = "Sales Count";
            // 
            // guna2HtmlLabel3
            // 
            guna2HtmlLabel3.BackColor = Color.Transparent;
            guna2HtmlLabel3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel3.ForeColor = Color.FromArgb(64, 64, 64);
            guna2HtmlLabel3.Location = new Point(580, 48);
            guna2HtmlLabel3.Margin = new Padding(6);
            guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            guna2HtmlLabel3.Size = new Size(246, 43);
            guna2HtmlLabel3.TabIndex = 10;
            guna2HtmlLabel3.Text = "Weekly / Monthly";
            // 
            // guna2HtmlLabel4
            // 
            guna2HtmlLabel4.BackColor = Color.Transparent;
            guna2HtmlLabel4.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            guna2HtmlLabel4.ForeColor = Color.CadetBlue;
            guna2HtmlLabel4.Location = new Point(580, -71);
            guna2HtmlLabel4.Margin = new Padding(6);
            guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            guna2HtmlLabel4.Size = new Size(251, 51);
            guna2HtmlLabel4.TabIndex = 7;
            guna2HtmlLabel4.Text = "Sales Report";
            // 
            // ElipseSalesReport
            // 
            ElipseSalesReport.BorderRadius = 0;
            ElipseSalesReport.TargetControl = this;
            // 
            // SalesReport
            // 
            Controls.Add(cartesianChart1);
            Controls.Add(cartesianChart2);
            Controls.Add(guna2Button1);
            Controls.Add(guna2ComboBox1);
            Controls.Add(guna2HtmlLabel1);
            Controls.Add(guna2HtmlLabel2);
            Controls.Add(guna2HtmlLabel3);
            Controls.Add(guna2HtmlLabel4);
            Name = "SalesReport";
            Size = new Size(1701, 1198);
            ResumeLayout(false);
            PerformLayout();
            // 
            // SalesReport

        }

        #endregion

        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart RevenueChart;
        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart SalesChart;
        private Guna.UI2.WinForms.Guna2Button btnLoadChart;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFilterType;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblRevenue;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSalesCount;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblProductName;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblManageProducts;
        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianChart1;
        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianChart2;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2ComboBox guna2ComboBox1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2Elipse ElipseSalesReport;
    }
}
