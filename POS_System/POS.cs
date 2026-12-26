using Microsoft.Data.SqlClient;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;

namespace POS_System
{
    public partial class POS : Form
    {
        OrderRepo orders = new OrderRepo();
        List<Sale> sale = new List<Sale>();
        List<Product> products = new List<Product>();
        public POS()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

            datag.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            datag.MultiSelect = false;
            panel.FlowDirection = FlowDirection.LeftToRight;

            setProducts();
        }
        private void Data_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Product p = btn.Tag as Product;
            LineTotal l = new LineTotal();

            bool found = false;

            foreach (Sale s in sale)
            {
                if (s.OrderedProduct == p.Name)
                {
                    s.Quantity += 1;
                    s.Total = s.Quantity * p.Price;
                    if (s.Quantity == 6)
                    {
                        string MessageBody = "One customer can't order more than 5 identical items.";
                        string windowTitle = "Information";
                        MessageBox.Show(MessageBody, windowTitle);
                        s.Quantity = 5;
                        s.Total = s.Quantity * p.Price;
                    }
                    l.Linetotal += s.Total;
                    LineTotal($"{l.Linetotal} $");
                    found = true;
                    break;
                }
                l.Linetotal += s.Total;
            }
            if (!found)
            {
                Sale s = new Sale();
                s.OrderedProduct = p.Name;
                s.Quantity = 1;
                s.Total = p.Price;
                l.Linetotal += s.Total;
                LineTotal($"{l.Linetotal} $");
                sale.Add(s);
            }

