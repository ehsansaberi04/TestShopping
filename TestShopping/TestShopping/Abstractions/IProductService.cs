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
    // and now we make the relation class (ProductAttribute) and add Product into it.
    public List<Attribute> GetAttributes(Guid productTypeId);
    public Product AddProduct(AddProductRequest request);
}