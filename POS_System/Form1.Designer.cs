namespace POS_System
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            ımageList1 = new ImageList(components);
            food = new Button();
            drink = new Button();
            v_f = new Button();
            clothing = new Button();
            electronics = new Button();
            crockery = new Button();
            SuspendLayout();
            // 
            // ımageList1
            // 
            ımageList1.ColorDepth = ColorDepth.Depth32Bit;
            ımageList1.ImageSize = new Size(16, 16);
            ımageList1.TransparentColor = Color.Transparent;
            // 
            // food
            // 
            food.BackColor = SystemColors.Highlight;
            food.Font = new Font("Segoe UI", 12F);
            food.Location = new Point(10, 10);
            food.Name = "food";
            food.Size = new Size(300, 200);
            food.TabIndex = 0;
            food.Text = "Food";
            food.UseVisualStyleBackColor = false;
            food.Click += food_Click;
            // 
            // drink
            // 
            drink.BackColor = SystemColors.Highlight;
            drink.Font = new Font("Segoe UI", 12F);
            drink.Location = new Point(310, 10);
            drink.Name = "drink";
            drink.Size = new Size(300, 200);
            drink.TabIndex = 0;
            drink.Text = "Drink";
            drink.UseVisualStyleBackColor = false;
            drink.Click += drink_Click;
            // 
            // v_f
            // 
            v_f.BackColor = SystemColors.Highlight;
            v_f.Font = new Font("Segoe UI", 12F);
            v_f.Location = new Point(10, 210);
            v_f.Name = "v_f";
            v_f.Size = new Size(300, 200);
            v_f.TabIndex = 0;
            v_f.Text = "Vegetables and Fruits";
            v_f.UseVisualStyleBackColor = false;
            v_f.Click += v_f_Click;
            // 
            // clothing
            // 
            clothing.BackColor = SystemColors.Highlight;
            clothing.Font = new Font("Segoe UI", 12F);
            clothing.Location = new Point(310, 210);
            clothing.Name = "clothing";
            clothing.Size = new Size(300, 200);
            clothing.TabIndex = 0;
            clothing.Text = "Clothing";
            clothing.UseVisualStyleBackColor = false;
            clothing.Click += clothing_Click;
            // 
            // electronics
            // 
            electronics.BackColor = SystemColors.Highlight;
            electronics.Font = new Font("Segoe UI", 12F);
            electronics.Location = new Point(10, 410);
            electronics.Name = "electronics";
            electronics.Size = new Size(300, 200);
            electronics.TabIndex = 0;
            electronics.Text = "Electronics";
            electronics.UseVisualStyleBackColor = false;
            electronics.Click += electronics_Click;
            // 
            // crockery
            // 
            crockery.BackColor = SystemColors.Highlight;
            crockery.Font = new Font("Segoe UI", 12F);
            crockery.Location = new Point(310, 410);
            crockery.Name = "crockery";
            crockery.Size = new Size(300, 200);
            crockery.TabIndex = 0;
            crockery.Text = "Crockery";
            crockery.UseVisualStyleBackColor = false;
            crockery.Click += crockery_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1898, 1024);
            Controls.Add(crockery);
            Controls.Add(clothing);
            Controls.Add(electronics);
            Controls.Add(drink);
            Controls.Add(v_f);
            Controls.Add(food);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "POS";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ImageList ımageList1;
        private Button food;
        private Button drink;
        private Button v_f;
        private Button clothing;
        private Button electronics;
        private Button crockery;
    }
}
