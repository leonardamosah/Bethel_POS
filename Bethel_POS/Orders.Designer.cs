namespace Bethel_POS
{
    partial class Orders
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Orders));
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbToiletries = new System.Windows.Forms.ComboBox();
            this.OrderDate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txtOrderID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCustomerID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAddNewCus = new System.Windows.Forms.Button();
            this.chkOrderCheck = new System.Windows.Forms.CheckBox();
            this.btnDeleteOrder = new System.Windows.Forms.Button();
            this.btnShowAllOrders = new System.Windows.Forms.Button();
            this.btnInsertOrder = new System.Windows.Forms.Button();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.label14 = new System.Windows.Forms.Label();
            this.pbDash = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDash)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkSlateGray;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Bodoni MT Condensed", 25.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1774, 145);
            this.label1.TabIndex = 3;
            this.label1.Text = "Manage Orders";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.AutoSize = true;
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.Controls.Add(this.cmbToiletries);
            this.panel1.Controls.Add(this.OrderDate);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtOrderID);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.textBox2);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtCustomerID);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnAddNewCus);
            this.panel1.Controls.Add(this.chkOrderCheck);
            this.panel1.Controls.Add(this.btnDeleteOrder);
            this.panel1.Controls.Add(this.btnShowAllOrders);
            this.panel1.Controls.Add(this.btnInsertOrder);
            this.panel1.Controls.Add(this.dgvOrders);
            this.panel1.Controls.Add(this.dgvProducts);
            this.panel1.Controls.Add(this.dgvCustomers);
            this.panel1.Controls.Add(this.label14);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 145);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1774, 764);
            this.panel1.TabIndex = 4;
            // 
            // cmbToiletries
            // 
            this.cmbToiletries.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.cmbToiletries.AutoCompleteCustomSource.AddRange(new string[] {
            "Toiletries"});
            this.cmbToiletries.BackColor = System.Drawing.Color.LightSteelBlue;
            this.cmbToiletries.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbToiletries.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbToiletries.Font = new System.Drawing.Font("Bodoni MT", 7.875F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbToiletries.FormattingEnabled = true;
            this.cmbToiletries.Items.AddRange(new object[] {
            "Toiletries"});
            this.cmbToiletries.Location = new System.Drawing.Point(63, 335);
            this.cmbToiletries.Name = "cmbToiletries";
            this.cmbToiletries.Size = new System.Drawing.Size(294, 33);
            this.cmbToiletries.TabIndex = 40;
            // 
            // OrderDate
            // 
            this.OrderDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.OrderDate.Font = new System.Drawing.Font("Bodoni MT", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OrderDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.OrderDate.Location = new System.Drawing.Point(1385, 202);
            this.OrderDate.Name = "OrderDate";
            this.OrderDate.Size = new System.Drawing.Size(308, 36);
            this.OrderDate.TabIndex = 39;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Bodoni MT", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(1241, 206);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(121, 28);
            this.label4.TabIndex = 38;
            this.label4.Text = "Order Date";
            // 
            // txtOrderID
            // 
            this.txtOrderID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtOrderID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOrderID.Font = new System.Drawing.Font("Bodoni MT", 10.875F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOrderID.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.txtOrderID.Location = new System.Drawing.Point(1385, 119);
            this.txtOrderID.Name = "txtOrderID";
            this.txtOrderID.Size = new System.Drawing.Size(308, 42);
            this.txtOrderID.TabIndex = 37;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Bodoni MT", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(1241, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 28);
            this.label3.TabIndex = 38;
            this.label3.Text = "Order ID";
            // 
            // textBox2
            // 
            this.textBox2.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Font = new System.Drawing.Font("Bodoni MT", 10.875F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.textBox2.Location = new System.Drawing.Point(1401, 710);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(292, 42);
            this.textBox2.TabIndex = 37;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Bodoni MT", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(1241, 717);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(154, 28);
            this.label5.TabIndex = 38;
            this.label5.Text = "Total Amount";
            // 
            // txtCustomerID
            // 
            this.txtCustomerID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtCustomerID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustomerID.Font = new System.Drawing.Font("Bodoni MT", 10.875F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerID.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.txtCustomerID.Location = new System.Drawing.Point(1385, 29);
            this.txtCustomerID.Name = "txtCustomerID";
            this.txtCustomerID.Size = new System.Drawing.Size(308, 42);
            this.txtCustomerID.TabIndex = 37;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Bodoni MT", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(1241, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 28);
            this.label2.TabIndex = 38;
            this.label2.Text = "Customer ID";
            // 
            // btnAddNewCus
            // 
            this.btnAddNewCus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAddNewCus.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnAddNewCus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNewCus.FlatAppearance.BorderColor = System.Drawing.Color.DarkSlateGray;
            this.btnAddNewCus.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btnAddNewCus.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnAddNewCus.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddNewCus.Font = new System.Drawing.Font("Bodoni MT", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewCus.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.btnAddNewCus.Location = new System.Drawing.Point(952, 25);
            this.btnAddNewCus.Name = "btnAddNewCus";
            this.btnAddNewCus.Size = new System.Drawing.Size(243, 52);
            this.btnAddNewCus.TabIndex = 36;
            this.btnAddNewCus.Text = "Add New Customer";
            this.btnAddNewCus.UseVisualStyleBackColor = false;
            this.btnAddNewCus.Click += new System.EventHandler(this.btnAddNewCus_Click);
            // 
            // chkOrderCheck
            // 
            this.chkOrderCheck.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.chkOrderCheck.AutoSize = true;
            this.chkOrderCheck.Checked = true;
            this.chkOrderCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOrderCheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkOrderCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOrderCheck.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.chkOrderCheck.Location = new System.Drawing.Point(1665, 335);
            this.chkOrderCheck.Name = "chkOrderCheck";
            this.chkOrderCheck.Size = new System.Drawing.Size(28, 27);
            this.chkOrderCheck.TabIndex = 35;
            this.chkOrderCheck.UseVisualStyleBackColor = true;
            // 
            // btnDeleteOrder
            // 
            this.btnDeleteOrder.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnDeleteOrder.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnDeleteOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteOrder.FlatAppearance.BorderColor = System.Drawing.Color.DarkSlateGray;
            this.btnDeleteOrder.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btnDeleteOrder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnDeleteOrder.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDeleteOrder.Font = new System.Drawing.Font("Bodoni MT", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteOrder.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.btnDeleteOrder.Location = new System.Drawing.Point(1464, 310);
            this.btnDeleteOrder.Name = "btnDeleteOrder";
            this.btnDeleteOrder.Size = new System.Drawing.Size(163, 52);
            this.btnDeleteOrder.TabIndex = 34;
            this.btnDeleteOrder.Text = "Delete Order";
            this.btnDeleteOrder.UseVisualStyleBackColor = false;
            // 
            // btnShowAllOrders
            // 
            this.btnShowAllOrders.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnShowAllOrders.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnShowAllOrders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowAllOrders.FlatAppearance.BorderColor = System.Drawing.Color.DarkSlateGray;
            this.btnShowAllOrders.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btnShowAllOrders.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnShowAllOrders.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnShowAllOrders.Font = new System.Drawing.Font("Bodoni MT", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowAllOrders.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.btnShowAllOrders.Location = new System.Drawing.Point(1210, 310);
            this.btnShowAllOrders.Name = "btnShowAllOrders";
            this.btnShowAllOrders.Size = new System.Drawing.Size(163, 52);
            this.btnShowAllOrders.TabIndex = 34;
            this.btnShowAllOrders.Text = "Show All Orders";
            this.btnShowAllOrders.UseVisualStyleBackColor = false;
            this.btnShowAllOrders.Click += new System.EventHandler(this.btnShowAllOrders_Click);
            // 
            // btnInsertOrder
            // 
            this.btnInsertOrder.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnInsertOrder.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnInsertOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInsertOrder.FlatAppearance.BorderColor = System.Drawing.Color.DarkSlateGray;
            this.btnInsertOrder.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btnInsertOrder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnInsertOrder.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnInsertOrder.Font = new System.Drawing.Font("Bodoni MT", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInsertOrder.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.btnInsertOrder.Location = new System.Drawing.Point(952, 310);
            this.btnInsertOrder.Name = "btnInsertOrder";
            this.btnInsertOrder.Size = new System.Drawing.Size(163, 52);
            this.btnInsertOrder.TabIndex = 34;
            this.btnInsertOrder.Text = "Insert Order";
            this.btnInsertOrder.UseVisualStyleBackColor = false;
            // 
            // dgvOrders
            // 
            this.dgvOrders.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.dgvOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrders.Enabled = false;
            this.dgvOrders.GridColor = System.Drawing.Color.LightSteelBlue;
            this.dgvOrders.Location = new System.Drawing.Point(952, 383);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.RowHeadersWidth = 82;
            this.dgvOrders.RowTemplate.Height = 33;
            this.dgvOrders.Size = new System.Drawing.Size(741, 313);
            this.dgvOrders.TabIndex = 33;
            // 
            // dgvProducts
            // 
            this.dgvProducts.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Enabled = false;
            this.dgvProducts.GridColor = System.Drawing.Color.LightSteelBlue;
            this.dgvProducts.Location = new System.Drawing.Point(63, 383);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.RowHeadersWidth = 82;
            this.dgvProducts.RowTemplate.Height = 33;
            this.dgvProducts.Size = new System.Drawing.Size(741, 313);
            this.dgvProducts.TabIndex = 33;
            // 
            // dgvCustomers
            // 
            this.dgvCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCustomers.BackgroundColor = System.Drawing.Color.White;
            this.dgvCustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomers.Enabled = false;
            this.dgvCustomers.GridColor = System.Drawing.Color.LightSteelBlue;
            this.dgvCustomers.Location = new System.Drawing.Point(63, 25);
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.RowHeadersWidth = 82;
            this.dgvCustomers.RowTemplate.Height = 33;
            this.dgvCustomers.Size = new System.Drawing.Size(741, 284);
            this.dgvCustomers.TabIndex = 33;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label14.Font = new System.Drawing.Font("Bodoni MT", 7.125F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label14.Location = new System.Drawing.Point(0, 742);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(449, 22);
            this.label14.TabIndex = 32;
            this.label14.Text = "Developed by Leonard Amosah @2025 All Rights Reserved";
            // 
            // pbDash
            // 
            this.pbDash.BackColor = System.Drawing.Color.DarkSlateGray;
            this.pbDash.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbDash.Image = global::Bethel_POS.Properties.Resources.icons8_back_64__1_4;
            this.pbDash.Location = new System.Drawing.Point(63, 53);
            this.pbDash.Name = "pbDash";
            this.pbDash.Size = new System.Drawing.Size(58, 58);
            this.pbDash.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbDash.TabIndex = 41;
            this.pbDash.TabStop = false;
            this.pbDash.Click += new System.EventHandler(this.pbDash_Click);
            // 
            // Orders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1774, 929);
            this.Controls.Add(this.pbDash);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1800, 1000);
            this.Name = "Orders";
            this.Padding = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Orders";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Orders_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Orders_FormClosed);
            this.Load += new System.EventHandler(this.Orders_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDash)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Button btnAddNewCus;
        private System.Windows.Forms.CheckBox chkOrderCheck;
        private System.Windows.Forms.Button btnDeleteOrder;
        private System.Windows.Forms.Button btnShowAllOrders;
        private System.Windows.Forms.Button btnInsertOrder;
        private System.Windows.Forms.TextBox txtCustomerID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbToiletries;
        private System.Windows.Forms.DateTimePicker OrderDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtOrderID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pbDash;
    }
}