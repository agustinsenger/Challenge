using Challenge.Application.Dtos;

namespace Challenge.Application.Interfaces
{
    public interface IProductsService
    {
        IEnumerable<ProductListDto> GetAll();
        ProductDetailDto? GetById(int id);
        IEnumerable<ProductListDto> Search(string name);
        IEnumerable<ProductListDto> GetByCategory(int categoryId);
        ProductDetailDto Create(CreateProductDto dto);
        ProductDetailDto? Update(int id, UpdateProductDto dto);
        bool Delete(int id);
    }
}