            ShowSales();
        }
        private void food_Click(object sender, EventArgs e)
        {
            panel.Controls.Clear();
            panel.FlowDirection = FlowDirection.LeftToRight;
            foreach (Product p in products)
            {
                if (p.Category.Equals("Food"))
                {
                    Button food = new Button
                    {
                        Text = $"ID: {p.ID}\n{p.Name} - ${p.Price}",
                        Width = 220,
                        Height = 249,
                        BackColor = Color.Lavender,
                        Tag = p
                    };
                    food.Click += Data_Click;
                    panel.Controls.Add(food);
                }
            }

            foodCat();
        }
        private void beverage_Click(object sender, EventArgs e)
        {
            panel.Controls.Clear();
            panel.FlowDirection = FlowDirection.LeftToRight;
            foreach (Product p in products)
            {
                if (p.Category.Equals("Beverages"))
                {
                    Button bvg = new Button
                    {
                        Text = $"ID: {p.ID}\n{p.Name} - ${p.Price}",
                        Width = 220,
                        Height = 249,
                        BackColor = Color.Lavender,
                        Tag = p,
                    };
                    bvg.Click += Data_Click;
                    panel.Controls.Add(bvg);
                }
            }
            beverageCat();
        }

        private void soup_Click(object sender, EventArgs e)
        {
            panel.Controls.Clear();
            panel.FlowDirection = FlowDirection.LeftToRight;
            foreach (Product p in products)
            {
                if (p.Category.Equals("Soup"))
                {
                    Button sp = new Button
                    {
                        Text = $"ID: {p.ID}\n{p.Name} - ${p.Price}",
                        Width = 300,
                        Height = 249,
                        BackColor = Color.Lavender,
                        Tag = p
                    };
                    sp.Click += Data_Click;
                    panel.Controls.Add(sp);
                }
            }
            soupCat();
        }

        private void dessert_Click(object sender, EventArgs e)
        {
            panel.Controls.Clear();
            panel.FlowDirection = FlowDirection.LeftToRight;
            foreach (Product p in products)
            {
                if (p.Category.Equals("Desserts"))
                {
                    Button dst = new Button
                    {
                        Text = $"ID: {p.ID}\n{p.Name} - ${p.Price}",
                        Width = 250,
                        Height = 249,
                        BackColor = Color.Lavender,
                        Tag = p
                    };
                    dst.Click += Data_Click;
                    panel.Controls.Add(dst);
                }
            }
            dessertCat();
        }

        private void datag_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (datag.CurrentRow == null)
                return;
        }
        private void add_Click(object sender, EventArgs e)
        {
            LineTotal l = new LineTotal();
            if (datag.CurrentRow == null)
            {
                return;
            }
            Sale s = (Sale)datag.CurrentRow.DataBoundItem;
            foreach (Product p in products)
            {
                if (s.OrderedProduct == p.Name && s.Quantity != 5)
                {
                    s.Quantity += 1;
                    s.Total = s.Quantity * p.Price;
                    foreach (Sale item in sale)
                    {
                        l.Linetotal += item.Total;
                    }
                    LineTotal($"{l.Linetotal} $");
                    ShowSales();
                    break;
                }
                else if (s.OrderedProduct == p.Name && s.Quantity == 5)
                {
                    string MessageBody = "One customer can't order more than 5 identical items.";
                    string windowTitle = "Information";
                    MessageBox.Show(MessageBody, windowTitle);
                    s.Quantity = 5;
                    s.Total = s.Quantity * p.Price;
                    break;
                }
            }
        }
        private void remove_Click(object sender, EventArgs e)
        {
            LineTotal l = new LineTotal();
            if (datag.CurrentRow == null)
            {
                return;
            }
            Sale s = (Sale)datag.CurrentRow.DataBoundItem;
            foreach (Product p in products)
            {
                if (s.OrderedProduct == p.Name && s.Quantity > 0)
                {
                    s.Quantity -= 1;
                    s.Total = s.Quantity * p.Price;
                    foreach (Sale item in sale)
                    {
                        l.Linetotal += item.Total;
                    }
                    LineTotal($"{l.Linetotal} $");
                    ShowSales();
                    break;
                }
            }
            if (s.Quantity <= 0)
            {
                sale.Remove(s);
            }
            ShowSales();
        }
        private void cash_Click(object sender, EventArgs e)
        {
            if (sale.Count == 0)
            {
                MessageBox.Show("There is no order to pay for.", "Info");
                return;
            }

            decimal total = GetOrderTotal();
            decimal cashGiven;

            if (!decimal.TryParse(cashIn.Text, out cashGiven))
            {
                MessageBox.Show("Please enter the cash given by the customer first.", "Info");
                cashIn.Focus();
                return;
            }

            if (cashGiven < total)
            {
                MessageBox.Show($"The cash given is not enough. Missing amount: {total - cashGiven:F2} $", "Info");
                cashIn.Focus();
                return;
            }

            decimal change = cashGiven - total;
            MessageBox.Show($"Change to give to the customer: {change:F2} $", "CHANGE");
            try
            {
                orders.SaveOrder(name.Text.Trim(), GetOrderTotal(), "Cash"); 
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not save the order: " + ex.Message, "D.B Error");
                return;
            }
            FinishOrder();
        }

        private void card_Click(object sender, EventArgs e)
        {
            if (sale.Count == 0)
            {
                MessageBox.Show("There is no order to pay for.", "Warning!");
                return;
            }
            try
            {
                orders.SaveOrder(name.Text.Trim(), GetOrderTotal(), "Card");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not save the order: " + ex.Message, "D.B Error");
                return;
            }
            FinishOrder();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable table = orders.GetAllOrders();

                Form f = new Form();
                f.Text = "All Time Orders";
                f.Icon = this.Icon;
                f.ClientSize = new Size(750, 420);
                f.BackColor = Color.MintCream;
                f.StartPosition = FormStartPosition.CenterParent;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.ShowInTaskbar = false;
                f.Font = new Font("Bahnschrift Condensed", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);

                DataGridView grid = new DataGridView();
                grid.Dock = DockStyle.Fill;
                grid.AllowUserToAddRows = false;
                grid.AllowUserToDeleteRows = false;
                grid.AllowUserToResizeColumns = false;
                grid.AllowUserToResizeRows = false;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.BackgroundColor = Color.MintCream;
                grid.BorderStyle = BorderStyle.Fixed3D;
                grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                grid.ReadOnly = true;
                grid.RowHeadersVisible = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.MultiSelect = false;
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                grid.DataSource = table;

                f.Controls.Add(grid);
                f.ShowDialog(this);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not load the orders: " + ex.Message, "DB Error");
            }
        }

        private void save_Click(object sender, EventArgs e)
        {
            if (name.Text.Trim() == "")
            {
                return;
            }
            name.ReadOnly = true;
            name.Cursor = Cursors.Default;
        }

        private void edit_Click(object sender, EventArgs e)
        {
            name.ReadOnly = false;
            name.Cursor = Cursors.IBeam;
            name.Focus();
        }

        private decimal GetOrderTotal()
        {
            decimal total = 0;
            foreach (Sale s in sale)
            {
                total += s.Total;
            }
            return total;
        }
        private void FinishOrder()
        {
            food.Cursor = Cursors.Hand;
            food.BackColor = SystemColors.Highlight;
            food.ForeColor = Color.Black;
            beverage.Cursor = Cursors.Hand;
            beverage.BackColor = SystemColors.Highlight;
            beverage.ForeColor = Color.Black;
            soup.Cursor = Cursors.Hand;
            soup.BackColor = SystemColors.Highlight;
            soup.ForeColor = Color.Black;
            dessert.Cursor = Cursors.Hand;
            dessert.BackColor = SystemColors.Highlight;
            dessert.ForeColor = Color.Black;
            panel.Controls.Clear();
            sale.Clear();
            ShowSales();
            LineTotal("0,00 $");
            cashIn.Clear();
            name.Clear();
            name.ReadOnly = false;
        }
        private void LineTotal(string ttl)
        {
            lineTotal.Text = ttl;
        }
        private void ShowSales()
        {
            datag.DataSource = null;
            datag.DataSource = sale;
        }

        public void setProducts()
        {
            products.Add(new Product { ID = 1, Category = "Food", Name = "Kebap", Price = 12.50m });
            products.Add(new Product { ID = 2, Category = "Food", Name = "Hamburger", Price = 14.99m });
            products.Add(new Product { ID = 3, Category = "Food", Name = "Borek", Price = 8.50m });
            products.Add(new Product { ID = 4, Category = "Food", Name = "Meat & Rice", Price = 16.95m });
            products.Add(new Product { ID = 5, Category = "Food", Name = "Pasta", Price = 14.50m });
            products.Add(new Product { ID = 6, Category = "Food", Name = "Lahmacun", Price = 6.99m });
            products.Add(new Product { ID = 7, Category = "Food", Name = "Pizza", Price = 15.99m });
            products.Add(new Product { ID = 8, Category = "Food", Name = "Doner", Price = 11.50m });
            products.Add(new Product { ID = 9, Category = "Food", Name = "Chicken Wrap", Price = 10.25m });
            products.Add(new Product { ID = 10, Category = "Food", Name = "Meatballs", Price = 13.99m });


            products.Add(new Product { ID = 11, Category = "Beverages", Name = "Coke", Price = 2.99m });
            products.Add(new Product { ID = 12, Category = "Beverages", Name = "Water", Price = 1.50m });
            products.Add(new Product { ID = 13, Category = "Beverages", Name = "Tea", Price = 2.50m });
            products.Add(new Product { ID = 14, Category = "Beverages", Name = "Coffee", Price = 3.75m });
            products.Add(new Product { ID = 15, Category = "Beverages", Name = "Juice", Price = 3.99m });


            products.Add(new Product { ID = 16, Category = "Soup", Name = "Chicken noodle soup", Price = 6.50m });
            products.Add(new Product { ID = 17, Category = "Soup", Name = "Tomato soup", Price = 5.99m });
            products.Add(new Product { ID = 18, Category = "Soup", Name = "Minestrone", Price = 6.25m });
            products.Add(new Product { ID = 19, Category = "Soup", Name = "Lentil soup", Price = 5.75m });
            products.Add(new Product { ID = 20, Category = "Soup", Name = "French onion soup", Price = 8.95m });
            products.Add(new Product { ID = 21, Category = "Soup", Name = "Clam chowder", Price = 9.25m });
            products.Add(new Product { ID = 22, Category = "Soup", Name = "Butternut squash soup", Price = 7.25m });
            products.Add(new Product { ID = 23, Category = "Soup", Name = "Cream of mushroom soup", Price = 6.95m });
            products.Add(new Product { ID = 24, Category = "Soup", Name = "Miso soup", Price = 4.50m });
            products.Add(new Product { ID = 25, Category = "Soup", Name = "Beef and barley soup", Price = 7.99m });


            products.Add(new Product { ID = 26, Category = "Desserts", Name = "Chocolate brownies", Price = 6.99m });
            products.Add(new Product { ID = 27, Category = "Desserts", Name = "Apple crisp", Price = 7.50m });
            products.Add(new Product { ID = 28, Category = "Desserts", Name = "Mug cake", Price = 5.50m });
            products.Add(new Product { ID = 29, Category = "Desserts", Name = "Cheesecake", Price = 8.99m });
            products.Add(new Product { ID = 30, Category = "Desserts", Name = "Pudding", Price = 5.99m });
        }
        private void foodCat()
        {
            foreach (Product p in products)
            {
                if (p.Category.Equals("Food"))
                {
                    food.BackColor = Color.DarkOrange;
                    food.Cursor = Cursors.Default;
                    food.ForeColor = Color.White;

                    beverage.Cursor = Cursors.Hand;
                    beverage.BackColor = SystemColors.Highlight;
                    beverage.ForeColor = Color.Black;

                    soup.Cursor = Cursors.Hand;
                    soup.BackColor = SystemColors.Highlight;
                    soup.ForeColor = Color.Black;

                    dessert.Cursor = Cursors.Hand;
                    dessert.BackColor = SystemColors.Highlight;
                    dessert.ForeColor = Color.Black;
                }
            }
        }
        private void beverageCat()
        {
            foreach (Product p in products)
            {
                if (p.Category.Equals("Beverages"))
                {
                    beverage.BackColor = Color.DarkOrange;
                    beverage.ForeColor = Color.White;
                    beverage.Cursor = Cursors.Default;

                    food.Cursor = Cursors.Hand;
                    food.BackColor = SystemColors.Highlight;
                    food.ForeColor = Color.Black;

                    soup.Cursor = Cursors.Hand;
                    soup.BackColor = SystemColors.Highlight;
                    soup.ForeColor = Color.Black;

                    dessert.Cursor = Cursors.Hand;
                    dessert.BackColor = SystemColors.Highlight;
                    dessert.ForeColor = Color.Black;
                }
            }
        }
        private void soupCat()
        {
            foreach (Product p in products)
            {
                if (p.Category.Equals("Soup"))
                {
                    soup.BackColor = Color.DarkOrange;
                    soup.ForeColor = Color.White;
                    soup.Cursor = Cursors.Default;

                    food.Cursor = Cursors.Hand;
                    food.BackColor = SystemColors.Highlight;
                    food.ForeColor = Color.Black;

                    beverage.Cursor = Cursors.Hand;
                    beverage.BackColor = SystemColors.Highlight;
                    beverage.ForeColor = Color.Black;

                    dessert.Cursor = Cursors.Hand;
                    dessert.BackColor = SystemColors.Highlight;
                    dessert.ForeColor = Color.Black;
                }
            }
        }
        private void dessertCat()
        {
            foreach (Product p in products)
            {
                if (p.Category.Equals("Desserts"))
                {
                    dessert.BackColor = Color.DarkOrange;
                    dessert.ForeColor = Color.White;
                    dessert.Cursor = Cursors.Default;

                    food.Cursor = Cursors.Hand;
                    food.BackColor = SystemColors.Highlight;
                    food.ForeColor = Color.Black;

                    beverage.Cursor = Cursors.Hand;
                    beverage.BackColor = SystemColors.Highlight;
                    beverage.ForeColor = Color.Black;

                    soup.Cursor = Cursors.Hand;
                    soup.BackColor = SystemColors.Highlight;
                    soup.ForeColor = Color.Black;
                }
            }
        }
        private void add_enter(object sender, EventArgs e)
        {
            add.BackColor = Color.Red;
        }
        private void add_leave(object sender, EventArgs e)
        {
            add.BackColor = Color.Maroon;
        }
        private void re_enter(object sender, EventArgs e)
        {
            remove.BackColor = Color.Red;
        }
        private void re_leave(object sender, EventArgs e)
        {
            remove.BackColor = Color.Maroon;
        }
        private void cash_enter(object sender, EventArgs e)
        {
            cash.BackColor = Color.Red;
        }
        private void cash_leave(object sender, EventArgs e)
        {
            cash.BackColor = Color.Maroon;
        }
        private void card_enter(object sender, EventArgs e)
        {
            card.BackColor = Color.Red;
        }
        private void card_leave(object sender, EventArgs e)
        {
            card.BackColor = Color.Maroon;
        }
        private void btn_enter(object sender, EventArgs e)
        {
            allorders.BackColor = Color.Red;
        }
        private void btn_leave(object sender, EventArgs e)
        {
            allorders.BackColor = Color.Maroon;
        }
    }
}