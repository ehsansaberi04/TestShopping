using System.ComponentModel.DataAnnotations;

namespace TestShopping.Model;

public class Product
{
    [Key]public Guid Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public string? ImageAddress { get; set; }
    public Guid ProductTypeId { get; set; }
    public ProductType ProductType { get; set; }
}