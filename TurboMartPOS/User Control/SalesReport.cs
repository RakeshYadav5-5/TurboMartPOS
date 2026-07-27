using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace TurboMartPOS.User_Control
{
    public partial class SalesReport : UserControl
    {
        public SalesReport()
        {
            InitializeComponent();
            // Populate filter type in constructor or Load event
            cmbFilterType.Items.AddRange(new string[] { "Weekly", "Monthly" });
            cmbFilterType.SelectedIndex = 0;
        }

        private void SalesReport_Load(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnLoadChart_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            string filter = cmbFilterType.SelectedItem?.ToString() ?? "Weekly";
            string salesQuery = "";
            string revenueQuery = "";

            if (filter == "Weekly")
            {
                salesQuery = @"
                    SELECT DATENAME(WEEKDAY, PaymentDate) AS Period, 
                           COUNT(*) AS SalesCount
                    FROM Payment
                    WHERE PaymentDate >= DATEADD(DAY, -7, GETDATE())
                    GROUP BY DATENAME(WEEKDAY, PaymentDate), DATEPART(WEEKDAY, PaymentDate)
                    ORDER BY DATEPART(WEEKDAY, PaymentDate)";

                revenueQuery = @"
                    SELECT DATENAME(WEEKDAY, PaymentDate) AS Period, 
                           SUM(TotalAmount) AS Revenue
                    FROM Payment
                    WHERE PaymentDate >= DATEADD(DAY, -7, GETDATE())
                    GROUP BY DATENAME(WEEKDAY, PaymentDate), DATEPART(WEEKDAY, PaymentDate)
                    ORDER BY DATEPART(WEEKDAY, PaymentDate)";
            }
            else if (filter == "Monthly")
            {
                salesQuery = @"
                    SELECT FORMAT(PaymentDate, 'yyyy-MM') AS Period, 
                           COUNT(*) AS SalesCount
                    FROM Payment
                    WHERE PaymentDate >= DATEADD(MONTH, -6, GETDATE())
                    GROUP BY FORMAT(PaymentDate, 'yyyy-MM')
                    ORDER BY FORMAT(PaymentDate, 'yyyy-MM')";

                revenueQuery = @"
                    SELECT FORMAT(PaymentDate, 'yyyy-MM') AS Period, 
                           SUM(TotalAmount) AS Revenue
                    FROM Payment
                    WHERE PaymentDate >= DATEADD(MONTH, -6, GETDATE())
                    GROUP BY FORMAT(PaymentDate, 'yyyy-MM')
                    ORDER BY FORMAT(PaymentDate, 'yyyy-MM')";
            }

            List<string> labels = new List<string>();
            List<int> salesCounts = new List<int>();
            List<decimal> revenueTotals = new List<decimal>();

            using (SqlConnection con = Database.GetConnection())
            {
                con.Open();

                SqlCommand salesCmd = new SqlCommand(salesQuery, con);
                SqlDataReader reader1 = salesCmd.ExecuteReader();
                while (reader1.Read())
                {
                    labels.Add(reader1["Period"].ToString());
                    salesCounts.Add(Convert.ToInt32(reader1["SalesCount"]));
                }
                reader1.Close();

                SqlCommand revenueCmd = new SqlCommand(revenueQuery, con);
                SqlDataReader reader2 = revenueCmd.ExecuteReader();
                while (reader2.Read())
                {
                    revenueTotals.Add(Convert.ToDecimal(reader2["Revenue"]));
                }
                reader2.Close();
            }

            // Chart 1: Sales Count
            SalesChart.Series = new ISeries[]
            {
                new ColumnSeries<int>
                {
                    Values = salesCounts,
                    Name = "Sales",
                    Fill = new SolidColorPaint(new SKColor(70, 130, 180))
                }
            };
            SalesChart.XAxes = new[] { new Axis { Labels = labels } };

            // Chart 2: Revenue
            RevenueChart.Series = new ISeries[]
            {
                new ColumnSeries<decimal>
                {
                    Values = revenueTotals,
                    Name = "Revenue",
                    Fill = new SolidColorPaint(new SKColor(233, 116, 81))
                }
            };
            RevenueChart.XAxes = new[] { new Axis { Labels = labels } };
        }
    }
}