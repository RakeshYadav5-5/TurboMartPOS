namespace TurboMartPOS.User_Control
{
    partial class Sales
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panel1 = new Panel();
            dgvProducts = new Guna.UI2.WinForms.Guna2DataGridView();
            ProductName = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            btnAddToCart = new Guna.UI2.WinForms.Guna2Button();
            lblQuantity = new Label();
            nudQuantity = new Guna.UI2.WinForms.Guna2NumericUpDown();
            lblSubtotal = new Label();
            lblTax = new Label();
            lblGrandTotal = new Label();
            lblReceivedAmount = new Label();
            lblChange = new Label();
            guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            txtReceivedAmount = new Guna.UI2.WinForms.Guna2TextBox();
            dgvCart = new Guna.UI2.WinForms.Guna2DataGridView();
            Product = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            ProductPrice = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            btnRemoveItem = new Guna.UI2.WinForms.Guna2Button();
            SalesElipse = new Guna.UI2.WinForms.Guna2Elipse(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvProducts);
            panel1.Controls.Add(txtSearch);
            panel1.Location = new Point(26, 32);
            panel1.Name = "panel1";
            panel1.Size = new Size(1388, 502);
            panel1.TabIndex = 0;
            // 
            // dgvProducts
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            dgvProducts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvProducts.ColumnHeadersHeight = 45;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { ProductName, Price });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvProducts.DefaultCellStyle = dataGridViewCellStyle3;
            dgvProducts.GridColor = Color.FromArgb(231, 229, 255);
            dgvProducts.Location = new Point(24, 113);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowHeadersWidth = 82;
            dgvProducts.Size = new Size(1340, 360);
            dgvProducts.TabIndex = 1;
            dgvProducts.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvProducts.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvProducts.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvProducts.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvProducts.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvProducts.ThemeStyle.BackColor = Color.White;
            dgvProducts.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            dgvProducts.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dgvProducts.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProducts.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvProducts.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvProducts.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvProducts.ThemeStyle.HeaderStyle.Height = 45;
            dgvProducts.ThemeStyle.ReadOnly = false;
            dgvProducts.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvProducts.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvProducts.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvProducts.ThemeStyle.RowsStyle.Height = 41;
            dgvProducts.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvProducts.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dgvProducts.CellContentClick += dgvProducts_CellContentClick;
            // 
            // ProductName
            // 
            ProductName.HeaderText = "ProductName";
            ProductName.MinimumWidth = 10;
            ProductName.Name = "ProductName";
            // 
            // Price
            // 
            Price.HeaderText = "Price";
            Price.MinimumWidth = 10;
            Price.Name = "Price";
            // 
            // txtSearch
            // 
            txtSearch.CustomizableEdges = customizableEdges1;
            txtSearch.DefaultText = "";
            txtSearch.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSearch.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSearch.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSearch.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.Location = new Point(24, 19);
            txtSearch.Margin = new Padding(8);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Products";
            txtSearch.SelectedText = "";
            txtSearch.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtSearch.Size = new Size(1340, 60);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnAddToCart
            // 
            btnAddToCart.BorderRadius = 15;
            btnAddToCart.CustomizableEdges = customizableEdges3;
            btnAddToCart.DisabledState.BorderColor = Color.DarkGray;
            btnAddToCart.DisabledState.CustomBorderColor = Color.DarkGray;
            btnAddToCart.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnAddToCart.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnAddToCart.FillColor = Color.LightSeaGreen;
            btnAddToCart.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddToCart.ForeColor = Color.White;
            btnAddToCart.Location = new Point(659, 563);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnAddToCart.Size = new Size(263, 72);
            btnAddToCart.TabIndex = 3;
            btnAddToCart.Text = "AddToCart";
            btnAddToCart.Click += btnAddItem_Click;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuantity.Location = new Point(41, 581);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(131, 40);
            lblQuantity.TabIndex = 4;
            lblQuantity.Text = "Quantity";
            lblQuantity.Click += txtCash_TextChanged;
            // 
            // nudQuantity
            // 
            nudQuantity.BackColor = Color.Transparent;
            nudQuantity.BorderRadius = 15;
            nudQuantity.CustomizableEdges = customizableEdges5;
            nudQuantity.Font = new Font("Segoe UI", 9F);
            nudQuantity.Location = new Point(190, 563);
            nudQuantity.Margin = new Padding(6, 6, 6, 6);
            nudQuantity.Name = "nudQuantity";
            nudQuantity.ShadowDecoration.CustomizableEdges = customizableEdges6;
            nudQuantity.Size = new Size(372, 72);
            nudQuantity.TabIndex = 6;
            nudQuantity.UpDownButtonFillColor = Color.White;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtotal.Location = new Point(41, 915);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(127, 40);
            lblSubtotal.TabIndex = 4;
            lblSubtotal.Text = "Subtotal";
            lblSubtotal.Click += lblSubtotal_Click;
            // 
            // lblTax
            // 
            lblTax.AutoSize = true;
            lblTax.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTax.Location = new Point(41, 991);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(60, 40);
            lblTax.TabIndex = 4;
            lblTax.Text = "Tax";
            lblTax.Click += lblTax_Click;
            // 
            // lblGrandTotal
            // 
            lblGrandTotal.AutoSize = true;
            lblGrandTotal.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGrandTotal.Location = new Point(41, 1061);
            lblGrandTotal.Name = "lblGrandTotal";
            lblGrandTotal.Size = new Size(160, 40);
            lblGrandTotal.TabIndex = 4;
            lblGrandTotal.Text = "GrandTotal";
            // 
            // lblReceivedAmount
            // 
            lblReceivedAmount.AutoSize = true;
            lblReceivedAmount.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReceivedAmount.Location = new Point(636, 915);
            lblReceivedAmount.Name = "lblReceivedAmount";
            lblReceivedAmount.Size = new Size(239, 40);
            lblReceivedAmount.TabIndex = 4;
            lblReceivedAmount.Text = "ReceivedAmount";
            lblReceivedAmount.TextChanged += txtCash_TextChanged;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChange.Location = new Point(636, 1013);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(286, 40);
            lblChange.TabIndex = 4;
            lblChange.Text = "Cash To Be Returned";
            // 
            // guna2Button1
            // 
            guna2Button1.BorderRadius = 15;
            guna2Button1.CustomizableEdges = customizableEdges7;
            guna2Button1.DisabledState.BorderColor = Color.DarkGray;
            guna2Button1.DisabledState.CustomBorderColor = Color.DarkGray;
            guna2Button1.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            guna2Button1.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            guna2Button1.FillColor = Color.LightSeaGreen;
            guna2Button1.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2Button1.ForeColor = Color.White;
            guna2Button1.Location = new Point(1151, 1029);
            guna2Button1.Name = "guna2Button1";
            guna2Button1.ShadowDecoration.CustomizableEdges = customizableEdges8;
            guna2Button1.Size = new Size(263, 72);
            guna2Button1.TabIndex = 3;
            guna2Button1.Text = "Complete Sale";
            guna2Button1.Click += btnCompleteTransaction_Click;
            // 
            // txtReceivedAmount
            // 
            txtReceivedAmount.CustomizableEdges = customizableEdges9;
            txtReceivedAmount.DefaultText = "";
            txtReceivedAmount.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtReceivedAmount.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtReceivedAmount.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtReceivedAmount.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtReceivedAmount.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtReceivedAmount.Font = new Font("Segoe UI", 9F);
            txtReceivedAmount.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtReceivedAmount.Location = new Point(952, 906);
            txtReceivedAmount.Margin = new Padding(6, 6, 6, 6);
            txtReceivedAmount.Name = "txtReceivedAmount";
            txtReceivedAmount.PlaceholderText = "";
            txtReceivedAmount.SelectedText = "";
            txtReceivedAmount.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtReceivedAmount.Size = new Size(384, 71);
            txtReceivedAmount.TabIndex = 7;
            // 
            // dgvCart
            // 
            dataGridViewCellStyle4.BackColor = Color.White;
            dgvCart.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvCart.ColumnHeadersHeight = 45;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { Product, Quantity, ProductPrice, Total });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvCart.DefaultCellStyle = dataGridViewCellStyle6;
            dgvCart.GridColor = Color.FromArgb(231, 229, 255);
            dgvCart.Location = new Point(41, 649);
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowHeadersWidth = 82;
            dgvCart.Size = new Size(1373, 236);
            dgvCart.TabIndex = 1;
            dgvCart.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvCart.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvCart.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvCart.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvCart.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvCart.ThemeStyle.BackColor = Color.White;
            dgvCart.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            dgvCart.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dgvCart.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCart.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvCart.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvCart.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvCart.ThemeStyle.HeaderStyle.Height = 45;
            dgvCart.ThemeStyle.ReadOnly = false;
            dgvCart.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvCart.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCart.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvCart.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvCart.ThemeStyle.RowsStyle.Height = 41;
            dgvCart.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvCart.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // Product
            // 
            Product.HeaderText = "Product";
            Product.MinimumWidth = 10;
            Product.Name = "Product";
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Quantity";
            Quantity.MinimumWidth = 10;
            Quantity.Name = "Quantity";
            // 
            // ProductPrice
            // 
            ProductPrice.HeaderText = "Price";
            ProductPrice.MinimumWidth = 10;
            ProductPrice.Name = "ProductPrice";
            // 
            // Total
            // 
            Total.HeaderText = "Total";
            Total.MinimumWidth = 10;
            Total.Name = "Total";
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.BorderRadius = 15;
            btnRemoveItem.CustomizableEdges = customizableEdges11;
            btnRemoveItem.DisabledState.BorderColor = Color.DarkGray;
            btnRemoveItem.DisabledState.CustomBorderColor = Color.DarkGray;
            btnRemoveItem.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnRemoveItem.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnRemoveItem.FillColor = Color.LightSeaGreen;
            btnRemoveItem.Font = new Font("Segoe UI Semibold", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemoveItem.ForeColor = Color.White;
            btnRemoveItem.Location = new Point(976, 563);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnRemoveItem.Size = new Size(263, 72);
            btnRemoveItem.TabIndex = 3;
            btnRemoveItem.Text = "Remove Item";
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // SalesElipse
            // 
            SalesElipse.BorderRadius = 0;
            SalesElipse.TargetControl = this;
            // 
            // Sales
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvCart);
            Controls.Add(txtReceivedAmount);
            Controls.Add(nudQuantity);
            Controls.Add(lblGrandTotal);
            Controls.Add(lblTax);
            Controls.Add(lblChange);
            Controls.Add(lblReceivedAmount);
            Controls.Add(lblSubtotal);
            Controls.Add(lblQuantity);
            Controls.Add(guna2Button1);
            Controls.Add(btnRemoveItem);
            Controls.Add(btnAddToCart);
            Controls.Add(panel1);
            Name = "Sales";
            Size = new Size(1428, 1125);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2Button btnAddToCart;
        private Label lblQuantity;
        private Guna.UI2.WinForms.Guna2NumericUpDown nudQuantity;
        private Label lblSubtotal;
        private Label lblTax;
        private Label lblGrandTotal;
        private Label lblReceivedAmount;
        private Label lblChange;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2TextBox txtReceivedAmount;
        private Guna.UI2.WinForms.Guna2DataGridView dgvProducts;
        private Guna.UI2.WinForms.Guna2DataGridView dgvCart;
        private Guna.UI2.WinForms.Guna2Button btnRemoveItem;
        private Guna.UI2.WinForms.Guna2Elipse SalesElipse;
        private DataGridViewTextBoxColumn Product;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn ProductPrice;
        private DataGridViewTextBoxColumn Total;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn Price;
    }
}
