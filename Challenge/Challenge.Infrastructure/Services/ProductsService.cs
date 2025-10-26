using Challenge.Application.Dtos;
using Challenge.Application.Interfaces;
using Challenge.Domain.Models;
using Microsoft.Extensions.Logging;

namespace Challenge.Infrastructure.Services
{
    public class ProductsService : IProductsService
    {
        private readonly IProductRepository _repository;
        private readonly ILogger<ProductsService> _logger;

        public ProductsService(IProductRepository repository, ILogger<ProductsService> logger)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<ProductListDto> GetAll()
        {
            try
            {
                var products = _repository.GetAll();
                return products.Select(p => new ProductListDto(p.Id, p.Name, p.Price, p.Stock, p.Category)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de productos desde el repositorio.");
                throw;
            }
        }

        public ProductDetailDto? GetById(int id)
        {
            try
            {
                var p = _repository.GetById(id);
                if (p == null) return null;
                return new ProductDetailDto(p.Id, p.Name, p.Description, p.Price, p.Stock, p.Category, p.Images);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el producto con id {ProductId}.", id);
                throw;
            }
        }

        public IEnumerable<ProductListDto> Search(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return Array.Empty<ProductListDto>();

            try
            {
                var results = _repository.Search(name);
                return results.Select(p => new ProductListDto(p.Id, p.Name, p.Price, p.Stock, p.Category)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar productos con el término '{SearchTerm}'.", name);
                throw;
            }
        }

        public IEnumerable<ProductListDto> GetByCategory(int categoryId)
        {
            try
            {
                var results = _repository.GetByCategory(categoryId);
                return results.Select(p => new ProductListDto(p.Id, p.Name, p.Price, p.Stock, p.Category)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener productos de la categoría {CategoryId}.", categoryId);
                throw;
            }
        }

        public ProductDetailDto Create(CreateProductDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            try
            {
                var entity = new Product
                {
                    Name = dto.Name,
                    Description = dto.Description ?? string.Empty,
                    Price = dto.Price,
                    Stock = dto.Stock,
                    CategoryId = dto.CategoryId,
                    Category = dto.Category ?? $"Categoria {dto.CategoryId}",
                    Images = dto.Images?.ToList() ?? new List<string>()
                };

                var created = _repository.Add(entity);
                return new ProductDetailDto(created.Id, created.Name, created.Description, created.Price, created.Stock, created.Category, created.Images);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el producto. Datos: {@CreateDto}", dto);
                throw;
            }
        }

        public ProductDetailDto? Update(int id, UpdateProductDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            try
            {
                var existing = _repository.GetById(id);
                if (existing == null) return null;

                existing.Name = dto.Name ?? existing.Name;
                existing.Description = dto.Description ?? existing.Description;
                existing.Price = dto.Price ?? existing.Price;
                existing.Stock = dto.Stock ?? existing.Stock;
                existing.CategoryId = dto.CategoryId ?? existing.CategoryId;
                if (dto.Category != null) existing.Category = dto.Category;
                if (dto.Images != null) existing.Images = dto.Images.ToList();

                var updated = _repository.Update(existing);
                if (updated == null) return null;
                return new ProductDetailDto(updated.Id, updated.Name, updated.Description, updated.Price, updated.Stock, updated.Category, updated.Images);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el producto con id {ProductId}. Datos de actualización: {@UpdateDto}", id, dto);
                throw;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                return _repository.Delete(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el producto con id {ProductId}.", id);
                throw;
            }
        }
    }
}