using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Challenge.Application.Interfaces;
using Challenge.Application.Dtos;

namespace Challenge.Controllers
{
    /// <summary>
    /// Endpoints para gestión de productos.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsService _service;

        public ProductsController(IProductsService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        /// <summary>
        /// Lista todos los productos disponibles.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProductListDto>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<ProductListDto>> GetAll()
        {
            var list = _service.GetAll();
            return Ok(list);
        }

        /// <summary>
        /// Devuelve detalle de un producto por id.
        /// </summary>
        /// <param name="id">Id del producto.</param>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ProductDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ProductDetailDto> GetById(int id)
        {
            var dto = _service.GetById(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        /// <summary>
        /// Buscar productos por nombre o palabra clave.
        /// </summary>
        /// <param name="name">Término de búsqueda (query).</param>
        [HttpGet("search")]
        [ProducesResponseType(typeof(IEnumerable<ProductListDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<ProductListDto>> Search([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return BadRequest("El parámetro 'name' es requerido.");
            var matches = _service.Search(name);
            return Ok(matches);
        }

        /// <summary>
        /// Lista productos por categoría.
        /// </summary>
        /// <param name="categoryId">Id de la categoría.</param>
        [HttpGet("category/{categoryId:int}")]
        [ProducesResponseType(typeof(IEnumerable<ProductListDto>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<ProductListDto>> GetByCategory(int categoryId)
        {
            var matches = _service.GetByCategory(categoryId);
            return Ok(matches);
        }

        /// <summary>
        /// Crea un nuevo producto (solo Admin).
        /// </summary>
        /// <param name="dto">Datos del producto.</param>
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(typeof(ProductDetailDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ProductDetailDto> Create([FromBody] CreateProductDto dto)
        {
            if (dto == null) return BadRequest();
            var result = _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        /// <summary>
        /// Actualiza un producto.
        /// </summary>
        /// <param name="id">Id del producto.</param>
        /// <param name="dto">Datos de actualización.</param>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ProductDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ProductDetailDto> Update(int id, [FromBody] UpdateProductDto dto)
        {
            if (dto == null) return BadRequest();
            var result = _service.Update(id, dto);
            if (result == null) return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// Elimina un producto (solo Admin).
        /// </summary>
        /// <param name="id">Id del producto.</param>
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            var deleted = _service.Delete(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}