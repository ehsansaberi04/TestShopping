using System.Net.Mime;
using TestShopping.Abstractions;
using TestShopping.Data;
using TestShopping.Model;

namespace TestShopping.Services;

public class SearchService(ApplicationDbContext context) : ISearchService
{
    public IEnumerable<ProductType> GetProductTypes()
    {
        return context.ProductTypes.ToList();
    }

    public IEnumerable<Product> GetProducts()
    {
        return context.Products.ToList();
    }

    public IEnumerable<Product> GetProductsByType(Guid productTypeId)
    {
        return context.Products.Where(p => p.ProductTypeId == productTypeId);
    }
}