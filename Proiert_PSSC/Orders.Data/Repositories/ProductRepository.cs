using Microsoft.EntityFrameworkCore;
using Orders.Data.Models;
using Orders.Domain.Models;
using Orders.Domain.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Orders.Data.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly OrdersContext _dbContext;

    public ProductRepository(OrdersContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Metoda 1 cerută de interfață
    public async Task<IEnumerable<ProductCode>> GetExistingProductsAsync(IEnumerable<string> productsToCheck)
    {
        var codes = await _dbContext.Products
            .Where(p => productsToCheck.Contains(p.Code))
            .Select(p => p.Code)
            .ToListAsync();

        var results = new List<ProductCode>();
            
        foreach (var c in codes)
        {
            if (ProductCode.TryParse(c, out var pc))
            {
                results.Add(pc!);
            }
        }
        return results;
    }

    // Metoda 2 cerută de interfață
    public async Task<IEnumerable<KeyValuePair<ProductCode, decimal>>> GetProductPricesAsync(IEnumerable<string> productsToCheck)
    {
        var products = await _dbContext.Products
            .Where(p => productsToCheck.Contains(p.Code))
            .Select(p => new { p.Code, p.Price })
            .ToListAsync();

        var results = new List<KeyValuePair<ProductCode, decimal>>();

        foreach (var p in products)
        {
            if (ProductCode.TryParse(p.Code, out var pc))
            {
                results.Add(new KeyValuePair<ProductCode, decimal>(pc!, p.Price));
            }
        }
        return results;
    }
}