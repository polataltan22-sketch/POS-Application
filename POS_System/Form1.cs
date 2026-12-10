using System.ComponentModel;

namespace POS_System
{
    public partial class POS : Form
    {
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

            products.Add(new Product { ID = 1, Category = "Food", Name = "Lahmacun", Price = 6 });
            products.Add(new Product { ID = 2, Category = "Food", Name = "Hamburger", Price = 15 });
            products.Add(new Product { ID = 3, Category = "Food", Name = "Borek", Price = 8 });
            products.Add(new Product { ID = 4, Category = "Food", Name = "Meat & Rice", Price = 17 });
            products.Add(new Product { ID = 5, Category = "Food", Name = "Pasta", Price = 15 });

            products.Add(new Product { ID = 6, Category = "Beverages", Name = "Coke", Price = 3 });
            products.Add(new Product { ID = 7, Category = "Beverages", Name = "Water", Price = 2 });
            products.Add(new Product { ID = 8, Category = "Beverages", Name = "Tea", Price = 3 });
            products.Add(new Product { ID = 9, Category = "Beverages", Name = "Coffe", Price = 4 });
            products.Add(new Product { ID = 10, Category = "Beverages", Name = "Juice", Price = 4 });

            products.Add(new Product { ID = 11, Category = "Soup", Name = "Chicken noodle soup", Price = 6 });
            products.Add(new Product { ID = 12, Category = "Soup", Name = "Tomato soup", Price = 6 });
            products.Add(new Product { ID = 13, Category = "Soup", Name = "Minestrone", Price = 6 });
            products.Add(new Product { ID = 14, Category = "Soup", Name = "Lentil soup", Price = 6 });
            products.Add(new Product { ID = 15, Category = "Soup", Name = "French onion soup", Price = 9 });
            products.Add(new Product { ID = 16, Category = "Soup", Name = "Clam chowder", Price = 9 });
            products.Add(new Product { ID = 17, Category = "Soup", Name = "Butternut squash soup", Price = 7 });
            products.Add(new Product { ID = 18, Category = "Soup", Name = "Cream of mushroom soup", Price = 7 });
            products.Add(new Product { ID = 19, Category = "Soup", Name = "Miso soup", Price = 4 });
            products.Add(new Product { ID = 20, Category = "Soup", Name = "Beef and barley soup", Price = 8 });

            products.Add(new Product { ID = 21, Category = "Desserts", Name = "Chocolate brownies", Price = 7 });
            products.Add(new Product { ID = 22, Category = "Desserts", Name = "Apple crisp", Price = 8 });
            products.Add(new Product { ID = 23, Category = "Desserts", Name = "Mug cake", Price = 6 });
            products.Add(new Product { ID = 24, Category = "Desserts", Name = "Cheesecake", Price = 9 });
            products.Add(new Product { ID = 25, Category = "Desserts", Name = "Pudding", Price = 6 });
        }
        private void ShowSales()
        {
            datag.DataSource = null;
            datag.DataSource = sale;
        }
        private void FoodButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Product p = btn.Tag as Product;

            bool found = false;

            foreach (Sale s in sale)
            {
                if (s.OrderedProduct == p.Name)
                {
                    s.Quantity += 1;
                    s.Total = s.Quantity * p.Price;
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                Sale newSale = new Sale();
                newSale.OrderedProduct = p.Name;
                newSale.Quantity = 1;
                newSale.Total = p.Price;
                sale.Add(newSale);
            }
            ShowSales();
        }
        private void BeveragesButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Product p = btn.Tag as Product;

            bool found = false;

            foreach (Sale s in sale)
            {
                if (s.OrderedProduct == p.Name)
                {
                    s.Quantity += 1;
                    s.Total = s.Quantity * p.Price;
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                Sale newSale = new Sale();
                newSale.OrderedProduct = p.Name;
                newSale.Quantity = 1;
                newSale.Total = p.Price;
                sale.Add(newSale);
            }
            ShowSales();
        }
        private void SoupButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Product p = btn.Tag as Product;

            bool found = false;

            foreach (Sale s in sale)
            {
                if (s.OrderedProduct == p.Name)
                {
                    s.Quantity += 1;
                    s.Total = s.Quantity * p.Price;
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                Sale newSale = new Sale();
                newSale.OrderedProduct = p.Name;
                newSale.Quantity = 1;
                newSale.Total = p.Price;
                sale.Add(newSale);
            }
            ShowSales();
        }
        private void DessertButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Product p = btn.Tag as Product;

            bool found = false;

            foreach (Sale s in sale)
            {
                if (s.OrderedProduct == p.Name)
                {
                    s.Quantity += 1;
                    s.Total = s.Quantity * p.Price;
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                Sale newSale = new Sale();
                newSale.OrderedProduct = p.Name;
                newSale.Quantity = 1;
                newSale.Total = p.Price;
                sale.Add(newSale);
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
                        Text = $"{p.Name} - ${p.Price}",
                        Width = 200,
                        Height = 249,
                        Tag = p
                    };
                    food.Click += FoodButton_Click;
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
                        Text = $"{p.Name} - ${p.Price}",
                        Width = 200,
                        Height = 249,
                        Tag = p
                    };
                    bvg.Click += BeveragesButton_Click;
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
                        Text = $"{p.Name} - ${p.Price}",
                        Width = 200,
                        Height = 249,
                        Tag = p
                    };
                    sp.Click += SoupButton_Click;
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
                        Text = $"{p.Name} - ${p.Price}",
                        Width = 200,
                        Height = 249,
                        Tag = p
                    };
                    dst.Click += DessertButton_Click;
                    panel.Controls.Add(dst);
                }
            }
            dessertCat();
        }
        private void foodCat()
        {
            foreach (Product p in products)
            {
                if (p.Category.Equals("Food"))
                {
                    food.BackColor = Color.DarkOrange;
                    food.ForeColor = Color.White;

                    beverage.BackColor = SystemColors.Highlight;
                    beverage.ForeColor = Color.Black;

                    soup.BackColor = SystemColors.Highlight;
                    soup.ForeColor = Color.Black;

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

                    food.BackColor = SystemColors.Highlight;
                    food.ForeColor = Color.Black;

                    soup.BackColor = SystemColors.Highlight;
                    soup.ForeColor = Color.Black;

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

                    food.BackColor = SystemColors.Highlight;
                    food.ForeColor = Color.Black;

                    beverage.BackColor = SystemColors.Highlight;
                    beverage.ForeColor = Color.Black;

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

                    food.BackColor = SystemColors.Highlight;
                    food.ForeColor = Color.Black;

                    beverage.BackColor = SystemColors.Highlight;
                    beverage.ForeColor = Color.Black;

                    soup.BackColor = SystemColors.Highlight;
                    soup.ForeColor = Color.Black;
                }
            }
        }

        private void panel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void datag_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
    }
}
