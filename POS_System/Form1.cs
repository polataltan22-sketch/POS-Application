using System.ComponentModel;

namespace POS_System
{
    public partial class POS : Form
    {
        List<Product> products = new List<Product>();
        public POS()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        { 

            products.Add(new Product { ID = 1, Category = "Food", Name = "Lahmacun", Price = 50 });
            products.Add(new Product { ID = 2, Category = "Food", Name = "Hamburger", Price = 50 });
            products.Add(new Product { ID = 3, Category = "Food", Name = "Borek", Price = 20 });
            products.Add(new Product { ID = 4, Category = "Food", Name = "Meat & Rice", Price = 60 });
            products.Add(new Product { ID = 5, Category = "Food", Name = "Pasta", Price = 20 });

            products.Add(new Product { ID = 6, Category = "Beverages", Name = "Coke", Price = 20 });
            products.Add(new Product { ID = 7, Category = "Beverages", Name = "Water", Price = 10 });
            products.Add(new Product { ID = 8, Category = "Beverages", Name = "Tea", Price = 10 });
            products.Add(new Product { ID = 9, Category = "Beverages", Name = "Coffe", Price = 20 });
            products.Add(new Product { ID = 10, Category = "Beverages", Name = "Juice", Price = 10 });

            products.Add(new Product { ID = 11, Category = "Soup", Name = "Chicken noodle soup", Price = 15 });
            products.Add(new Product { ID = 12, Category = "Soup", Name = "Tomato soup", Price = 12 });
            products.Add(new Product { ID = 13, Category = "Soup", Name = "Minestrone", Price = 18 });
            products.Add(new Product { ID = 14, Category = "Soup", Name = "Lentil soup", Price = 15 });
            products.Add(new Product { ID = 15, Category = "Soup", Name = "French onion soup", Price = 25 });
            products.Add(new Product { ID = 16, Category = "Soup", Name = "Clam chowder", Price = 15 });
            products.Add(new Product { ID = 17, Category = "Soup", Name = "Butternut squash soup", Price = 30 });
            products.Add(new Product { ID = 18, Category = "Soup", Name = "Cream of mushroom soup", Price = 40 });
            products.Add(new Product { ID = 19, Category = "Soup", Name = "Miso soup", Price = 15 });
            products.Add(new Product { ID = 20, Category = "Soup", Name = "Beef and barley soup", Price = 35 });

            products.Add(new Product { ID = 21, Category = "Desserts", Name = "Pants", Price = 80 });
            products.Add(new Product { ID = 22, Category = "Desserts", Name = "Shirt", Price = 55 });
            products.Add(new Product { ID = 23, Category = "Desserts", Name = "Hat", Price = 60 });
            products.Add(new Product { ID = 24, Category = "Desserts", Name = "Gloves", Price = 20 });
            products.Add(new Product { ID = 25, Category = "Desserts", Name = "Shoes", Price = 80 });
        }
        private void food_Click(object sender, EventArgs e)
        {
            foreach (Product p in products)
            {
                if (p.Category.Equals("Food"))
                {
                    
                }
            }
            foodCat();
        }

        private void beverage_Click(object sender, EventArgs e)
        {
            beverageCat();
        }

        private void soup_Click(object sender, EventArgs e)
        {
            soupCat();
        }

        private void dessert_Click(object sender, EventArgs e)
        {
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
    }
}
