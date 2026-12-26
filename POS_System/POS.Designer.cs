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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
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
            add = new Button();
            remove = new Button();
            cash = new Button();
            name = new TextBox();
            lineTotal = new TextBox();
            label = new Label();
            card = new Button();
            cashIn = new TextBox();
            label1 = new Label();
            toolTip1 = new ToolTip(components);
            toolTip2 = new ToolTip(components);
            save = new Button();
            edit = new Button();
            allorders = new Button();
            ((System.ComponentModel.ISupportInitialize)datag).BeginInit();
            ((System.ComponentModel.ISupportInitialize)saleBindingSource).BeginInit();
            SuspendLayout();
            // 
            // food
            // 
            food.BackColor = SystemColors.Highlight;
            food.BackgroundImageLayout = ImageLayout.None;
            food.Cursor = Cursors.Hand;
            food.FlatAppearance.BorderSize = 0;
            food.FlatStyle = FlatStyle.Flat;
            food.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            food.Location = new Point(12, 20);
            food.Name = "food";
            food.Size = new Size(380, 230);
            food.TabIndex = 0;
            food.Text = "Food";
            food.UseVisualStyleBackColor = false;
            food.Click += food_Click;
            // 
            // beverage
            // 
            beverage.BackColor = SystemColors.Highlight;
            beverage.Cursor = Cursors.Hand;
            beverage.FlatAppearance.BorderSize = 0;
            beverage.FlatStyle = FlatStyle.Flat;
            beverage.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            beverage.Location = new Point(419, 20);
            beverage.Name = "beverage";
            beverage.Size = new Size(380, 230);
            beverage.TabIndex = 0;
            beverage.Text = "Beverages";
            beverage.UseVisualStyleBackColor = false;
            beverage.Click += beverage_Click;
            // 
            // soup
            // 
            soup.BackColor = SystemColors.Highlight;
            soup.Cursor = Cursors.Hand;
            soup.FlatAppearance.BorderSize = 0;
            soup.FlatStyle = FlatStyle.Flat;
            soup.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            soup.Location = new Point(12, 265);
            soup.Name = "soup";
            soup.Size = new Size(380, 230);
            soup.TabIndex = 0;
            soup.Text = "Soup";
            soup.UseVisualStyleBackColor = false;
            soup.Click += soup_Click;
            // 
            // dessert
            // 
            dessert.BackColor = SystemColors.Highlight;
            dessert.Cursor = Cursors.Hand;
            dessert.FlatAppearance.BorderSize = 0;
            dessert.FlatStyle = FlatStyle.Flat;
            dessert.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            dessert.Location = new Point(419, 265);
            dessert.Name = "dessert";
            dessert.Size = new Size(380, 230);
            dessert.TabIndex = 0;
            dessert.Text = "Desserts";
            dessert.UseVisualStyleBackColor = false;
            dessert.Click += dessert_Click;
            // 
            // panel
            // 
            panel.AutoScroll = true;
            panel.BackColor = Color.MintCream;
            panel.BorderStyle = BorderStyle.Fixed3D;
            panel.FlowDirection = FlowDirection.RightToLeft;
            panel.Font = new Font("Bahnschrift Condensed", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            panel.ForeColor = Color.Blue;
            panel.Location = new Point(12, 514);
            panel.Name = "panel";
            panel.Size = new Size(786, 285);
            panel.TabIndex = 1;
            panel.WrapContents = false;
            // 
            // datag
            // 
            datag.AllowUserToAddRows = false;
            datag.AllowUserToDeleteRows = false;
            datag.AllowUserToResizeColumns = false;
            datag.AllowUserToResizeRows = false;
            datag.AutoGenerateColumns = false;
            datag.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            datag.BackgroundColor = Color.MintCream;
            datag.BorderStyle = BorderStyle.Fixed3D;
            datag.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Bahnschrift Condensed", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            datag.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            datag.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datag.Columns.AddRange(new DataGridViewColumn[] { quantityDataGridViewTextBoxColumn, orderedProductDataGridViewTextBoxColumn, totalDataGridViewTextBoxColumn });
            datag.DataSource = saleBindingSource;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Bahnschrift Condensed", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            datag.DefaultCellStyle = dataGridViewCellStyle4;
            datag.Location = new Point(820, 20);
            datag.Name = "datag";
            datag.ReadOnly = true;
            datag.RowHeadersVisible = false;
            datag.RowHeadersWidth = 62;
            datag.Size = new Size(750, 272);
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
            orderedProductDataGridViewTextBoxColumn.HeaderText = "Ordered Product";
            orderedProductDataGridViewTextBoxColumn.MinimumWidth = 8;
            orderedProductDataGridViewTextBoxColumn.Name = "orderedProductDataGridViewTextBoxColumn";
            orderedProductDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // totalDataGridViewTextBoxColumn
            // 
            totalDataGridViewTextBoxColumn.DataPropertyName = "Total";
            totalDataGridViewTextBoxColumn.HeaderText = "Total Price ($)";
            totalDataGridViewTextBoxColumn.MinimumWidth = 8;
            totalDataGridViewTextBoxColumn.Name = "totalDataGridViewTextBoxColumn";
            totalDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // saleBindingSource
            // 
            saleBindingSource.DataSource = typeof(Sale);
            // 
            // add
            // 
            add.BackColor = Color.Maroon;
            add.Cursor = Cursors.Hand;
            add.FlatAppearance.BorderSize = 0;
            add.FlatStyle = FlatStyle.Flat;
            add.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            add.Location = new Point(820, 514);
            add.Name = "add";
            add.Size = new Size(365, 130);
            add.TabIndex = 3;
            add.Text = "+";
            add.UseVisualStyleBackColor = false;
            add.Click += add_Click;
            add.MouseEnter += add_enter;
            add.MouseLeave += add_leave;
            // 
            // remove
            // 
            remove.BackColor = Color.Maroon;
            remove.Cursor = Cursors.Hand;
            remove.FlatAppearance.BorderSize = 0;
            remove.FlatStyle = FlatStyle.Flat;
            remove.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            remove.Location = new Point(1205, 514);
            remove.Name = "remove";
            remove.Size = new Size(365, 130);
            remove.TabIndex = 3;
            remove.Text = "-";
            remove.UseVisualStyleBackColor = false;
            remove.Click += remove_Click;
            remove.MouseEnter += re_enter;
            remove.MouseLeave += re_leave;
            // 
            // cash
            // 
            cash.BackColor = Color.Maroon;
            cash.Cursor = Cursors.Hand;
            cash.FlatAppearance.BorderSize = 0;
            cash.FlatStyle = FlatStyle.Flat;
            cash.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cash.Location = new Point(820, 652);
            cash.Name = "cash";
            cash.Size = new Size(365, 147);
            cash.TabIndex = 4;
            cash.Text = "Cash";
            cash.UseVisualStyleBackColor = false;
            cash.Click += cash_Click;
            cash.MouseEnter += cash_enter;
            cash.MouseLeave += cash_leave;
            // 
            // name
            // 
            name.BackColor = Color.MintCream;
            name.BorderStyle = BorderStyle.FixedSingle;
            name.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            name.Location = new Point(820, 449);
            name.Name = "name";
            name.PlaceholderText = "Enter customer name...";
            name.Size = new Size(365, 46);
            name.TabIndex = 5;
            toolTip2.SetToolTip(name, "This line can be left empty.");
            // 
            // lineTotal
            // 
            lineTotal.BackColor = SystemColors.Info;
            lineTotal.BorderStyle = BorderStyle.FixedSingle;
            lineTotal.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lineTotal.Location = new Point(1016, 309);
            lineTotal.Name = "lineTotal";
            lineTotal.ReadOnly = true;
            lineTotal.Size = new Size(169, 46);
            lineTotal.TabIndex = 6;
            lineTotal.Text = "0,00 $";
            lineTotal.TextAlign = HorizontalAlignment.Center;
            // 
            // label
            // 
            label.AutoSize = true;
            label.BackColor = SystemColors.Info;
            label.Font = new Font("Bahnschrift Condensed", 19F);
            label.Location = new Point(820, 309);
            label.Name = "label";
            label.Size = new Size(146, 46);
            label.TabIndex = 7;
            label.Text = "Line Total:";
            // 
            // card
            // 
            card.BackColor = Color.Maroon;
            card.Cursor = Cursors.Hand;
            card.FlatAppearance.BorderSize = 0;
            card.FlatStyle = FlatStyle.Flat;
            card.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            card.Location = new Point(1205, 652);
            card.Name = "card";
            card.Size = new Size(365, 147);
            card.TabIndex = 4;
            card.Text = "Card";
            card.UseVisualStyleBackColor = false;
            card.Click += card_Click;
            card.MouseEnter += card_enter;
            card.MouseLeave += card_leave;
            // 
            // cashIn
            // 
            cashIn.BackColor = SystemColors.Info;
            cashIn.BorderStyle = BorderStyle.FixedSingle;
            cashIn.Font = new Font("Bahnschrift Condensed", 16F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cashIn.Location = new Point(1016, 383);
            cashIn.Name = "cashIn";
            cashIn.Size = new Size(169, 46);
            cashIn.TabIndex = 6;
            cashIn.TextAlign = HorizontalAlignment.Center;
            toolTip1.SetToolTip(cashIn, "Enter the cash given by the customer here.");
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Info;
            label1.Font = new Font("Bahnschrift Condensed", 19F);
            label1.Location = new Point(820, 383);
            label1.Name = "label1";
            label1.Size = new Size(166, 46);
            label1.TabIndex = 7;
            label1.Text = "Cash Given:";
            // 
            // toolTip1
            // 
            toolTip1.IsBalloon = true;
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            toolTip1.ToolTipTitle = "Tip";
            // 
            // toolTip2
            // 
            toolTip2.IsBalloon = true;
            toolTip2.ToolTipIcon = ToolTipIcon.Info;
            toolTip2.ToolTipTitle = "Tip";
            // 
            // save
            // 
            save.BackColor = Color.Yellow;
            save.FlatAppearance.BorderSize = 0;
            save.FlatStyle = FlatStyle.Flat;
            save.Font = new Font("Bahnschrift Condensed", 15F);
            save.Location = new Point(1205, 449);
            save.Name = "save";
            save.Size = new Size(177, 46);
            save.TabIndex = 8;
            save.Text = "Save";
            save.UseVisualStyleBackColor = false;
            save.Click += save_Click;
            // 
            // edit
            // 
            edit.BackColor = Color.Yellow;
            edit.FlatAppearance.BorderSize = 0;
            edit.FlatStyle = FlatStyle.Flat;
            edit.Font = new Font("Bahnschrift Condensed", 15F);
            edit.Location = new Point(1389, 449);
            edit.Name = "edit";
            edit.Size = new Size(177, 46);
            edit.TabIndex = 8;
            edit.Text = "Edit";
            edit.UseVisualStyleBackColor = false;
            edit.Click += edit_Click;
            // 
            // allorders
            // 
            allorders.BackColor = Color.Maroon;
            allorders.Cursor = Cursors.Hand;
            allorders.FlatAppearance.BorderSize = 0;
            allorders.FlatStyle = FlatStyle.Flat;
            allorders.Font = new Font("Bahnschrift Condensed", 15F);
            allorders.Location = new Point(1205, 309);
            allorders.Name = "allorders";
            allorders.Size = new Size(361, 120);
            allorders.TabIndex = 9;
            allorders.Text = "All Time Orders";
            allorders.UseVisualStyleBackColor = false;
            allorders.Click += button1_Click;
            allorders.MouseEnter += btn_enter;
            allorders.MouseLeave += btn_leave;
            // 
            // POS
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1578, 844);
            Controls.Add(allorders);
            Controls.Add(edit);
            Controls.Add(save);
            Controls.Add(label1);
            Controls.Add(label);
            Controls.Add(cashIn);
            Controls.Add(lineTotal);
            Controls.Add(name);
            Controls.Add(card);
            Controls.Add(cash);
            Controls.Add(remove);
            Controls.Add(add);
            Controls.Add(datag);
            Controls.Add(panel);
            Controls.Add(dessert);
            Controls.Add(beverage);
            Controls.Add(soup);
            Controls.Add(food);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(1600, 900);
            MinimumSize = new Size(1600, 900);
            Name = "POS";
            Text = "POS";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)datag).EndInit();
            ((System.ComponentModel.ISupportInitialize)saleBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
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
        private Button add;
        private Button remove;
        private Button cash;
        private TextBox name;
        private TextBox lineTotal;
        private Label label;
        private Button card;
        private TextBox cashIn;
        private Label label1;
        private ToolTip toolTip1;
        private ToolTip toolTip2;
        private Button save;
        private Button edit;
        private Button allorders;
    }
}