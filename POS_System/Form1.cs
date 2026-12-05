namespace POS_System
{
    public partial class Form1 : Form
    {
        List<Product> products = new List<Product>();
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            products.Add(new Product { ID = 1, Category = "Food", Name = "Lahmacun", Price = 50, Stock = 3 });
            products.Add(new Product { ID = 2, Category = "Food", Name = "Hamburger", Price = 50, Stock = 5 });
            products.Add(new Product { ID = 3, Category = "Food", Name = "Borek", Price = 20, Stock = 5 });
            products.Add(new Product { ID = 4, Category = "Food", Name = "Meat & Rice", Price = 60, Stock = 2 });
            products.Add(new Product { ID = 5, Category = "Food", Name = "Pasta", Price = 20, Stock = 10 });

            products.Add(new Product { ID = 6, Category = "Drink", Name = "Coke", Price = 20, Stock = 50 });
            products.Add(new Product { ID = 7, Category = "Drink", Name = "Water", Price = 10, Stock = 50 });
            products.Add(new Product { ID = 8, Category = "Drink", Name = "Tea", Price = 10, Stock = 50 });
            products.Add(new Product { ID = 9, Category = "Drink", Name = "Coffe", Price = 20, Stock = 50 });
            products.Add(new Product { ID = 10, Category = "Drink", Name = "Fruit Juice", Price = 10, Stock = 50 });

            products.Add(new Product { ID = 11, Category = "Vegetables and Fruits", Name = "Tomato", Price = 15, Stock = 20 });
            products.Add(new Product { ID = 12, Category = "Vegetables and Fruits", Name = "Potato", Price = 12, Stock = 20 });
            products.Add(new Product { ID = 13, Category = "Vegetables and Fruits", Name = "Onion", Price = 18, Stock = 20 });
            products.Add(new Product { ID = 14, Category = "Vegetables and Fruits", Name = "Pepper", Price = 15, Stock = 20 });
            products.Add(new Product { ID = 15, Category = "Vegetables and Fruits", Name = "Lemon", Price = 25, Stock = 20 });
            products.Add(new Product { ID = 16, Category = "Vegetables and Fruits", Name = "Cabbage", Price = 15, Stock = 20 });
            products.Add(new Product { ID = 17, Category = "Vegetables and Fruits", Name = "Peach", Price = 30, Stock = 20 });
            products.Add(new Product { ID = 18, Category = "Vegetables and Fruits", Name = "Grape", Price = 40, Stock = 20 });
            products.Add(new Product { ID = 19, Category = "Vegetables and Fruits", Name = "Carrot", Price = 15, Stock = 20 });
            products.Add(new Product { ID = 20, Category = "Vegetables and Fruits", Name = "Banana", Price = 35, Stock = 20 });

            products.Add(new Product { ID = 21, Category = "Clothing", Name = "Pants", Price = 80, Stock = 3 });
            products.Add(new Product { ID = 22, Category = "Clothing", Name = "Shirt", Price = 55, Stock = 10 });
            products.Add(new Product { ID = 23, Category = "Clothing", Name = "Hat", Price = 60, Stock = 2 });
            products.Add(new Product { ID = 24, Category = "Clothing", Name = "Gloves", Price = 20, Stock = 5 });
            products.Add(new Product { ID = 25, Category = "Clothing", Name = "Shoes", Price = 80, Stock = 5 });

            products.Add(new Product { ID = 26, Category = "Electronics", Name = "Mouse", Price = 100, Stock = 2 });
            products.Add(new Product { ID = 27, Category = "Electronics", Name = "Keyboard", Price = 150, Stock = 3 });
            products.Add(new Product { ID = 28, Category = "Electronics", Name = "Monitor", Price = 450, Stock = 1 });
            products.Add(new Product { ID = 29, Category = "Electronics", Name = "Headphones", Price = 220, Stock = 3 });
            products.Add(new Product { ID = 30, Category = "Electronics", Name = "USB", Price = 85, Stock = 10 });

            products.Add(new Product { ID = 31, Category = "Crockery", Name = "Spoon", Price = 10, Stock = 30 });
            products.Add(new Product { ID = 32, Category = "Crockery", Name = "Fork", Price = 10, Stock = 30 });
            products.Add(new Product { ID = 33, Category = "Crockery", Name = "Plate", Price = 16, Stock = 50 });
            products.Add(new Product { ID = 34, Category = "Crockery", Name = "Cup", Price = 35, Stock = 10 });
            products.Add(new Product { ID = 35, Category = "Crockery", Name = "Spatula", Price = 15, Stock = 10 });
        }
        private void food_Click(object sender, EventArgs e)
        {
            foodCat();
        }

        private void drink_Click(object sender, EventArgs e)
        {
            drinkCat();
        }

        private void v_f_Click(object sender, EventArgs e)
        {
            v_fCat();
        }

        private void clothing_Click(object sender, EventArgs e)
        {
            clothingCat();
        }

        private void electronics_Click(object sender, EventArgs e)
        {
            electronicsCat();
        }

        private void crockery_Click(object sender, EventArgs e)
        {
            crockeryCat();
        }
        private void foodCat()
        {
            foreach (Product p in products)
            {
                if (p.Category.Equals("Food"))
                {
                    food.BackColor = Color.DarkOrange;
                    food.ForeColor = Color.White;

                    drink.BackColor = SystemColors.Highlight;
                    drink.ForeColor = Color.Black;

                    v_f.BackColor = SystemColors.Highlight;
                    v_f.ForeColor = Color.Black;

                    clothing.BackColor = SystemColors.Highlight;
                    clothing.ForeColor = Color.Black;

                    electronics.BackColor = SystemColors.Highlight;
                    electronics.ForeColor = Color.Black;

                    crockery.BackColor = SystemColors.Highlight;
                    crockery.ForeColor = Color.Black;
                }
            }
        }
        private void drinkCat()
        {
            foreach (Product p in products)
            {
                if (p.Category.Equals("Drink"))
                {
                    drink.BackColor = Color.DarkOrange;
                    drink.ForeColor = Color.White;

                    food.BackColor = SystemColors.Highlight;
                    food.ForeColor = Color.Black;

                    v_f.BackColor = SystemColors.Highlight;
                    v_f.ForeColor = Color.Black;

                    clothing.BackColor = SystemColors.Highlight;
                    clothing.ForeColor = Color.Black;

                    electronics.BackColor = SystemColors.Highlight;
                    electronics.ForeColor = Color.Black;

                    crockery.BackColor = SystemColors.Highlight;
                    crockery.ForeColor = Color.Black;
                }
            }
        }
        private void v_fCat()
        {
            foreach (Product p in products)
            {
                if (p.Category.Equals("Vegetables and Fruits"))
                {
                    v_f.BackColor = Color.DarkOrange;
                    v_f.ForeColor = Color.White;

                    food.BackColor = SystemColors.Highlight;
                    food.ForeColor = Color.Black;

                    drink.BackColor = SystemColors.Highlight;
                    drink.ForeColor = Color.Black;

                    clothing.BackColor = SystemColors.Highlight;
                    clothing.ForeColor = Color.Black;

                    electronics.BackColor = SystemColors.Highlight;
                    electronics.ForeColor = Color.Black;

                    crockery.BackColor = SystemColors.Highlight;
                    crockery.ForeColor = Color.Black;
                }
            }
        }
        private void clothingCat()
        {
            foreach (Product p in products)
            {
                if (p.Category.Equals("Clothing"))
                {
                    clothing.BackColor = Color.DarkOrange;
                    clothing.ForeColor = Color.White;

                    food.BackColor = SystemColors.Highlight;
                    food.ForeColor = Color.Black;

                    drink.BackColor = SystemColors.Highlight;
                    drink.ForeColor = Color.Black;

                    v_f.BackColor = SystemColors.Highlight;
                    v_f.ForeColor = Color.Black;

                    electronics.BackColor = SystemColors.Highlight;
                    electronics.ForeColor = Color.Black;

                    crockery.BackColor = SystemColors.Highlight;
                    crockery.ForeColor = Color.Black;
                }
            }
        }
        private void electronicsCat()
        {
            foreach (Product p in products)
            {
                if (p.Category.Equals("Electronics"))
                {
                    electronics.BackColor = Color.DarkOrange;
                    electronics.ForeColor = Color.White;

                    food.BackColor = SystemColors.Highlight;
                    food.ForeColor = Color.Black;

                    drink.BackColor = SystemColors.Highlight;
                    drink.ForeColor = Color.Black;

                    v_f.BackColor = SystemColors.Highlight;
                    v_f.ForeColor = Color.Black;

                    clothing.BackColor = SystemColors.Highlight;
                    clothing.ForeColor = Color.Black;

                    crockery.BackColor = SystemColors.Highlight;
                    crockery.ForeColor = Color.Black;
                }
            }
        }
        private void crockeryCat()
        {
            foreach (Product p in products)
            {
                if (p.Category.Equals("Crockery"))
                {
                    crockery.BackColor = Color.DarkOrange;
                    crockery.ForeColor = Color.White;

                    food.BackColor = SystemColors.Highlight;
                    food.ForeColor = Color.Black;

                    drink.BackColor = SystemColors.Highlight;
                    drink.ForeColor = Color.Black;

                    v_f.BackColor = SystemColors.Highlight;
                    v_f.ForeColor = Color.Black;

                    clothing.BackColor = SystemColors.Highlight;
                    clothing.ForeColor = Color.Black;

                    electronics.BackColor = SystemColors.Highlight;
                    electronics.ForeColor = Color.Black;
                }
            }
        }
    }
}
