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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(POS));
            food = new Button();
            beverage = new Button();
            soup = new Button();
            dessert = new Button();
            panel = new FlowLayoutPanel();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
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
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(616, 10);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(716, 690);
            dataGridView1.TabIndex = 2;
            // 
            // POS
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1344, 712);
            Controls.Add(dataGridView1);
            Controls.Add(panel);
            Controls.Add(dessert);
            Controls.Add(beverage);
            Controls.Add(soup);
            Controls.Add(food);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "POS";
            Text = "POS";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button food;
        private Button beverage;
        private Button soup;
        private Button dessert;
        private FlowLayoutPanel panel;
        private DataGridView dataGridView1;
    }
}
