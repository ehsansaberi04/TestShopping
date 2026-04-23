using TestShopping.Model;

namespace TestShopping.Abstractions;

public interface ISearchService
{
    public IEnumerable<ProductType> GetProductTypes();
    public IEnumerable<Product> GetProducts();
    public IEnumerable<Product> GetProductsByType(Guid productTypeId);
    public IEnumerable<Product> GetProductsBySearch(Guid productTypeId, string searchTerm);
}