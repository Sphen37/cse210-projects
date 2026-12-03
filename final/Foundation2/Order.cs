class Order
{
    private List<Product> _products;
    private Customer _customer;
    private double _totalCost;
    private string _sLabel;
    public Order(List<Product> products, Customer customer)
    {
        _products = products;
        _customer = customer;
        Total();
        _sLabel = customer.GetCustomer();
    }
    public void Total()
    {
        foreach(Product product in _products)
        {
            _totalCost += product.CalcCost();
        }
    }
    public void ShippingTotal()
    {
        if (_customer.ISUSA())
        {
            _totalCost += 5;
        }
        else
        {
            _totalCost += 35;
        }
    }
    private string CreatePLabel()
    {
        string pLabel = "";
        foreach(Product product in _products)
        {
            pLabel += product.GetProduct() + "\n";
        }
        return pLabel;
    }
    public void Display()
    {
        Console.WriteLine("__Packing Label__");
        Console.WriteLine(CreatePLabel());
        Console.WriteLine("__Shipping Label__");
        Console.WriteLine(_sLabel);
        Console.WriteLine();
        Console.WriteLine($"The cost of your order before the shipping cost is: ${_totalCost}");
        ShippingTotal();
        Console.WriteLine($"With the shipping cost: ${_totalCost}");
        Console.WriteLine();
    }
}