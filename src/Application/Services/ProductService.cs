using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ProductDto>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();

        return products.Select(Map).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        return product == null ? null : Map(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, string? user)
    {
        var product = new Product
        {
            ProductName = dto.ProductName,
            CreatedBy = user ?? "system",
            CreatedOn = DateTime.UtcNow,
            Items =
            {
                new Item
                {
                    Quantity = dto.Quantity
                }
            }
        };

        await _repository.AddAsync(product);
        await _repository.SaveChangesAsync();

        return Map(product);
    }

    public async Task<ProductDto?> UpdateAsync(
        int id,
        UpdateProductDto dto,
        string? user)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return null;

        product.ProductName = dto.ProductName;
        product.ModifiedBy = user ?? "system";
        product.ModifiedOn = DateTime.UtcNow;

        var item = product.Items.FirstOrDefault();

        if (item != null)
            item.Quantity = dto.Quantity;
        else
            product.Items.Add(new Item { Quantity = dto.Quantity });

        _repository.Update(product);
        await _repository.SaveChangesAsync();

        return Map(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return false;

        _repository.Delete(product);
        await _repository.SaveChangesAsync();

        return true;
    }

    private static ProductDto Map(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            ProductName = product.ProductName,
            Quantity = product.Items.Sum(x => x.Quantity),
            CreatedBy = product.CreatedBy,
            CreatedOn = product.CreatedOn,
            ModifiedBy = product.ModifiedBy,
            ModifiedOn = product.ModifiedOn
        };
    }
}
