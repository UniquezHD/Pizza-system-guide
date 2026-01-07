public Recipe(Ordre ordre, List<Pizza> pizzas, double total)
{
    InitializeComponent();

    this.ordre = ordre;
    this.pizzas = pizzas;
    this.total = total;

    InitTextBox(this.ordre.GetName(), this.ordre.GetAdress(), this.ordre.GetPhoneNumber(), this.ordre.IsDelivery(), this.pizzas, this.total);
}