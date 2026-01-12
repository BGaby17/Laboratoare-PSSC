using System.Threading.Tasks;
using Orders.Domain.Models;

namespace Orders.Domain.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<ProductCode>> GetExistingProductsAsync(IEnumerable<string> productsToCheck);
    Task<IEnumerable<KeyValuePair<ProductCode, decimal>>> GetProductPricesAsync(IEnumerable<string> productsToCheck);
}