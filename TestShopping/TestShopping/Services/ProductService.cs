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
        var productType = context.ProductTypes.Find(request.ProductTypeId);
        if (productType == null)
        {
            throw new ArgumentException("دسته کالا نا معتبر است");
        }

        if (context.Products.Any(p => p.Name == request.Name && p.ProductTypeId == request.ProductTypeId))
        {
            throw new ArgumentException($"Product with name {request.Name} for {productType.Name} already exists");
        }

        var product = new Product
        {
            Name = request.Name,
            Code = request.Code,
            ProductType = productType,
            Description = request.Descrioption,
            IsActive = request.IsActive,
            ImageAddress = request.ImageAddress,
        };
        foreach (var pAttr in request.ProductAttributes)
        {
            pAttr.Product = product;
            context.ProductAttributes.Add(pAttr);
        }

        context.Products.Add(product);
        context.SaveChanges();
        return product;
    }

    public Product GetProductById(Guid productId)
    {
        var product = context.Products.Find(productId);
        if (product == null)
            return product;
        throw new ArgumentException("دسته کالا نا معتبر است");
    }

    public string AddProductAttributes(List<PAttrRequest> request)
    {
        try
        {
            foreach (var pAttrDTO in request)
            {
                var PA = new ProductAttribute
                {
                    AttributeId = pAttrDTO.AttributeId,
                    ProductId = pAttrDTO.ProductId,
                    Value = pAttrDTO.Value
                };
                context.ProductAttributes.Add(PA);
            }

            context.SaveChanges();
            return "ok";
        }
        catch (Exception e)
        {
            return e.Message;
        }
    }
}