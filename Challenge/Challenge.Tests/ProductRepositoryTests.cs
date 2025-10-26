using System.Text.Json;
using Microsoft.Extensions.Logging;
using Moq;
using Challenge.Infrastructure.Repositories;
using Challenge.Domain.Models;

namespace Challenge.Tests
{
    public class ProductRepositoryTests
    {
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        private static string NewTempFilePath()
        {
            var dir = Path.Combine(Path.GetTempPath(), "ChallengeTests", Guid.NewGuid().ToString());
            return Path.Combine(dir, "products.json");
        }

        private void WriteProducts(string filePath, IEnumerable<Product> products)
        {
            var dir = Path.GetDirectoryName(filePath)!;
            Directory.CreateDirectory(dir);
            var json = JsonSerializer.Serialize(products, _jsonOptions);
            File.WriteAllText(filePath, json);
        }

        private void Cleanup(string filePath)
        {
            try
            {
                var dir = Path.GetDirectoryName(filePath);
                if (File.Exists(filePath)) File.Delete(filePath);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) Directory.Delete(dir, recursive: true);
            }
            catch
            {
                // ignore cleanup errors
            }
        }

        [Fact]
        public void Constructor_NullLogger_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new ProductRepository(null!, NewTempFilePath()));
        }

        [Fact]
        public void GetAll_FileMissing_ReturnsEmptyCollection()
        {
            var filePath = NewTempFilePath();
            var logger = new Mock<ILogger<ProductRepository>>().Object;

            try
            {
                var repo = new ProductRepository(logger, filePath);
                var all = repo.GetAll();
                Assert.Empty(all);
            }
            finally
            {
                Cleanup(filePath);
            }
        }

        [Fact]
        public void Add_AssignsIdAndPersists_ToFile()
        {
            var filePath = NewTempFilePath();
            var logger = new Mock<ILogger<ProductRepository>>().Object;

            try
            {
                var repo = new ProductRepository(logger, filePath);

                var toAdd = new Product
                {
                    Name = "Producto A",
                    Description = "Desc A",
                    Price = 10.5m,
                    Stock = 3,
                    CategoryId = 1,
                    Category = "CatA",
                    Images = new List<string> { "i1.jpg" }
                };

                var created = repo.Add(toAdd);

                Assert.Equal(1, created.Id);
                Assert.Equal("Producto A", created.Name);

                // Verify file content
                var fileJson = File.ReadAllText(filePath);
                var list = JsonSerializer.Deserialize<List<Product>>(fileJson, _jsonOptions);
                Assert.Single(list);
                Assert.Equal("Producto A", list![0].Name);
            }
            finally
            {
                Cleanup(filePath);
            }
        }

        [Fact]
        public void GetAll_ReturnsClonedInstances_ModifyingReturnedDoesNotAffectStore()
        {
            var filePath = NewTempFilePath();
            var logger = new Mock<ILogger<ProductRepository>>().Object;

            var initial = new List<Product>
            {
                new Product { Id = 1, Name = "P1", Description = "D1", Price = 1m, Stock = 1, CategoryId = 10, Category = "C1", Images = new List<string>{ "a.jpg"} },
                new Product { Id = 2, Name = "P2", Description = "D2", Price = 2m, Stock = 2, CategoryId = 20, Category = "C2", Images = new List<string>{ "b.jpg"} }
            };

            try
            {
                WriteProducts(filePath, initial);
                var repo = new ProductRepository(logger, filePath);

                var all = repo.GetAll().ToList();
                Assert.Equal(2, all.Count);

                // Modify returned instance
                all[0].Name = "Modified";

                // Ensure stored copy remains unchanged
                var original = repo.GetById(1);
                Assert.NotNull(original);
                Assert.Equal("P1", original!.Name);
            }
            finally
            {
                Cleanup(filePath);
            }
        }

        [Fact]
        public void Search_IsCaseInsensitive_FindsByNameOrDescription()
        {
            var filePath = NewTempFilePath();
            var logger = new Mock<ILogger<ProductRepository>>().Object;

            var initial = new List<Product>
            {
                new Product { Id = 1, Name = "Camiseta", Description = "Algodón", Price = 1m, Stock = 1, CategoryId = 1, Category = "Ropa" },
                new Product { Id = 2, Name = "ZAPATILLAS", Description = "Deportivas", Price = 2m, Stock = 2, CategoryId = 2, Category = "Calzado" }
            };

            try
            {
                WriteProducts(filePath, initial);
                var repo = new ProductRepository(logger, filePath);

                var results1 = repo.Search("zapa").ToList();
                Assert.Single(results1);
                Assert.Equal(2, results1[0].Id);

                var results2 = repo.Search("algod").ToList();
                Assert.Single(results2);
                Assert.Equal(1, results2[0].Id);

                // empty/whitespace search -> empty result
                Assert.Empty(repo.Search(string.Empty));
                Assert.Empty(repo.Search("   "));
            }
            finally
            {
                Cleanup(filePath);
            }
        }

        [Fact]
        public void Update_Existing_UpdatesAndPersists_ReturnsUpdated()
        {
            var filePath = NewTempFilePath();
            var logger = new Mock<ILogger<ProductRepository>>().Object;

            var initial = new List<Product>
            {
                new Product { Id = 1, Name = "Old", Description = "D", Price = 5m, Stock = 5, CategoryId = 1, Category = "C" }
            };

            try
            {
                WriteProducts(filePath, initial);
                var repo = new ProductRepository(logger, filePath);

                var update = new Product { Id = 1, Name = "New", Description = "NewD", Price = 6m, Stock = 6, CategoryId = 2, Category = "C2" };
                var updated = repo.Update(update);

                Assert.NotNull(updated);
                Assert.Equal("New", updated!.Name);

                // Verify file persisted
                var list = JsonSerializer.Deserialize<List<Product>>(File.ReadAllText(filePath), _jsonOptions);
                Assert.Single(list);
                Assert.Equal("New", list![0].Name);

                // Update non-existing returns null
                var missing = repo.Update(new Product { Id = 999, Name = "X", Price = 1m, Stock = 1, CategoryId = 1 });
                Assert.Null(missing);
            }
            finally
            {
                Cleanup(filePath);
            }
        }

        [Fact]
        public void Delete_Existing_ReturnsTrue_AndRemovesFromFile()
        {
            var filePath = NewTempFilePath();
            var logger = new Mock<ILogger<ProductRepository>>().Object;

            var initial = new List<Product>
            {
                new Product { Id = 1, Name = "ToDelete", Description = "D", Price = 1m, Stock = 1, CategoryId = 1, Category = "C" }
            };

            try
            {
                WriteProducts(filePath, initial);
                var repo = new ProductRepository(logger, filePath);

                var deleted = repo.Delete(1);
                Assert.True(deleted);

                var list = JsonSerializer.Deserialize<List<Product>>(File.ReadAllText(filePath), _jsonOptions);
                Assert.Empty(list);

                // deleting non-existing returns false
                Assert.False(repo.Delete(999));
            }
            finally
            {
                Cleanup(filePath);
            }
        }

        [Fact]
        public void Load_InvalidJson_TreatedAsEmpty_AllowsAddAfterwards()
        {
            var filePath = NewTempFilePath();
            var logger = new Mock<ILogger<ProductRepository>>().Object;

            try
            {
                // write invalid JSON
                var dir = Path.GetDirectoryName(filePath)!;
                Directory.CreateDirectory(dir);
                File.WriteAllText(filePath, "not a valid json");

                var repo = new ProductRepository(logger, filePath);

                // Load should return empty
                Assert.Empty(repo.GetAll());

                // Add should work and create valid JSON
                var created = repo.Add(new Product { Name = "NewAfterInvalid", Price = 1m, Stock = 1, CategoryId = 1 });
                Assert.Equal(1, created.Id);

                var list = JsonSerializer.Deserialize<List<Product>>(File.ReadAllText(filePath), _jsonOptions);
                Assert.Single(list);
                Assert.Equal("NewAfterInvalid", list![0].Name);
            }
            finally
            {
                Cleanup(filePath);
            }
        }
    }
}