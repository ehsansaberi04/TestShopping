using TestShopping.DTOs;
using TestShopping.Model;
using Attribute = TestShopping.Model.Attribute;

namespace TestShopping.Abstractions;

public interface IProductService
{
    public ProductType AddProductType(string name);
    public Attribute AddAttribute(AddAttributeRequest request);
    
    // when we want to add a product first take All Attributes and make the relations between P & A
    public List<Attribute> GetAttributes(Guid productTypeId);
    public Product AddProduct(AddProductRequest request);
    
    public Product GetProductById(Guid productId);
    public string AddProductAttributes(List<PAttrRequest> request);
}