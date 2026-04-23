using TestShopping.DTOs;
using TestShopping.Model;
using Attribute = TestShopping.Model.Attribute;

namespace TestShopping.Abstractions;

public interface IProductService
{
    public ProductType AddProductType(string name);
    public Attribute AddAttribute(AddAttributeRequest request);
    
    
    // when we want to add a product first take All ProductAttributes in our costum DTO 'PAttrRequest'
    // 'PAttrRequest' contains a value and AttributeId
    // and now we add make the relation class and add Product into it.
    public List<Attribute> GetAttributes(Guid productTypeId);
    public Product AddProduct(AddProductRequest request);
}