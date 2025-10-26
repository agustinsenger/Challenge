namespace Challenge.Application.Dtos
{
    public sealed record ProductListDto(int Id, string Name, decimal Price, int Stock, string Category);
}