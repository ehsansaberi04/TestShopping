using System.ComponentModel.DataAnnotations;

namespace TestShopping.Model;

public class ProductType
{
    [Key]public Guid Id { get; set; }
    public string Name { get; set; }
}