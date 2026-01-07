private void PlaceOrder()
{
    // user input checks

    order = new Order(textBox1.Text, textBox2.Text, Int32.Parse(textBox3.Text), isDelivery);

    Recipe recipe = new Recipe(order, pizzaList, totalPrice);
    recipe.ShowDialog();
}