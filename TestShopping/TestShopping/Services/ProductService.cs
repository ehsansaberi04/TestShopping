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
        try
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
            context.Products.Add(product);
            foreach (var pAttr in request.PAttrRequests)
            {
                var attr = context.Attributes.Find(pAttr.AttributeId);
                if (attr == null)
                {
                    throw new AggregateException("اتریبیوت رو نداریم");
                }

                if (!isValueCurrect(pAttr))
                    throw new Exception($"مقدار برای ویژگی {attr.Title} درست نیست");
                var productAttr = new ProductAttribute()
                {
                    Attribute = attr,
                    Value = pAttr.Value,
                    Product = product
                };
                context.ProductAttributes.Add(productAttr);
            }
            context.SaveChanges();
            return product;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private bool isValueCurrect(PAttrRequest pAttr)
    {
        var attribute = context.Attributes.Find(pAttr.AttributeId);
        switch (attribute.ModelType)
        {
            case ModelType.String:
                return true;
            case ModelType.Int:
                if(int.TryParse(pAttr.Value, out _))
                    return true;
                break;
            case ModelType.Bool:
                if (pAttr.Value == "true" || pAttr.Value == "false")
                    return true;
                break;
            default:
                return false;
        }
        return false;
    }
}