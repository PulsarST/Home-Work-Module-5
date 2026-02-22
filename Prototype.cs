namespace module5hw;

public class Order(int deliveryPrice, Discount discount, string paymentMethod) : ICloneable
{
    public List<Product> Products { get; private set; } = [];
    public int DeliveryPrice { get; set; } = deliveryPrice;
    public Discount Discount { get; set; } = discount;
    public string PaymentMethod { get; set; } = paymentMethod;

    public object Clone()
    {
        return new Order(DeliveryPrice, (Discount)Discount.Clone(), (string)PaymentMethod.Clone());
    }

}

public class Product(string name, string desc) : ICloneable
{
    public string Name { get; set; } = name;
    public string Description { get; set; } = desc;

    public object Clone()
    {
        return new Product((string)Name.Clone(), (string)Description.Clone());
    }

}

public class Discount : ICloneable
{
    public object Clone()
    {
        return new Discount();
    }
}
