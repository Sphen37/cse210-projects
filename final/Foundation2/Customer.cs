using System.ComponentModel.DataAnnotations;

class Customer
{
    private string _name;
    private Address _address;
    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }
    public bool ISUSA()
    {
        if(_address.ISUSA())
        { 
            return true;
        }
        else
        {
            return false;
        }
    }
    public string GetCustomer()
    {
        return ($"{_name}\n{_address.GetAddress()}");
    }
}