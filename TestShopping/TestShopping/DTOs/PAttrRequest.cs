namespace TestShopping.DTOs;

public class PAttrRequest
{
    public Guid AttributeId { get; set; }
    public Guid ProductId { get; set; }
    public string Value { get; set; }
}