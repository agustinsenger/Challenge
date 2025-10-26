using System.Text.Json;
using Microsoft.Extensions.Logging;
using Challenge.Application.Interfaces;
using Challenge.Domain.Models;

namespace Challenge.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly object _fileLock = new();
        private readonly string _filePath;
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };
        private readonly ILogger<ProductRepository> _logger;

        // Constructor: ILogger se inyectará desde DI; dataFilePath opcional para tests/instancias manuales.
        public ProductRepository(ILogger<ProductRepository> logger, string? dataFilePath = null)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            try
            {
                if (!string.IsNullOrWhiteSpace(dataFilePath))
                {
                    _filePath = dataFilePath!;
                }
                else
                {
                    var candidate1 = Path.Combine(AppContext.BaseDirectory, "Data", "products.json");
                    var candidate2 = Path.Combine(Directory.GetCurrentDirectory(), "Data", "products.json");
                    _filePath = File.Exists(candidate1) ? candidate1 : candidate2;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al inicializar ProductRepository. DataFilePath: {DataFilePath}", dataFilePath);
                throw;
            }
        }

        private List<Product> LoadAll()
        {
            lock (_fileLock)
            {
                if (!File.Exists(_filePath)) return new List<Product>();

                var json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json)) return new List<Product>();

                try
                {
                    var list = JsonSerializer.Deserialize<List<Product>>(json, _jsonOptions);
                    if (list == null) return new List<Product>();
                    foreach (var p in list)
                    {
                        if (p.Images == null) p.Images = new List<string>();
                    }
                    return list;
                }
                catch (JsonException)
                {
                    // JSON inválido -> tratamos como lista vacía
                    return new List<Product>();
                }
            }
        }

        private void SaveAll(IEnumerable<Product> products)
        {
            lock (_fileLock)
            {
                var dir = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                var json = JsonSerializer.Serialize(products, _jsonOptions);
                File.WriteAllText(_filePath, json);
            }
        }

        private static Product Clone(Product p) => new Product
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            CategoryId = p.CategoryId,
            Category = p.Category,
            Images = p.Images != null ? new List<string>(p.Images) : new List<string>()
        };

        public IEnumerable<Product> GetAll()
        {
            try
            {
                var all = LoadAll();
                return all.Select(Clone).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los productos desde '{FilePath}'.", _filePath);
                throw;
            }
        }

        public Product? GetById(int id)
        {
            try
            {
                var all = LoadAll();
                var p = all.FirstOrDefault(x => x.Id == id);
                return p == null ? null : Clone(p);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el producto con id {ProductId} desde '{FilePath}'.", id, _filePath);
                throw;
            }
        }

        public IEnumerable<Product> Search(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return Array.Empty<Product>();

            try
            {
                var all = LoadAll();
                return all
                    .Where(p =>
                        (!string.IsNullOrEmpty(p.Name) && p.Name.Contains(name, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(p.Description) && p.Description.Contains(name, StringComparison.OrdinalIgnoreCase)))
                    .Select(Clone)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar productos con el término '{SearchTerm}' en '{FilePath}'.", name, _filePath);
                throw;
            }
        }

        public IEnumerable<Product> GetByCategory(int categoryId)
        {
            try
            {
                var all = LoadAll();
                return all.Where(p => p.CategoryId == categoryId).Select(Clone).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener productos de la categoría {CategoryId} desde '{FilePath}'.", categoryId, _filePath);
                throw;
            }
        }

        public Product Add(Product entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            try
            {
                var all = LoadAll();
                var nextId = (all.Any() ? all.Max(p => p.Id) : 0) + 1;
                var toAdd = new Product
                {
                    Id = nextId,
                    Name = entity.Name,
                    Description = entity.Description ?? string.Empty,
                    Price = entity.Price,
                    Stock = entity.Stock,
                    CategoryId = entity.CategoryId,
                    Category = entity.Category ?? $"Categoria {entity.CategoryId}",
                    Images = entity.Images?.ToList() ?? new List<string>()
                };

                all.Add(toAdd);
                SaveAll(all);
                return Clone(toAdd);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al añadir producto al archivo '{FilePath}'. Datos: {@Entity}", _filePath, entity);
                throw;
            }
        }

        public Product? Update(Product entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            try
            {
                var all = LoadAll();
                var existing = all.FirstOrDefault(p => p.Id == entity.Id);
                if (existing == null) return null;

                existing.Name = entity.Name;
                existing.Description = entity.Description ?? string.Empty;
                existing.Price = entity.Price;
                existing.Stock = entity.Stock;
                existing.CategoryId = entity.CategoryId;
                existing.Category = entity.Category ?? existing.Category;
                existing.Images = entity.Images?.ToList() ?? new List<string>();

                SaveAll(all);
                return Clone(existing);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar producto en '{FilePath}'. Datos: {@Entity}", _filePath, entity);
                throw;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                var all = LoadAll();
                var existing = all.FirstOrDefault(p => p.Id == id);
                if (existing == null) return false;
                all.Remove(existing);
                SaveAll(all);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar producto con id {ProductId} desde '{FilePath}'.", id, _filePath);
                throw;
            }
        }
    }
}