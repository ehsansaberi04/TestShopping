namespace TestShopping.DTOs;

public class AddAttributeRequest
{
    public Guid ProductTypeId { get; set; }
    public string Title { get; set; }
    public ModelType ModelType { get; set; }
}