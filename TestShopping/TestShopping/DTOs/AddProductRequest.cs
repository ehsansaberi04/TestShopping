using TestShopping.Model;

namespace TestShopping.DTOs;

public class AddProductRequest
{
    public Guid ProductTypeId { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public string? Descrioption { get; set; }
    public string IsActive { get; set; }
    public string? ImageAddress { get; set; }
    public List<ProductAttribute> ProductAttributes { get; set; }
}