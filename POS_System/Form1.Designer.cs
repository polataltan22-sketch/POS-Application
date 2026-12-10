namespace POS_System
{
    partial class POS
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(POS));
            food = new Button();
            beverage = new Button();
            soup = new Button();
            dessert = new Button();
            panel = new FlowLayoutPanel();
            datag = new DataGridView();
            quantityDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            orderedProductDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            totalDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            saleBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)datag).BeginInit();
            ((System.ComponentModel.ISupportInitialize)saleBindingSource).BeginInit();
            SuspendLayout();
            // 
            // food
            // 
            food.BackColor = SystemColors.Highlight;
            food.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            food.Location = new Point(10, 10);
            food.Name = "food";
            food.Size = new Size(300, 200);
            food.TabIndex = 0;
            food.Text = "Food";
            food.UseVisualStyleBackColor = false;
            food.Click += food_Click;
            // 
            // beverage
            // 
            beverage.BackColor = SystemColors.Highlight;
            beverage.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            beverage.Location = new Point(310, 10);
            beverage.Name = "beverage";
            beverage.Size = new Size(300, 200);
            beverage.TabIndex = 0;
            beverage.Text = "Beverages";
            beverage.UseVisualStyleBackColor = false;
            beverage.Click += beverage_Click;
            // 
            // soup
            // 
            soup.BackColor = SystemColors.Highlight;
            soup.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            soup.Location = new Point(10, 210);
            soup.Name = "soup";
            soup.Size = new Size(300, 200);
            soup.TabIndex = 0;
            soup.Text = "Soup";
            soup.UseVisualStyleBackColor = false;
            soup.Click += soup_Click;
            // 
            // dessert
            // 
            dessert.BackColor = SystemColors.Highlight;
            dessert.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            dessert.Location = new Point(310, 210);
            dessert.Name = "dessert";
            dessert.Size = new Size(300, 200);
            dessert.TabIndex = 0;
            dessert.Text = "Desserts";
            dessert.UseVisualStyleBackColor = false;
            dessert.Click += dessert_Click;
            // 
            // panel
            // 
            panel.AutoScroll = true;
            panel.BorderStyle = BorderStyle.Fixed3D;
            panel.FlowDirection = FlowDirection.RightToLeft;
            panel.Font = new Font("Bahnschrift Condensed", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            panel.ForeColor = Color.BlueViolet;
            panel.Location = new Point(10, 415);
            panel.Name = "panel";
            panel.Size = new Size(600, 285);
            panel.TabIndex = 1;
            panel.WrapContents = false;
            panel.Paint += panel_Paint;
            // 
            // datag
            // 
            datag.AllowUserToAddRows = false;
            datag.AllowUserToDeleteRows = false;
            datag.AutoGenerateColumns = false;
            datag.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            datag.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Bahnschrift Condensed", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            datag.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            datag.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datag.Columns.AddRange(new DataGridViewColumn[] { quantityDataGridViewTextBoxColumn, orderedProductDataGridViewTextBoxColumn, totalDataGridViewTextBoxColumn });
            datag.DataSource = saleBindingSource;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Bahnschrift Condensed", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            datag.DefaultCellStyle = dataGridViewCellStyle2;
            datag.Location = new Point(616, 10);
            datag.Name = "datag";
            datag.ReadOnly = true;
            datag.RowHeadersVisible = false;
            datag.RowHeadersWidth = 62;
            datag.Size = new Size(716, 478);
            datag.TabIndex = 2;
            datag.CellContentClick += datag_CellContentClick;
            // 
            // quantityDataGridViewTextBoxColumn
            // 
            quantityDataGridViewTextBoxColumn.DataPropertyName = "Quantity";
            quantityDataGridViewTextBoxColumn.HeaderText = "Quantity";
            quantityDataGridViewTextBoxColumn.MinimumWidth = 8;
            quantityDataGridViewTextBoxColumn.Name = "quantityDataGridViewTextBoxColumn";
            quantityDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // orderedProductDataGridViewTextBoxColumn
            // 
            orderedProductDataGridViewTextBoxColumn.DataPropertyName = "OrderedProduct";
            orderedProductDataGridViewTextBoxColumn.HeaderText = "OrderedProduct";
            orderedProductDataGridViewTextBoxColumn.MinimumWidth = 8;
            orderedProductDataGridViewTextBoxColumn.Name = "orderedProductDataGridViewTextBoxColumn";
            orderedProductDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // totalDataGridViewTextBoxColumn
            // 
            totalDataGridViewTextBoxColumn.DataPropertyName = "Total";
            totalDataGridViewTextBoxColumn.HeaderText = "Total";
            totalDataGridViewTextBoxColumn.MinimumWidth = 8;
            totalDataGridViewTextBoxColumn.Name = "totalDataGridViewTextBoxColumn";
            totalDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // saleBindingSource
            // 
            saleBindingSource.DataSource = typeof(Sale);
            // 
            // POS
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1344, 712);
            Controls.Add(datag);
            Controls.Add(panel);
            Controls.Add(dessert);
            Controls.Add(beverage);
            Controls.Add(soup);
            Controls.Add(food);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "POS";
            Text = "POS";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)datag).EndInit();
            ((System.ComponentModel.ISupportInitialize)saleBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button food;
        private Button beverage;
        private Button soup;
        private Button dessert;
        private FlowLayoutPanel panel;
        private DataGridView datag;
        private DataGridViewTextBoxColumn quantityDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn orderedProductDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn totalDataGridViewTextBoxColumn;
        private BindingSource saleBindingSource;
    }
}
