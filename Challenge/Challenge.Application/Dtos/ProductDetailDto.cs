namespace Challenge.Application.Dtos
{
    public sealed record ProductDetailDto(int Id, string Name, string Description, decimal Price, int Stock, string Category, IEnumerable<string> Images);
}