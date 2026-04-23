using TestShopping.Abstractions;
using TestShopping.Data;
using TestShopping.DTOs;
using TestShopping.Model;
using Attribute = TestShopping.Model.Attribute;

namespace TestShopping.Services;

public class ProductService(ApplicationDbContext context) : IProductService
{
    public ProductType AddProductType(string name)
    {
        if (context.ProductTypes.Any(pt => pt.Name == name))
        {
            throw new ArgumentException($"Product type with name {name} already exists");
        }
        var productType = new ProductType
        {
            Name = name
        };
        context.ProductTypes.Add(productType);
        context.SaveChanges();
        return productType;
    }

    public Attribute AddAttribute(AddAttributeRequest request)
    {
        var productType = context.ProductTypes.Find(request.ProductTypeId);
        if (productType == null)
        {
            throw new ArgumentException("دسته کالا نا معتبر است");
        }
        if (context.Attributes.Any(a => a.Title == request.Title && a.ProductTypeId == request.ProductTypeId))
        {
            throw new ArgumentException($"Attribute with title {request.Title} for {productType.Name} already exists");
        }
        var attribute = new Attribute
        {
            Title = request.Title,
            ProductType = productType,
            ModelType = request.ModelType
        };
        context.Attributes.Add(attribute);
        context.SaveChanges();
        return attribute;
    }

    public List<Attribute> GetAttributes(Guid productTypeId)
    {
        return context.Attributes.Where(a => a.ProductTypeId == productTypeId).ToList();
    }

    public Product AddProduct(AddProductRequest request)
    {
        throw new NotImplementedException();//------------------------
    }
}