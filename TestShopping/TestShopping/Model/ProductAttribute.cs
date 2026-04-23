using System.ComponentModel.DataAnnotations;

namespace TestShopping.Model;

public class ProductAttribute
{
    [Key]public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; }
    public Guid AttributeId { get; set; }
    public Attribute Attribute { get; set; }
    public string Value { get; set; } 
}