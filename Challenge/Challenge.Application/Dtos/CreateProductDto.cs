namespace Challenge.Application.Dtos
{
    public class CreateProductDto
    {
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public string? Category { get; set; }
        public IEnumerable<string>? Images { get; set; }
    }
}