using System.ComponentModel.DataAnnotations;
using TestShopping.DTOs;

namespace TestShopping.Model;

public class Attribute
{
    [Key]public Guid Id { get; set; }
    public string Title { get; set; }
    public ModelType ModelType { get; set; }
    public Guid ProductTypeId { get; set; }
    public ProductType ProductType { get; set; }
}