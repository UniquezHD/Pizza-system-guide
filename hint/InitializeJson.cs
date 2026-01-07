using(StreamReader r = new StreamReader(Properties.Settings.Default.JsonPath))
{
    string json = r.ReadToEnd();

    var jsonObject = JsonDocument.Parse(json);

    pizzas = jsonObject.RootElement.GetProperty("pizzas");

    if(!util.IsJsonValid(pizzas))
    {
        return;
    }

    // use data
}